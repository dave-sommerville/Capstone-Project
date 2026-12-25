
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
            // Arrange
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

            // Act
            var result = await _service.GetAllCategoriesAsync("user1");

            // Assert
            Assert.Single(result);
            Assert.Equal("Salary", result[0].Name);
            Assert.Equal(CategoryType.Income, result[0].Type);
        }

        [Fact]
        public async Task GetCategoryByIdAsync_ReturnsCategory()
        {
            // Arrange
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

            // Act
            var result = await _service.GetCategoryByIdAsync(1, "user1");

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Food", result.Name);
            Assert.Equal(CategoryType.Expense, result.Type);
        }

        [Fact]
        public async Task GetCategoryByIdAsync_ReturnsNullWhenNotFound()
        {
            // Arrange
            _repositoryMock
                .Setup(r => r.GetByIdAsync(1, "user1"))
                .ReturnsAsync((Category?)null);

            // Act
            var result = await _service.GetCategoryByIdAsync(1, "user1");

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task CreateCategoryAsync_CreatesCategory()
        {
            // Arrange
            var dto = new CreateCategoryDto
            {
                Name = "  Salary  ",
                Type = CategoryType.Income
            };

            // Act
            var result = await _service.CreateCategoryAsync(dto, "user1");

            // Assert
            Assert.Equal("Salary", result.Name);
            Assert.Equal(CategoryType.Income, result.Type);

            _repositoryMock.Verify(
                r => r.AddAsync(It.Is<Category>(c =>
                    c.Name == "Salary" &&
                    c.UserId == "user1" &&
                    c.Type == CategoryType.Income)),
                Times.Once);

            _repositoryMock.Verify(
                r => r.SaveChangesAsync(),
                Times.Once);
        }

        [Fact]
        public async Task CreateCategoryAsync_ThrowsExceptionWhenNameIsEmpty()
        {
            // Arrange
            var dto = new CreateCategoryDto
            {
                Name = " ",
                Type = CategoryType.Income
            };

            // Act and Assert
            await Assert.ThrowsAsync<InvalidOperationException>(
                () => _service.CreateCategoryAsync(dto, "user1"));
        }

        [Fact]
        public async Task CreateCategoryAsync_ThrowsExceptionForInvalidType()
        {
            // Arrange
            var dto = new CreateCategoryDto
            {
                Name = "Other",
                Type = (CategoryType)999
            };

            // Act and Assert
            await Assert.ThrowsAsync<InvalidOperationException>(
                () => _service.CreateCategoryAsync(dto, "user1"));
        }

        [Fact]
        public async Task DeleteCategoryAsync_DeletesUnusedCategory()
        {
            // Arrange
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

            // Act
            var result = await _service.DeleteCategoryAsync(1, "user1");

            // Assert
            Assert.True(result);

            _repositoryMock.Verify(
                r => r.DeleteAsync(category),
                Times.Once);

            _repositoryMock.Verify(
                r => r.SaveChangesAsync(),
                Times.Once);
        }

        [Fact]
        public async Task DeleteCategoryAsync_ThrowsExceptionWhenCategoryIsUsed()
        {
            // Arrange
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

            // Act and Assert
            await Assert.ThrowsAsync<InvalidOperationException>(
                () => _service.DeleteCategoryAsync(1, "user1"));
        }

        [Fact]
        public async Task DeleteCategoryAsync_ReturnsFalseWhenCategoryNotFound()
        {
            // Arrange
            _repositoryMock
                .Setup(r => r.GetByIdAsync(1, "user1"))
                .ReturnsAsync((Category?)null);

            // Act
            var result = await _service.DeleteCategoryAsync(1, "user1");

            Assert.False(result);
        }
    }
}
