
using FinanceMarketSimulator.BLL.Services;
using FinanceMarketSimulator.DAL.Entities;
using FinanceMarketSimulator.DAL.Enums;
using FinanceMarketSimulator.DAL.Repositories;
using Moq;
using Xunit;

namespace FinanceMarketSimulator.Tests
{
    public class ReportServiceTests
    {
        private readonly Mock<ITransactionRepository> _transactionRepositoryMock;
        private readonly ReportService _service;

        public ReportServiceTests()
        {
            _transactionRepositoryMock =
                new Mock<ITransactionRepository>();

            _service = new ReportService(
                _transactionRepositoryMock.Object);
        }

        [Fact]
        public async Task GetCustomReportAsync_CalculatesIncomeExpensesAndBalance()
        {
            var transactions = new List<Transaction>
            {
                new Transaction
                {
                    Type = TransactionType.Income,
                    Amount = 2000
                },
                new Transaction
                {
                    Type = TransactionType.Income,
                    Amount = 500
                },
                new Transaction
                {
                    Type = TransactionType.Expense,
                    Amount = 300
                },
                new Transaction
                {
                    Type = TransactionType.Expense,
                    Amount = 200
                }
            };

            _transactionRepositoryMock
                .Setup(r => r.GetByUserAndDateRangeAsync(
                    "user1",
                    It.IsAny<DateTime>(),
                    It.IsAny<DateTime>()))
                .ReturnsAsync(transactions);

            var startDate = new DateTime(2026, 1, 1);
            var endDate = new DateTime(2026, 1, 31);

            var result = await _service.GetCustomReportAsync(
                "user1", startDate, endDate);

            Assert.Equal(2500m, result.TotalIncome);
            Assert.Equal(500m, result.TotalExpenses);
            Assert.Equal(2000m, result.Balance);
        }

        [Fact]
        public async Task GetCustomReportAsync_ExcludesTransfers()
        {
            var transactions = new List<Transaction>
            {
                new Transaction
                {
                    Type = TransactionType.Income,
                    Amount = 1000
                },
                new Transaction
                {
                    Type = TransactionType.Expense,
                    Amount = 200
                },
                new Transaction
                {
                    Type = TransactionType.Transfer,
                    Amount = 500
                }
            };

            _transactionRepositoryMock
                .Setup(r => r.GetByUserAndDateRangeAsync(
                    "user1",
                    It.IsAny<DateTime>(),
                    It.IsAny<DateTime>()))
                .ReturnsAsync(transactions);

            var result = await _service.GetCustomReportAsync(
                "user1",
                new DateTime(2026, 1, 1),
                new DateTime(2026, 1, 31));

            Assert.Equal(1000m, result.TotalIncome);
            Assert.Equal(200m, result.TotalExpenses);
            Assert.Equal(800m, result.Balance);
        }

        [Fact]
        public async Task GetCustomReportAsync_ReturnsZeroWhenNoTransactions()
        {
            _transactionRepositoryMock
                .Setup(r => r.GetByUserAndDateRangeAsync(
                    "user1",
                    It.IsAny<DateTime>(),
                    It.IsAny<DateTime>()))
                .ReturnsAsync(new List<Transaction>());

            var result = await _service.GetCustomReportAsync(
                "user1",
                new DateTime(2026, 1, 1),
                new DateTime(2026, 1, 31));

            Assert.Equal(0m, result.TotalIncome);
            Assert.Equal(0m, result.TotalExpenses);
            Assert.Equal(0m, result.Balance);
        }

        [Fact]
        public async Task GetCustomReportAsync_RejectsEndDateBeforeStartDate()
        {
            await Assert.ThrowsAsync<InvalidOperationException>(
                () => _service.GetCustomReportAsync(
                    "user1",
                    new DateTime(2026, 1, 31),
                    new DateTime(2026, 1, 1)));

            _transactionRepositoryMock.Verify(
                r => r.GetByUserAndDateRangeAsync(
                    It.IsAny<string>(),
                    It.IsAny<DateTime>(),
                    It.IsAny<DateTime>()),
                Times.Never);
        }

        [Fact]
        public async Task GetLast30DaysReportAsync_UsesCorrectDateRange()
        {
            _transactionRepositoryMock
                .Setup(r => r.GetByUserAndDateRangeAsync(
                    "user1",
                    It.IsAny<DateTime>(),
                    It.IsAny<DateTime>()))
                .ReturnsAsync(new List<Transaction>());

            var result = await _service.GetLast30DaysReportAsync("user1");

            Assert.Equal(DateTime.Today.AddDays(-29), result.StartDate);
            Assert.Equal(DateTime.Today, result.EndDate);
        }

        [Fact]
        public async Task GetLast90DaysReportAsync_UsesCorrectDateRange()
        {
            _transactionRepositoryMock
                .Setup(r => r.GetByUserAndDateRangeAsync(
                    "user1",
                    It.IsAny<DateTime>(),
                    It.IsAny<DateTime>()))
                .ReturnsAsync(new List<Transaction>());

            var result = await _service.GetLast90DaysReportAsync("user1");

            Assert.Equal(DateTime.Today.AddDays(-89), result.StartDate);
            Assert.Equal(DateTime.Today, result.EndDate);
        }
    }
}
