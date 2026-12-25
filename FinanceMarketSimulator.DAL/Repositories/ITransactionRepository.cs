
using FinanceMarketSimulator.DAL.Entities;

namespace FinanceMarketSimulator.DAL.Repositories
{
    public interface ITransactionRepository
    {
        Task<List<Transaction>> GetAllByUserIdAsync(string userId);

        Task<Transaction?> GetByIdAsync(int id, string userId);

        Task<List<Transaction>> GetByUserAndDateRangeAsync(
            string userId,
            DateTime startDate,
            DateTime endDate);

        Task AddAsync(Transaction transaction);

        Task UpdateAsync(Transaction transaction);

        Task DeleteAsync(Transaction transaction);

        Task SaveChangesAsync();
    }
}
