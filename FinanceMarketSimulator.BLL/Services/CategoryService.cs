using FinanceMarketSimulator.BLL.DTOs;
using FinanceMarketSimulator.DAL.Entities;
using FinanceMarketSimulator.DAL.Enums;
using FinanceMarketSimulator.DAL.Repositories;

namespace FinanceMarketSimulator.BLL.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _categoryRepository;

        public CategoryService(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        public async Task<List<CategoryDto>> GetAllCategoriesAsync(
            string userId)
        {
            var categories =
                await _categoryRepository.GetAllByUserIdAsync(userId);

            return categories.Select(c => new CategoryDto
            {
                Id = c.Id,
                Name = c.Name,
                Type = c.Type
            }).ToList();
        }

        public async Task<CategoryDto?> GetCategoryByIdAsync(
            int id,
            string userId)
        {
            var category =
                await _categoryRepository.GetByIdAsync(id, userId);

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
            CreateCategoryDto dto,
            string userId)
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

            await _categoryRepository.AddAsync(category);
            await _categoryRepository.SaveChangesAsync();

            return new CategoryDto
            {
                Id = category.Id,
                Name = category.Name,
                Type = category.Type
            };
        }

        public async Task<CategoryDto?> UpdateCategoryAsync(
            int id,
            UpdateCategoryDto dto,
            string userId)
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

            var category =
                await _categoryRepository.GetByIdAsync(id, userId);

            if (category == null)
            {
                return null;
            }

            bool isUsed =
                await _categoryRepository.HasTransactionsOrBudgetsAsync(
                    id, userId);

            if (isUsed && category.Type != dto.Type)
            {
                throw new InvalidOperationException(
                    "Cannot change the type of a category that is being used.");
            }

            category.Name = dto.Name.Trim();
            category.Type = dto.Type;

            await _categoryRepository.UpdateAsync(category);
            await _categoryRepository.SaveChangesAsync();

            return new CategoryDto
            {
                Id = category.Id,
                Name = category.Name,
                Type = category.Type
            };
        }

        public async Task<bool> DeleteCategoryAsync(
            int id,
            string userId)
        {
            var category =
                await _categoryRepository.GetByIdAsync(id, userId);

            if (category == null)
            {
                return false;
            }

            bool isUsed =
                await _categoryRepository.HasTransactionsOrBudgetsAsync(
                    id, userId);

            if (isUsed)
            {
                throw new InvalidOperationException(
                    "This category is being used by a transaction or budget.");
            }

            await _categoryRepository.DeleteAsync(category);
            await _categoryRepository.SaveChangesAsync();

            return true;
        }
    }
}
