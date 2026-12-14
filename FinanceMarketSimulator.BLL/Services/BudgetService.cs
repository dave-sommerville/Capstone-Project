
using FinanceMarketSimulator.BLL.DTOs;
using FinanceMarketSimulator.DAL.Entities;
using FinanceMarketSimulator.DAL.Enums;
using FinanceMarketSimulator.DAL.Repositories;

namespace FinanceMarketSimulator.BLL.Services
{
    public class BudgetService : IBudgetService
    {
        private readonly IBudgetRepository _budgetRepository;
        private readonly ICategoryRepository _categoryRepository;

        public BudgetService(
            IBudgetRepository budgetRepository,
            ICategoryRepository categoryRepository)
        {
            _budgetRepository = budgetRepository;
            _categoryRepository = categoryRepository;
        }

        public async Task<List<BudgetDto>> GetAllBudgetsAsync(
            string userId)
        {
            var budgets =
                await _budgetRepository.GetAllByUserIdAsync(userId);

            var result = new List<BudgetDto>();

            foreach (var budget in budgets)
            {
                result.Add(await MapBudgetAsync(budget));
            }

            return result;
        }

        public async Task<BudgetDto?> GetBudgetByIdAsync(
            int id, string userId)
        {
            var budget =
                await _budgetRepository.GetByIdAsync(id, userId);

            if (budget == null)
            {
                return null;
            }

            return await MapBudgetAsync(budget);
        }

        public async Task<BudgetDto> CreateBudgetAsync(
            CreateBudgetDto dto, string userId)
        {
            if (string.IsNullOrWhiteSpace(dto.Name))
            {
                throw new InvalidOperationException(
                    "Budget name is required.");
            }

            if (dto.Amount <= 0)
            {
                throw new InvalidOperationException(
                    "Budget amount must be greater than zero.");
            }

            if (dto.EndDate.Date < dto.StartDate.Date)
            {
                throw new InvalidOperationException(
                    "End date cannot be earlier than start date.");
            }

            var category = await _categoryRepository.GetByIdAsync(
                dto.CategoryId,
                userId);

            if (category == null)
            {
                throw new InvalidOperationException(
                    "Category not found.");
            }

            if (category.Type != CategoryType.Expense)
            {
                throw new InvalidOperationException(
                    "Budgets can only use expense categories.");
            }

            var budget = new Budget
            {
                Name = dto.Name.Trim(),
                Amount = dto.Amount,
                SpentAmount = 0,
                StartDate = dto.StartDate.Date,
                EndDate = dto.EndDate.Date,
                UserId = userId,
                CategoryId = dto.CategoryId,
                Category = category
            };

            await _budgetRepository.AddAsync(budget);
            await _budgetRepository.SaveChangesAsync();

            return await MapBudgetAsync(budget);
        }

        public async Task<bool> DeleteBudgetAsync(
            int id, string userId)
        {
            var budget =
                await _budgetRepository.GetByIdAsync(id, userId);

            if (budget == null)
            {
                return false;
            }

            await _budgetRepository.DeleteAsync(budget);
            await _budgetRepository.SaveChangesAsync();

            return true;
        }

        private async Task<BudgetDto> MapBudgetAsync(
            Budget budget)
        {
            decimal spentAmount =
                await _budgetRepository.GetSpentAmountAsync(
                    budget.UserId,
                    budget.CategoryId,
                    budget.StartDate,
                    budget.EndDate);

            decimal remainingAmount = budget.Amount - spentAmount;

            return new BudgetDto
            {
                Id = budget.Id,
                Name = budget.Name,
                Amount = budget.Amount,
                SpentAmount = spentAmount,
                RemainingAmount = remainingAmount,
                IsExceeded = spentAmount > budget.Amount,
                StartDate = budget.StartDate,
                EndDate = budget.EndDate,
                CategoryId = budget.CategoryId,
                CategoryName = budget.Category?.Name ?? string.Empty
            };
        }
    }
}
