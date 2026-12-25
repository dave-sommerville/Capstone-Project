
using FinanceMarketSimulator.DAL.Data;
using FinanceMarketSimulator.DAL.Entities;
using Microsoft.EntityFrameworkCore;

namespace FinanceMarketSimulator.DAL.Repositories
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly ApplicationDbContext _context;

        public CategoryRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Category>> GetAllByUserIdAsync(
            string userId)
        {
            return await _context.Categories
                .Where(c => c.UserId == userId)
                .ToListAsync();
        }
        
        
        public Task UpdateAsync(Category category)
        {
            _context.Categories.Update(category);
            return Task.CompletedTask;
        }

        public async Task<Category?> GetByIdAsync(
            int id, string userId)
        {
            return await _context.Categories
                .FirstOrDefaultAsync(c =>
                    c.Id == id && c.UserId == userId);
        }

        public async Task<bool> HasTransactionsOrBudgetsAsync(
            int categoryId, string userId)
        {
            bool hasTransactions = await _context.Transactions
                .AnyAsync(t =>
                    t.CategoryId == categoryId &&
                    t.UserId == userId);

            bool hasBudgets = await _context.Budgets
                .AnyAsync(b =>
                    b.CategoryId == categoryId &&
                    b.UserId == userId);

            return hasTransactions || hasBudgets;
        }

        public async Task AddAsync(Category category)
        {
            await _context.Categories.AddAsync(category);
        }

        public Task DeleteAsync(Category category)
        {
            _context.Categories.Remove(category);
            return Task.CompletedTask;
        }

        public Task SaveChangesAsync()
        {
            return _context.SaveChangesAsync();
        }
    }
}
