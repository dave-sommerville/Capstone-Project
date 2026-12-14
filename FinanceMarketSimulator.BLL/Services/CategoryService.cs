
using FinanceMarketSimulator.BLL.DTOs;
using FinanceMarketSimulator.DAL.Data;
using FinanceMarketSimulator.DAL.Entities;
using FinanceMarketSimulator.DAL.Enums;
using Microsoft.EntityFrameworkCore;

namespace FinanceMarketSimulator.BLL.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ApplicationDbContext _context;

        public CategoryService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<CategoryDto>> GetAllCategoriesAsync(
            string userId)
        {
            return await _context.Categories
                .Where(c => c.UserId == userId)
                .Select(c => new CategoryDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    Type = c.Type
                })
                .ToListAsync();
        }

        public async Task<CategoryDto?> GetCategoryByIdAsync(
            int id, string userId)
        {
            var category = await _context.Categories
                .FirstOrDefaultAsync(c =>
                    c.Id == id && c.UserId == userId);

            if (category == null)
            {
                return null;
            }

            return new CategoryDto
            {
                Id = category.Id,
                Name = category.Name,
                Type = category.Type
            };
        }

        public async Task<CategoryDto> CreateCategoryAsync(
            CreateCategoryDto dto, string userId)
        {
            if (string.IsNullOrWhiteSpace(dto.Name))
            {
                throw new InvalidOperationException(
                    "Category name is required.");
            }

            if (!Enum.IsDefined(typeof(CategoryType), dto.Type))
            {
                throw new InvalidOperationException(
                    "Invalid category type.");
            }

            var category = new Category
            {
                Name = dto.Name.Trim(),
                Type = dto.Type,
                UserId = userId
            };

            _context.Categories.Add(category);

            await _context.SaveChangesAsync();

            return new CategoryDto
            {
                Id = category.Id,
                Name = category.Name,
                Type = category.Type
            };
        }

        public async Task<bool> DeleteCategoryAsync(
            int id, string userId)
        {
            var category = await _context.Categories
                .FirstOrDefaultAsync(c =>
                    c.Id == id && c.UserId == userId);

            if (category == null)
            {
                return false;
            }

            bool isUsed =
                await _context.Transactions.AnyAsync(t =>
                    t.CategoryId == id && t.UserId == userId)
                ||
                await _context.Budgets.AnyAsync(b =>
                    b.CategoryId == id && b.UserId == userId);

            if (isUsed)
            {
                throw new InvalidOperationException(
                    "This category is being used by a transaction or budget.");
            }

            _context.Categories.Remove(category);

            await _context.SaveChangesAsync();

            return true;
        }
    }
}
