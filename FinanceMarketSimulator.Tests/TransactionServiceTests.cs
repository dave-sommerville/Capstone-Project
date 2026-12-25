
using FinanceMarketSimulator.BLL.DTOs;
using FinanceMarketSimulator.BLL.Services;
using FinanceMarketSimulator.DAL.Entities;
using FinanceMarketSimulator.DAL.Enums;
using FinanceMarketSimulator.DAL.Repositories;
using Moq;
using Xunit;

namespace FinanceMarketSimulator.Tests
{
    public class TransactionServiceTests
    {
        private readonly Mock<ITransactionRepository> _transactionRepositoryMock;
        private readonly Mock<ICategoryRepository> _categoryRepositoryMock;
        private readonly TransactionService _service;

        public TransactionServiceTests()
        {
            _transactionRepositoryMock = new Mock<ITransactionRepository>();
            _categoryRepositoryMock = new Mock<ICategoryRepository>();

            _service = new TransactionService(
                _transactionRepositoryMock.Object,
                _categoryRepositoryMock.Object);
        }

        [Fact]
        public async Task GetAllTransactionsAsync_ReturnsTransactions()
        {
            var transactions = new List<Transaction>
            {
                new Transaction
                {
                    Id = 1,
                    Type = TransactionType.Expense,
                    Description = "Groceries",
                    Amount = 50,
                    TransactionDate = DateTime.Now,
                    CategoryId = 1,
                    Category = new Category { Name = "Food" }
                }
            };

            _transactionRepositoryMock
                .Setup(r => r.GetAllByUserIdAsync("user1"))
                .ReturnsAsync(transactions);

            var result = await _service.GetAllTransactionsAsync("user1");

            Assert.Single(result);
            Assert.Equal("Groceries", result[0].Description);
            Assert.Equal("Food", result[0].CategoryName);
        }

        [Fact]
        public async Task GetTransactionByIdAsync_ReturnsTransaction()
        {
            var transaction = new Transaction
            {
                Id = 1,
                Type = TransactionType.Expense,
                Description = "Shopping",
                Amount = 100,
                TransactionDate = DateTime.Now
            };

            _transactionRepositoryMock
                .Setup(r => r.GetByIdAsync(1, "user1"))
                .ReturnsAsync(transaction);

            var result = await _service.GetTransactionByIdAsync(1, "user1");

            Assert.NotNull(result);
            Assert.Equal("Shopping", result.Description);
            Assert.Equal(100, result.Amount);
        }

        [Fact]
        public async Task GetTransactionByIdAsync_ReturnsNullWhenNotFound()
        {
            _transactionRepositoryMock
                .Setup(r => r.GetByIdAsync(1, "user1"))
                .ReturnsAsync((Transaction?)null);

            var result = await _service.GetTransactionByIdAsync(1, "user1");

            Assert.Null(result);
        }

        [Fact]
        public async Task CreateTransactionAsync_CreatesIncomeTransaction()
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

            var dto = new CreateTransactionDto
            {
                Type = TransactionType.Income,
                Description = "Monthly salary",
                Amount = 2000,
                TransactionDate = DateTime.Now,
                CategoryId = 1
            };

            var result = await _service.CreateTransactionAsync(dto, "user1");

            Assert.Equal(TransactionType.Income, result.Type);
            Assert.Equal("Monthly salary", result.Description);
            Assert.Equal("Salary", result.CategoryName);

            _transactionRepositoryMock.Verify(
                r => r.AddAsync(It.IsAny<Transaction>()), Times.Once);

            _transactionRepositoryMock.Verify(
                r => r.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public async Task CreateTransactionAsync_CreatesExpenseTransaction()
        {
            var category = new Category
            {
                Id = 2,
                Name = "Food",
                Type = CategoryType.Expense
            };

            _categoryRepositoryMock
                .Setup(r => r.GetByIdAsync(2, "user1"))
                .ReturnsAsync(category);

            var dto = new CreateTransactionDto
            {
                Type = TransactionType.Expense,
                Description = "Lunch",
                Amount = 25,
                TransactionDate = DateTime.Now,
                CategoryId = 2
            };

            var result = await _service.CreateTransactionAsync(dto, "user1");

            Assert.Equal(TransactionType.Expense, result.Type);
            Assert.Equal("Lunch", result.Description);
            Assert.Equal("Food", result.CategoryName);
        }

        [Fact]
        public async Task CreateTransactionAsync_CreatesTransferWithoutCategory()
        {
            var dto = new CreateTransactionDto
            {
                Type = TransactionType.Transfer,
                Description = "Money transfer",
                Amount = 100,
                TransactionDate = DateTime.Now,
                CategoryId = null
            };

            var result = await _service.CreateTransactionAsync(dto, "user1");

            Assert.Equal(TransactionType.Transfer, result.Type);
            Assert.Null(result.CategoryId);
            Assert.Null(result.CategoryName);

            _categoryRepositoryMock.Verify(
                r => r.GetByIdAsync(It.IsAny<int>(), It.IsAny<string>()),
                Times.Never);

            _transactionRepositoryMock.Verify(
                r => r.AddAsync(It.IsAny<Transaction>()), Times.Once);
        }

        [Fact]
        public async Task CreateTransactionAsync_RejectsZeroAmount()
        {
            var dto = new CreateTransactionDto
            {
                Type = TransactionType.Expense,
                Description = "Food",
                Amount = 0,
                CategoryId = 1
            };

            await Assert.ThrowsAsync<InvalidOperationException>(
                () => _service.CreateTransactionAsync(dto, "user1"));
        }

        [Fact]
        public async Task CreateTransactionAsync_RejectsNegativeAmount()
        {
            var dto = new CreateTransactionDto
            {
                Type = TransactionType.Expense,
                Description = "Food",
                Amount = -10,
                CategoryId = 1
            };

            await Assert.ThrowsAsync<InvalidOperationException>(
                () => _service.CreateTransactionAsync(dto, "user1"));
        }

        [Fact]
        public async Task CreateTransactionAsync_RejectsEmptyDescription()
        {
            var dto = new CreateTransactionDto
            {
                Type = TransactionType.Expense,
                Description = " ",
                Amount = 50,
                CategoryId = 1
            };

            await Assert.ThrowsAsync<InvalidOperationException>(
                () => _service.CreateTransactionAsync(dto, "user1"));
        }

        [Fact]
        public async Task CreateTransactionAsync_RejectsInvalidTransactionType()
        {
            var dto = new CreateTransactionDto
            {
                Type = (TransactionType)999,
                Description = "Test",
                Amount = 50
            };

            await Assert.ThrowsAsync<InvalidOperationException>(
                () => _service.CreateTransactionAsync(dto, "user1"));
        }

        [Fact]
        public async Task CreateTransactionAsync_RejectsTransferWithCategory()
        {
            var dto = new CreateTransactionDto
            {
                Type = TransactionType.Transfer,
                Description = "Transfer",
                Amount = 100,
                CategoryId = 1
            };

            await Assert.ThrowsAsync<InvalidOperationException>(
                () => _service.CreateTransactionAsync(dto, "user1"));
        }

        [Fact]
        public async Task CreateTransactionAsync_RejectsIncomeWithoutCategory()
        {
            var dto = new CreateTransactionDto
            {
                Type = TransactionType.Income,
                Description = "Salary",
                Amount = 1000,
                CategoryId = null
            };

            await Assert.ThrowsAsync<InvalidOperationException>(
                () => _service.CreateTransactionAsync(dto, "user1"));
        }

        [Fact]
        public async Task CreateTransactionAsync_RejectsExpenseWithoutCategory()
        {
            var dto = new CreateTransactionDto
            {
                Type = TransactionType.Expense,
                Description = "Food",
                Amount = 50,
                CategoryId = null
            };

            await Assert.ThrowsAsync<InvalidOperationException>(
                () => _service.CreateTransactionAsync(dto, "user1"));
        }

        [Fact]
        public async Task CreateTransactionAsync_RejectsCategoryNotFound()
        {
            _categoryRepositoryMock
                .Setup(r => r.GetByIdAsync(1, "user1"))
                .ReturnsAsync((Category?)null);

            var dto = new CreateTransactionDto
            {
                Type = TransactionType.Expense,
                Description = "Food",
                Amount = 50,
                CategoryId = 1
            };

            await Assert.ThrowsAsync<InvalidOperationException>(
                () => _service.CreateTransactionAsync(dto, "user1"));
        }

        [Fact]
        public async Task CreateTransactionAsync_RejectsWrongIncomeCategoryType()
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

            var dto = new CreateTransactionDto
            {
                Type = TransactionType.Income,
                Description = "Salary",
                Amount = 1000,
                CategoryId = 1
            };

            await Assert.ThrowsAsync<InvalidOperationException>(
                () => _service.CreateTransactionAsync(dto, "user1"));
        }

        [Fact]
        public async Task CreateTransactionAsync_RejectsWrongExpenseCategoryType()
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

            var dto = new CreateTransactionDto
            {
                Type = TransactionType.Expense,
                Description = "Food",
                Amount = 50,
                CategoryId = 1
            };

            await Assert.ThrowsAsync<InvalidOperationException>(
                () => _service.CreateTransactionAsync(dto, "user1"));
        }

        [Fact]
        public async Task DeleteTransactionAsync_DeletesTransaction()
        {
            var transaction = new Transaction
            {
                Id = 1,
                Description = "Shopping",
                Amount = 50
            };

            _transactionRepositoryMock
                .Setup(r => r.GetByIdAsync(1, "user1"))
                .ReturnsAsync(transaction);

            var result = await _service.DeleteTransactionAsync(1, "user1");

            Assert.True(result);

            _transactionRepositoryMock.Verify(
                r => r.DeleteAsync(transaction), Times.Once);

            _transactionRepositoryMock.Verify(
                r => r.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public async Task DeleteTransactionAsync_ReturnsFalseWhenNotFound()
        {
            _transactionRepositoryMock
                .Setup(r => r.GetByIdAsync(1, "user1"))
                .ReturnsAsync((Transaction?)null);

            var result = await _service.DeleteTransactionAsync(1, "user1");

            Assert.False(result);

            _transactionRepositoryMock.Verify(
                r => r.DeleteAsync(It.IsAny<Transaction>()), Times.Never);
        }
    }
}
