
using FinanceMarketSimulator.BLL.DTOs;
using FinanceMarketSimulator.BLL.Services;
using FinanceMarketSimulator.DAL.Entities;
using FinanceMarketSimulator.DAL.Enums;
using FinanceMarketSimulator.DAL.Repositories;
using Moq;
using Xunit;

namespace FinanceMarketSimulator.Tests
{
    public class CategoryServiceTests
    {
        private readonly Mock<ICategoryRepository> _repositoryMock;
        private readonly CategoryService _service;

        public CategoryServiceTests()
        {
            _repositoryMock = new Mock<ICategoryRepository>();
            _service = new CategoryService(_repositoryMock.Object);
        }

        [Fact]
        public async Task GetAllCategoriesAsync_ReturnsCategories()
        {
            var categories = new List<Category>
            {
                new Category
                {
                    Id = 1,
                    Name = "Salary",
                    Type = CategoryType.Income,
                    UserId = "user1"
                }
            };

            _repositoryMock
                .Setup(r => r.GetAllByUserIdAsync("user1"))
                .ReturnsAsync(categories);

            var result = await _service.GetAllCategoriesAsync("user1");

            Assert.Single(result);
            Assert.Equal("Salary", result[0].Name);
            Assert.Equal(CategoryType.Income, result[0].Type);
        }

        [Fact]
        public async Task GetCategoryByIdAsync_ReturnsCategory()
        {
            var category = new Category
            {
                Id = 1,
                Name = "Food",
                Type = CategoryType.Expense,
                UserId = "user1"
            };

            _repositoryMock
                .Setup(r => r.GetByIdAsync(1, "user1"))
                .ReturnsAsync(category);

            var result = await _service.GetCategoryByIdAsync(1, "user1");

            Assert.NotNull(result);
            Assert.Equal("Food", result.Name);
            Assert.Equal(CategoryType.Expense, result.Type);
        }

        [Fact]
        public async Task GetCategoryByIdAsync_ReturnsNullWhenNotFound()
        {
            _repositoryMock
                .Setup(r => r.GetByIdAsync(1, "user1"))
                .ReturnsAsync((Category?)null);

            var result = await _service.GetCategoryByIdAsync(1, "user1");

            Assert.Null(result);
        }

        [Fact]
        public async Task CreateCategoryAsync_CreatesCategory()
        {
            var dto = new CreateCategoryDto
            {
                Name = "  Salary  ",
                Type = CategoryType.Income
            };

            var result = await _service.CreateCategoryAsync(dto, "user1");

            Assert.Equal("Salary", result.Name);
            Assert.Equal(CategoryType.Income, result.Type);

            _repositoryMock.Verify(
                r => r.AddAsync(It.Is<Category>(c =>
                    c.Name == "Salary" &&
                    c.UserId == "user1" &&
                    c.Type == CategoryType.Income)),
                Times.Once);

            _repositoryMock.Verify(
                r => r.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public async Task CreateCategoryAsync_ThrowsExceptionWhenNameIsEmpty()
        {
            var dto = new CreateCategoryDto
            {
                Name = " ",
                Type = CategoryType.Income
            };

            await Assert.ThrowsAsync<InvalidOperationException>(
                () => _service.CreateCategoryAsync(dto, "user1"));
        }

        [Fact]
        public async Task CreateCategoryAsync_ThrowsExceptionForInvalidType()
        {
            var dto = new CreateCategoryDto
            {
                Name = "Other",
                Type = (CategoryType)999
            };

            await Assert.ThrowsAsync<InvalidOperationException>(
                () => _service.CreateCategoryAsync(dto, "user1"));
        }

        [Fact]
        public async Task DeleteCategoryAsync_DeletesUnusedCategory()
        {
            var category = new Category
            {
                Id = 1,
                Name = "Food",
                Type = CategoryType.Expense,
                UserId = "user1"
            };

            _repositoryMock
                .Setup(r => r.GetByIdAsync(1, "user1"))
                .ReturnsAsync(category);

            _repositoryMock
                .Setup(r => r.HasTransactionsOrBudgetsAsync(1, "user1"))
                .ReturnsAsync(false);

            var result = await _service.DeleteCategoryAsync(1, "user1");

            Assert.True(result);

            _repositoryMock.Verify(
                r => r.DeleteAsync(category), Times.Once);

            _repositoryMock.Verify(
                r => r.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public async Task DeleteCategoryAsync_ThrowsExceptionWhenCategoryIsUsed()
        {
            var category = new Category
            {
                Id = 1,
                Name = "Food",
                Type = CategoryType.Expense,
                UserId = "user1"
            };

            _repositoryMock
                .Setup(r => r.GetByIdAsync(1, "user1"))
                .ReturnsAsync(category);

            _repositoryMock
                .Setup(r => r.HasTransactionsOrBudgetsAsync(1, "user1"))
                .ReturnsAsync(true);

            await Assert.ThrowsAsync<InvalidOperationException>(
                () => _service.DeleteCategoryAsync(1, "user1"));
        }

        [Fact]
        public async Task DeleteCategoryAsync_ReturnsFalseWhenCategoryNotFound()
        {
            _repositoryMock
                .Setup(r => r.GetByIdAsync(1, "user1"))
                .ReturnsAsync((Category?)null);

            var result = await _service.DeleteCategoryAsync(1, "user1");

            Assert.False(result);
        }

        [Fact]
        public async Task UpdateCategoryAsync_UpdatesCategorySuccessfully()
        {
            var category = new Category
            {
                Id = 1,
                Name = "Old Name",
                Type = CategoryType.Expense
            };

            _repositoryMock
                .Setup(r => r.GetByIdAsync(1, "user1"))
                .ReturnsAsync(category);

            _repositoryMock
                .Setup(r => r.HasTransactionsOrBudgetsAsync(1, "user1"))
                .ReturnsAsync(false);

            var dto = new UpdateCategoryDto
            {
                Name = "New Name",
                Type = CategoryType.Expense
            };

            var result = await _service.UpdateCategoryAsync(1, dto, "user1");

            Assert.NotNull(result);
            Assert.Equal("New Name", result.Name);
            Assert.Equal(CategoryType.Expense, result.Type);

            _repositoryMock.Verify(
                r => r.UpdateAsync(category), Times.Once);

            _repositoryMock.Verify(
                r => r.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public async Task UpdateCategoryAsync_ReturnsNullWhenCategoryNotFound()
        {
            _repositoryMock
                .Setup(r => r.GetByIdAsync(1, "user1"))
                .ReturnsAsync((Category?)null);

            var dto = new UpdateCategoryDto
            {
                Name = "New Name",
                Type = CategoryType.Expense
            };

            var result = await _service.UpdateCategoryAsync(1, dto, "user1");

            Assert.Null(result);
        }

        [Fact]
        public async Task UpdateCategoryAsync_RejectsEmptyName()
        {
            var dto = new UpdateCategoryDto
            {
                Name = " ",
                Type = CategoryType.Expense
            };

            await Assert.ThrowsAsync<InvalidOperationException>(
                () => _service.UpdateCategoryAsync(1, dto, "user1"));
        }

        [Fact]
        public async Task UpdateCategoryAsync_RejectsChangingTypeWhenCategoryIsUsed()
        {
            var category = new Category
            {
                Id = 1,
                Name = "Food",
                Type = CategoryType.Expense
            };

            _repositoryMock
                .Setup(r => r.GetByIdAsync(1, "user1"))
                .ReturnsAsync(category);

            _repositoryMock
                .Setup(r => r.HasTransactionsOrBudgetsAsync(1, "user1"))
                .ReturnsAsync(true);

            var dto = new UpdateCategoryDto
            {
                Name = "Salary",
                Type = CategoryType.Income
            };

            await Assert.ThrowsAsync<InvalidOperationException>(
                () => _service.UpdateCategoryAsync(1, dto, "user1"));
        }
    }
}
