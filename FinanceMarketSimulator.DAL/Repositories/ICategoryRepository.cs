
using FinanceMarketSimulator.DAL.Entities;

namespace FinanceMarketSimulator.DAL.Repositories
{
    public interface ICategoryRepository
    {
        Task<List<Category>> GetAllByUserIdAsync(string userId);

        Task<Category?> GetByIdAsync(int id, string userId);

        Task<bool> HasTransactionsOrBudgetsAsync(
            int categoryId,
            string userId);

        Task AddAsync(Category category);

        Task UpdateAsync(Category category);

        Task DeleteAsync(Category category);

        Task SaveChangesAsync();
    }
}
