
using FinanceMarketSimulator.BLL.DTOs;
using FinanceMarketSimulator.DAL.Data;
using FinanceMarketSimulator.DAL.Entities;
using FinanceMarketSimulator.DAL.Enums;
using Microsoft.EntityFrameworkCore;

namespace FinanceMarketSimulator.BLL.Services
{
    public class TransactionService : ITransactionService
    {
        private readonly ApplicationDbContext _context;

        public TransactionService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<TransactionDto>> GetAllTransactionsAsync(
            string userId)
        {
            return await _context.Transactions
                .Where(t => t.UserId == userId)
                .Include(t => t.Category)
                .OrderByDescending(t => t.TransactionDate)
                .Select(t => new TransactionDto
                {
                    Id = t.Id,
                    Type = t.Type,
                    Description = t.Description,
                    Amount = t.Amount,
                    TransactionDate = t.TransactionDate,
                    CategoryId = t.CategoryId,
                    CategoryName = t.Category != null
                        ? t.Category.Name
                        : null
                })
                .ToListAsync();
        }

        public async Task<TransactionDto?> GetTransactionByIdAsync(
            int id, string userId)
        {
            var transaction = await _context.Transactions
                .Include(t => t.Category)
                .FirstOrDefaultAsync(t =>
                    t.Id == id && t.UserId == userId);

            if (transaction == null)
            {
                return null;
            }

            return new TransactionDto
            {
                Id = transaction.Id,
                Type = transaction.Type,
                Description = transaction.Description,
                Amount = transaction.Amount,
                TransactionDate = transaction.TransactionDate,
                CategoryId = transaction.CategoryId,
                CategoryName = transaction.Category?.Name
            };
        }

        public async Task<TransactionDto> CreateTransactionAsync(
            CreateTransactionDto dto, string userId)
        {
            if (dto.Amount <= 0)
                throw new InvalidOperationException(
                    "Amount must be greater than zero.");

            if (string.IsNullOrWhiteSpace(dto.Description))
                throw new InvalidOperationException(
                    "Transaction description is required.");

            if (!Enum.IsDefined(typeof(TransactionType), dto.Type))
                throw new InvalidOperationException(
                    "Invalid transaction type.");

            Category? category = null;

            if (dto.Type == TransactionType.Transfer)
            {
                if (dto.CategoryId != null)
                    throw new InvalidOperationException(
                        "Transfer transactions cannot have a category.");
            }
            else
            {
                if (dto.CategoryId == null)
                    throw new InvalidOperationException(
                        "A category is required for income and expenses.");

                category = await _context.Categories
                    .FirstOrDefaultAsync(c =>
                        c.Id == dto.CategoryId &&
                        c.UserId == userId);

                if (category == null)
                    throw new InvalidOperationException(
                        "Category not found.");

                if (dto.Type == TransactionType.Income &&
                    category.Type != CategoryType.Income)
                    throw new InvalidOperationException(
                        "Please select an income category.");

                if (dto.Type == TransactionType.Expense &&
                    category.Type != CategoryType.Expense)
                    throw new InvalidOperationException(
                        "Please select an expense category.");
            }

            var transaction = new Transaction
            {
                Type = dto.Type,
                Description = dto.Description.Trim(),
                Amount = dto.Amount,
                TransactionDate = dto.TransactionDate,
                UserId = userId,
                CategoryId = dto.CategoryId
            };

            _context.Transactions.Add(transaction);

            await _context.SaveChangesAsync();

            return new TransactionDto
            {
                Id = transaction.Id,
                Type = transaction.Type,
                Description = transaction.Description,
                Amount = transaction.Amount,
                TransactionDate = transaction.TransactionDate,
                CategoryId = transaction.CategoryId,
                CategoryName = category?.Name
            };
        }

        public async Task<bool> DeleteTransactionAsync(
            int id, string userId)
        {
            var transaction = await _context.Transactions
                .FirstOrDefaultAsync(t =>
                    t.Id == id && t.UserId == userId);

            if (transaction == null)
                return false;

            _context.Transactions.Remove(transaction);

            await _context.SaveChangesAsync();

            return true;
        }
    }
}
