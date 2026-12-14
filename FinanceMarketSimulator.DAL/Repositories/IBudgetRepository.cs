
using FinanceMarketSimulator.DAL.Entities;

namespace FinanceMarketSimulator.DAL.Repositories
{
    public interface IBudgetRepository
    {
        Task<List<Budget>> GetAllByUserIdAsync(string userId);

        Task<Budget?> GetByIdAsync(int id, string userId);

        Task<decimal> GetSpentAmountAsync(
            string userId,
            int categoryId,
            DateTime startDate,
            DateTime endDate);

        Task AddAsync(Budget budget);

        Task DeleteAsync(Budget budget);

        Task SaveChangesAsync();
    }
}
