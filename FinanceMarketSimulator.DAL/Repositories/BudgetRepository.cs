
using FinanceMarketSimulator.DAL.Data;
using FinanceMarketSimulator.DAL.Entities;
using FinanceMarketSimulator.DAL.Enums;
using Microsoft.EntityFrameworkCore;

namespace FinanceMarketSimulator.DAL.Repositories
{
    public class BudgetRepository : IBudgetRepository
    {
        private readonly ApplicationDbContext _context;

        public BudgetRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Budget>> GetAllByUserIdAsync(
            string userId)
        {
            return await _context.Budgets
                .Include(b => b.Category)
                .Where(b => b.UserId == userId)
                .ToListAsync();
        }

        public async Task<Budget?> GetByIdAsync(
            int id, string userId)
        {
            return await _context.Budgets
                .Include(b => b.Category)
                .FirstOrDefaultAsync(b =>
                    b.Id == id && b.UserId == userId);
        }

        public async Task<decimal> GetSpentAmountAsync(
            string userId,
            int categoryId,
            DateTime startDate,
            DateTime endDate)
        {
            return await _context.Transactions
                .Where(t =>
                    t.UserId == userId &&
                    t.CategoryId == categoryId &&
                    t.Type == TransactionType.Expense &&
                    t.TransactionDate >= startDate.Date &&
                    t.TransactionDate < endDate.Date.AddDays(1))
                .Select(t => (decimal?)t.Amount)
                .SumAsync() ?? 0m;
        }

        public async Task AddAsync(Budget budget)
        {
            await _context.Budgets.AddAsync(budget);
        }

        public Task DeleteAsync(Budget budget)
        {
            _context.Budgets.Remove(budget);
            return Task.CompletedTask;
        }

        public Task SaveChangesAsync()
        {
            return _context.SaveChangesAsync();
        }
    }
}
