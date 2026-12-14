
using FinanceMarketSimulator.BLL.DTOs;
using FinanceMarketSimulator.DAL.Data;
using FinanceMarketSimulator.DAL.Entities;
using FinanceMarketSimulator.DAL.Enums;
using Microsoft.EntityFrameworkCore;

namespace FinanceMarketSimulator.BLL.Services
{
    public class BudgetService : IBudgetService
    {
        private readonly ApplicationDbContext _context;

        public BudgetService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<BudgetDto>> GetAllBudgetsAsync(
            string userId)
        {
            var budgets = await _context.Budgets
                .Include(b => b.Category)
                .Where(b => b.UserId == userId)
                .ToListAsync();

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
            var budget = await _context.Budgets
                .Include(b => b.Category)
                .FirstOrDefaultAsync(b =>
                    b.Id == id && b.UserId == userId);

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

            var category = await _context.Categories
                .FirstOrDefaultAsync(c =>
                    c.Id == dto.CategoryId &&
                    c.UserId == userId);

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

            _context.Budgets.Add(budget);

            await _context.SaveChangesAsync();

            return await MapBudgetAsync(budget);
        }

        public async Task<bool> DeleteBudgetAsync(
            int id, string userId)
        {
            var budget = await _context.Budgets
                .FirstOrDefaultAsync(b =>
                    b.Id == id && b.UserId == userId);

            if (budget == null)
            {
                return false;
            }

            _context.Budgets.Remove(budget);

            await _context.SaveChangesAsync();

            return true;
        }

        private async Task<BudgetDto> MapBudgetAsync(
            Budget budget)
        {
            decimal spentAmount = await _context.Transactions
                .Where(t =>
                    t.UserId == budget.UserId &&
                    t.CategoryId == budget.CategoryId &&
                    t.Type == TransactionType.Expense &&
                    t.TransactionDate >= budget.StartDate.Date &&
                    t.TransactionDate < budget.EndDate.Date.AddDays(1))
                .Select(t => (decimal?)t.Amount)
                .SumAsync() ?? 0;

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
