
using FinanceMarketSimulator.BLL.DTOs;
using FinanceMarketSimulator.DAL.Enums;
using FinanceMarketSimulator.DAL.Repositories;

namespace FinanceMarketSimulator.BLL.Services
{
    public class ReportService : IReportService
    {
        private readonly ITransactionRepository _transactionRepository;

        public ReportService(
            ITransactionRepository transactionRepository)
        {
            _transactionRepository = transactionRepository;
        }

        public async Task<FinancialReportDto> GetLast30DaysReportAsync(
            string userId)
        {
            DateTime endDate = DateTime.Today;
            DateTime startDate = endDate.AddDays(-29);

            return await GetCustomReportAsync(
                userId, startDate, endDate);
        }

        public async Task<FinancialReportDto> GetLast90DaysReportAsync(
            string userId)
        {
            DateTime endDate = DateTime.Today;
            DateTime startDate = endDate.AddDays(-89);

            return await GetCustomReportAsync(
                userId, startDate, endDate);
        }

        public async Task<FinancialReportDto> GetCustomReportAsync(
            string userId,
            DateTime startDate,
            DateTime endDate)
        {
            if (endDate.Date < startDate.Date)
            {
                throw new InvalidOperationException(
                    "End date cannot be earlier than start date.");
            }

            var transactions =
                await _transactionRepository.GetByUserAndDateRangeAsync(
                    userId,
                    startDate,
                    endDate);

            decimal totalIncome = transactions
                .Where(t => t.Type == TransactionType.Income)
                .Sum(t => t.Amount);

            decimal totalExpenses = transactions
                .Where(t => t.Type == TransactionType.Expense)
                .Sum(t => t.Amount);

            return new FinancialReportDto
            {
                StartDate = startDate.Date,
                EndDate = endDate.Date,
                TotalIncome = totalIncome,
                TotalExpenses = totalExpenses,
                Balance = totalIncome - totalExpenses
            };
        }
    }
}
