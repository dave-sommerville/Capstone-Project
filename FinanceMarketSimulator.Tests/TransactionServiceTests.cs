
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

        // GET ALL

        [Fact]
        public async Task GetAllTransactionsAsync_ReturnsTransactions()
        {
            var transactions = new List<Transaction>
            {
                new Transaction
                {
                    Id = 1,
                    Type = TransactionType.Income,
                    Description = "Salary",
                    Amount = 2000
                }
            };

            _transactionRepositoryMock
                .Setup(r => r.GetAllByUserIdAsync("user1"))
                .ReturnsAsync(transactions);

            var result = await _service.GetAllTransactionsAsync("user1");

            Assert.Single(result);
            Assert.Equal("Salary", result[0].Description);
        }

        // GET BY ID

        [Fact]
        public async Task GetTransactionByIdAsync_ReturnsTransaction()
        {
            var transaction = new Transaction
            {
                Id = 1,
                Type = TransactionType.Income,
                Description = "Salary",
                Amount = 2000
            };

            _transactionRepositoryMock
                .Setup(r => r.GetByIdAsync(1, "user1"))
                .ReturnsAsync(transaction);

            var result = await _service.GetTransactionByIdAsync(1, "user1");

            Assert.NotNull(result);
            Assert.Equal("Salary", result.Description);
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

        // CREATE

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

            Assert.NotNull(result);
            Assert.Equal(TransactionType.Income, result.Type);
            Assert.Equal(2000, result.Amount);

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
                Id = 1,
                Name = "Food",
                Type = CategoryType.Expense
            };

            _categoryRepositoryMock
                .Setup(r => r.GetByIdAsync(1, "user1"))
                .ReturnsAsync(category);

            var dto = new CreateTransactionDto
            {
                Type = TransactionType.Expense,
                Description = "Groceries",
                Amount = 100,
                TransactionDate = DateTime.Now,
                CategoryId = 1
            };

            var result = await _service.CreateTransactionAsync(dto, "user1");

            Assert.NotNull(result);
            Assert.Equal(TransactionType.Expense, result.Type);
            Assert.Equal(100, result.Amount);

            _transactionRepositoryMock.Verify(
                r => r.AddAsync(It.IsAny<Transaction>()), Times.Once);
        }

        [Fact]
        public async Task CreateTransactionAsync_CreatesTransferWithoutCategory()
        {
            var dto = new CreateTransactionDto
            {
                Type = TransactionType.Transfer,
                Description = "Transfer",
                Amount = 100,
                TransactionDate = DateTime.Now,
                CategoryId = null
            };

            var result = await _service.CreateTransactionAsync(dto, "user1");

            Assert.NotNull(result);
            Assert.Equal(TransactionType.Transfer, result.Type);
            Assert.Null(result.CategoryId);

            _transactionRepositoryMock.Verify(
                r => r.AddAsync(It.IsAny<Transaction>()), Times.Once);
        }

        [Fact]
        public async Task CreateTransactionAsync_RejectsZeroAmount()
        {
            var dto = new CreateTransactionDto
            {
                Type = TransactionType.Transfer,
                Description = "Transfer",
                Amount = 0
            };

            await Assert.ThrowsAsync<InvalidOperationException>(
                () => _service.CreateTransactionAsync(dto, "user1"));
        }

        [Fact]
        public async Task CreateTransactionAsync_RejectsNegativeAmount()
        {
            var dto = new CreateTransactionDto
            {
                Type = TransactionType.Transfer,
                Description = "Transfer",
                Amount = -10
            };

            await Assert.ThrowsAsync<InvalidOperationException>(
                () => _service.CreateTransactionAsync(dto, "user1"));
        }

        [Fact]
        public async Task CreateTransactionAsync_RejectsEmptyDescription()
        {
            var dto = new CreateTransactionDto
            {
                Type = TransactionType.Transfer,
                Description = " ",
                Amount = 100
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
                Amount = 100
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
                Amount = 2000,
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
                Amount = 2000,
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

        // DELETE

        [Fact]
        public async Task DeleteTransactionAsync_DeletesTransaction()
        {
            var transaction = new Transaction { Id = 1 };

            _transactionRepositoryMock
                .Setup(r => r.GetByIdAsync(1, "user1"))
                .ReturnsAsync(transaction);

            _transactionRepositoryMock
                .Setup(r => r.DeleteAsync(transaction))
                .Returns(Task.CompletedTask);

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
        }

        // UPDATE

        [Fact]
        public async Task UpdateTransactionAsync_UpdatesTransactionSuccessfully()
        {
            var transaction = new Transaction
            {
                Id = 1,
                Type = TransactionType.Expense,
                Description = "Old Description",
                Amount = 50,
                CategoryId = 1
            };

            var category = new Category
            {
                Id = 1,
                Name = "Food",
                Type = CategoryType.Expense
            };

            _transactionRepositoryMock
                .Setup(r => r.GetByIdAsync(1, "user1"))
                .ReturnsAsync(transaction);

            _categoryRepositoryMock
                .Setup(r => r.GetByIdAsync(1, "user1"))
                .ReturnsAsync(category);

            var dto = new UpdateTransactionDto
            {
                Type = TransactionType.Expense,
                Description = "New Description",
                Amount = 100,
                TransactionDate = DateTime.Now,
                CategoryId = 1
            };

            var result = await _service.UpdateTransactionAsync(1, dto, "user1");

            Assert.NotNull(result);
            Assert.Equal("New Description", result.Description);
            Assert.Equal(100, result.Amount);
            Assert.Equal("Food", result.CategoryName);

            _transactionRepositoryMock.Verify(
                r => r.UpdateAsync(transaction), Times.Once);

            _transactionRepositoryMock.Verify(
                r => r.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public async Task UpdateTransactionAsync_ReturnsNullWhenNotFound()
        {
            _transactionRepositoryMock
                .Setup(r => r.GetByIdAsync(1, "user1"))
                .ReturnsAsync((Transaction?)null);

            var dto = new UpdateTransactionDto
            {
                Type = TransactionType.Expense,
                Description = "Food",
                Amount = 50,
                CategoryId = 1
            };

            var result = await _service.UpdateTransactionAsync(1, dto, "user1");

            Assert.Null(result);
        }

        [Fact]
        public async Task UpdateTransactionAsync_RejectsEmptyDescription()
        {
            var dto = new UpdateTransactionDto
            {
                Type = TransactionType.Expense,
                Description = " ",
                Amount = 50,
                CategoryId = 1
            };

            await Assert.ThrowsAsync<InvalidOperationException>(
                () => _service.UpdateTransactionAsync(1, dto, "user1"));
        }

        [Fact]
        public async Task UpdateTransactionAsync_RejectsZeroAmount()
        {
            var dto = new UpdateTransactionDto
            {
                Type = TransactionType.Expense,
                Description = "Food",
                Amount = 0,
                CategoryId = 1
            };

            await Assert.ThrowsAsync<InvalidOperationException>(
                () => _service.UpdateTransactionAsync(1, dto, "user1"));
        }

        [Fact]
        public async Task UpdateTransactionAsync_RejectsNegativeAmount()
        {
            var dto = new UpdateTransactionDto
            {
                Type = TransactionType.Expense,
                Description = "Food",
                Amount = -10,
                CategoryId = 1
            };

            await Assert.ThrowsAsync<InvalidOperationException>(
                () => _service.UpdateTransactionAsync(1, dto, "user1"));
        }

        [Fact]
        public async Task UpdateTransactionAsync_RejectsInvalidType()
        {
            var dto = new UpdateTransactionDto
            {
                Type = (TransactionType)999,
                Description = "Test",
                Amount = 50
            };

            await Assert.ThrowsAsync<InvalidOperationException>(
                () => _service.UpdateTransactionAsync(1, dto, "user1"));
        }

        [Fact]
        public async Task UpdateTransactionAsync_RejectsTransferWithCategory()
        {
            // The service checks that the transaction exists first.
            var transaction = new Transaction
            {
                Id = 1,
                UserId = "user1",
                Type = TransactionType.Income,
                Description = "Old transaction",
                Amount = 100
            };

            _transactionRepositoryMock
                .Setup(r => r.GetByIdAsync(1, "user1"))
                .ReturnsAsync(transaction);

            var dto = new UpdateTransactionDto
            {
                Type = TransactionType.Transfer,
                Description = "Transfer",
                Amount = 100,
                TransactionDate = DateTime.Now,
                CategoryId = 1
            };

            await Assert.ThrowsAsync<InvalidOperationException>(
                () => _service.UpdateTransactionAsync(1, dto, "user1"));
        }

        [Fact]
        public async Task UpdateTransactionAsync_RejectsMissingCategory()
        {
            var transaction = new Transaction { Id = 1 };

            _transactionRepositoryMock
                .Setup(r => r.GetByIdAsync(1, "user1"))
                .ReturnsAsync(transaction);

            var dto = new UpdateTransactionDto
            {
                Type = TransactionType.Expense,
                Description = "Food",
                Amount = 50,
                CategoryId = null
            };

            await Assert.ThrowsAsync<InvalidOperationException>(
                () => _service.UpdateTransactionAsync(1, dto, "user1"));
        }

        [Fact]
        public async Task UpdateTransactionAsync_RejectsWrongCategoryType()
        {
            var transaction = new Transaction { Id = 1 };

            var category = new Category
            {
                Id = 1,
                Name = "Salary",
                Type = CategoryType.Income
            };

            _transactionRepositoryMock
                .Setup(r => r.GetByIdAsync(1, "user1"))
                .ReturnsAsync(transaction);

            _categoryRepositoryMock
                .Setup(r => r.GetByIdAsync(1, "user1"))
                .ReturnsAsync(category);

            var dto = new UpdateTransactionDto
            {
                Type = TransactionType.Expense,
                Description = "Food",
                Amount = 50,
                CategoryId = 1
            };

            await Assert.ThrowsAsync<InvalidOperationException>(
                () => _service.UpdateTransactionAsync(1, dto, "user1"));
        }
    }
}
