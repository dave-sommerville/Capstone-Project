
using FinanceMarketSimulator.BLL.DTOs;
using FinanceMarketSimulator.BLL.Services;
using FinanceMarketSimulator.DAL.Entities;
using FinanceMarketSimulator.DAL.Enums;
using FinanceMarketSimulator.DAL.Repositories;
using Moq;
using Xunit;

namespace FinanceMarketSimulator.Tests
{
    public class BudgetServiceTests
    {
        private readonly Mock<IBudgetRepository> _budgetRepositoryMock;
        private readonly Mock<ICategoryRepository> _categoryRepositoryMock;
        private readonly BudgetService _service;

        public BudgetServiceTests()
        {
            _budgetRepositoryMock = new Mock<IBudgetRepository>();
            _categoryRepositoryMock = new Mock<ICategoryRepository>();

            _service = new BudgetService(
                _budgetRepositoryMock.Object,
                _categoryRepositoryMock.Object);
        }

        [Fact]
        public async Task GetAllBudgetsAsync_ReturnsBudgets()
        {
            var budgets = new List<Budget>
            {
                new Budget
                {
                    Id = 1,
                    Name = "Monthly Food",
                    Amount = 500,
                    UserId = "user1",
                    CategoryId = 1,
                    Category = new Category { Name = "Food" },
                    StartDate = new DateTime(2026, 1, 1),
                    EndDate = new DateTime(2026, 1, 31)
                }
            };

            _budgetRepositoryMock
                .Setup(r => r.GetAllByUserIdAsync("user1"))
                .ReturnsAsync(budgets);

            _budgetRepositoryMock
                .Setup(r => r.GetSpentAmountAsync(
                    "user1", 1,
                    It.IsAny<DateTime>(),
                    It.IsAny<DateTime>()))
                .ReturnsAsync(200m);

            var result = await _service.GetAllBudgetsAsync("user1");

            Assert.Single(result);
            Assert.Equal("Monthly Food", result[0].Name);
            Assert.Equal(200m, result[0].SpentAmount);
            Assert.Equal(300m, result[0].RemainingAmount);
            Assert.False(result[0].IsExceeded);
        }

        [Fact]
        public async Task GetBudgetByIdAsync_ReturnsBudget()
        {
            var budget = new Budget
            {
                Id = 1,
                Name = "Monthly Food",
                Amount = 500,
                UserId = "user1",
                CategoryId = 1,
                Category = new Category { Name = "Food" },
                StartDate = new DateTime(2026, 1, 1),
                EndDate = new DateTime(2026, 1, 31)
            };

            _budgetRepositoryMock
                .Setup(r => r.GetByIdAsync(1, "user1"))
                .ReturnsAsync(budget);

            _budgetRepositoryMock
                .Setup(r => r.GetSpentAmountAsync(
                    "user1", 1,
                    It.IsAny<DateTime>(),
                    It.IsAny<DateTime>()))
                .ReturnsAsync(100m);

            var result = await _service.GetBudgetByIdAsync(1, "user1");

            Assert.NotNull(result);
            Assert.Equal("Monthly Food", result.Name);
            Assert.Equal(100m, result.SpentAmount);
            Assert.Equal(400m, result.RemainingAmount);
        }

        [Fact]
        public async Task GetBudgetByIdAsync_ReturnsNullWhenNotFound()
        {
            _budgetRepositoryMock
                .Setup(r => r.GetByIdAsync(1, "user1"))
                .ReturnsAsync((Budget?)null);

            var result = await _service.GetBudgetByIdAsync(1, "user1");

            Assert.Null(result);
        }

        [Fact]
        public async Task CreateBudgetAsync_CreatesBudget()
        {
            var category = new Category
            {
                Id = 1,
                Name = "Food",
                Type = CategoryType.Expense
            };

            _categoryRepositoryMock
                .Setup(r => r.GetByIdAsync(1, "user1"))
                .ReturnsAsync(category);

            var dto = new CreateBudgetDto
            {
                Name = "Monthly Food",
                Amount = 500,
                StartDate = new DateTime(2026, 1, 1),
                EndDate = new DateTime(2026, 1, 31),
                CategoryId = 1
            };

            _budgetRepositoryMock
                .Setup(r => r.GetSpentAmountAsync(
                    "user1", 1,
                    It.IsAny<DateTime>(),
                    It.IsAny<DateTime>()))
                .ReturnsAsync(0m);

            var result = await _service.CreateBudgetAsync(dto, "user1");

            Assert.Equal("Monthly Food", result.Name);
            Assert.Equal(500m, result.Amount);
            Assert.Equal(0m, result.SpentAmount);
            Assert.Equal(500m, result.RemainingAmount);
            Assert.Equal("Food", result.CategoryName);

            _budgetRepositoryMock.Verify(
                r => r.AddAsync(It.IsAny<Budget>()), Times.Once);

            _budgetRepositoryMock.Verify(
                r => r.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public async Task CreateBudgetAsync_RejectsEmptyName()
        {
            var dto = new CreateBudgetDto
            {
                Name = " ",
                Amount = 500,
                StartDate = new DateTime(2026, 1, 1),
                EndDate = new DateTime(2026, 1, 31),
                CategoryId = 1
            };

            await Assert.ThrowsAsync<InvalidOperationException>(
                () => _service.CreateBudgetAsync(dto, "user1"));
        }

        [Fact]
        public async Task CreateBudgetAsync_RejectsZeroAmount()
        {
            var dto = new CreateBudgetDto
            {
                Name = "Food",
                Amount = 0,
                StartDate = new DateTime(2026, 1, 1),
                EndDate = new DateTime(2026, 1, 31),
                CategoryId = 1
            };

            await Assert.ThrowsAsync<InvalidOperationException>(
                () => _service.CreateBudgetAsync(dto, "user1"));
        }

        [Fact]
        public async Task CreateBudgetAsync_RejectsNegativeAmount()
        {
            var dto = new CreateBudgetDto
            {
                Name = "Food",
                Amount = -100,
                StartDate = new DateTime(2026, 1, 1),
                EndDate = new DateTime(2026, 1, 31),
                CategoryId = 1
            };

            await Assert.ThrowsAsync<InvalidOperationException>(
                () => _service.CreateBudgetAsync(dto, "user1"));
        }

        [Fact]
        public async Task CreateBudgetAsync_RejectsEndDateBeforeStartDate()
        {
            var dto = new CreateBudgetDto
            {
                Name = "Food",
                Amount = 500,
                StartDate = new DateTime(2026, 1, 31),
                EndDate = new DateTime(2026, 1, 1),
                CategoryId = 1
            };

            await Assert.ThrowsAsync<InvalidOperationException>(
                () => _service.CreateBudgetAsync(dto, "user1"));
        }

        [Fact]
        public async Task CreateBudgetAsync_RejectsCategoryNotFound()
        {
            _categoryRepositoryMock
                .Setup(r => r.GetByIdAsync(1, "user1"))
                .ReturnsAsync((Category?)null);

            var dto = new CreateBudgetDto
            {
                Name = "Food",
                Amount = 500,
                StartDate = new DateTime(2026, 1, 1),
                EndDate = new DateTime(2026, 1, 31),
                CategoryId = 1
            };

            await Assert.ThrowsAsync<InvalidOperationException>(
                () => _service.CreateBudgetAsync(dto, "user1"));
        }

        [Fact]
        public async Task CreateBudgetAsync_RejectsIncomeCategory()
        {
            var category = new Category
            {
                Id = 1,
                Name = "Salary",
                Type = CategoryType.Income
            };

            _categoryRepositoryMock
                .Setup(r => r.GetByIdAsync(1, "user1"))
                .ReturnsAsync(category);

            var dto = new CreateBudgetDto
            {
                Name = "Salary Budget",
                Amount = 1000,
                StartDate = new DateTime(2026, 1, 1),
                EndDate = new DateTime(2026, 1, 31),
                CategoryId = 1
            };

            await Assert.ThrowsAsync<InvalidOperationException>(
                () => _service.CreateBudgetAsync(dto, "user1"));
        }

        [Fact]
        public async Task DeleteBudgetAsync_DeletesBudget()
        {
            var budget = new Budget
            {
                Id = 1,
                Name = "Food",
                Amount = 500,
                UserId = "user1",
                CategoryId = 1
            };

            _budgetRepositoryMock
                .Setup(r => r.GetByIdAsync(1, "user1"))
                .ReturnsAsync(budget);

            var result = await _service.DeleteBudgetAsync(1, "user1");

            Assert.True(result);

            _budgetRepositoryMock.Verify(
                r => r.DeleteAsync(budget), Times.Once);

            _budgetRepositoryMock.Verify(
                r => r.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public async Task DeleteBudgetAsync_ReturnsFalseWhenNotFound()
        {
            _budgetRepositoryMock
                .Setup(r => r.GetByIdAsync(1, "user1"))
                .ReturnsAsync((Budget?)null);

            var result = await _service.DeleteBudgetAsync(1, "user1");

            Assert.False(result);

            _budgetRepositoryMock.Verify(
                r => r.DeleteAsync(It.IsAny<Budget>()), Times.Never);
        }

        [Fact]
        public async Task GetBudgetByIdAsync_MarksBudgetAsExceeded()
        {
            var budget = new Budget
            {
                Id = 1,
                Name = "Food",
                Amount = 500,
                UserId = "user1",
                CategoryId = 1,
                Category = new Category { Name = "Food" },
                StartDate = new DateTime(2026, 1, 1),
                EndDate = new DateTime(2026, 1, 31)
            };

            _budgetRepositoryMock
                .Setup(r => r.GetByIdAsync(1, "user1"))
                .ReturnsAsync(budget);

            _budgetRepositoryMock
                .Setup(r => r.GetSpentAmountAsync(
                    "user1", 1,
                    It.IsAny<DateTime>(),
                    It.IsAny<DateTime>()))
                .ReturnsAsync(600m);

            var result = await _service.GetBudgetByIdAsync(1, "user1");

            Assert.NotNull(result);
            Assert.Equal(600m, result.SpentAmount);
            Assert.Equal(-100m, result.RemainingAmount);
            Assert.True(result.IsExceeded);
        }
    }
}
