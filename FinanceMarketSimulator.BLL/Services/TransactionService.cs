
using FinanceMarketSimulator.BLL.DTOs;
using FinanceMarketSimulator.DAL.Entities;
using FinanceMarketSimulator.DAL.Enums;
using FinanceMarketSimulator.DAL.Repositories;

namespace FinanceMarketSimulator.BLL.Services
{
    public class TransactionService : ITransactionService
    {
        private readonly ITransactionRepository _transactionRepository;
        private readonly ICategoryRepository _categoryRepository;

        public TransactionService(
            ITransactionRepository transactionRepository,
            ICategoryRepository categoryRepository)
        {
            _transactionRepository = transactionRepository;
            _categoryRepository = categoryRepository;
        }

        public async Task<List<TransactionDto>> GetAllTransactionsAsync(
            string userId)
        {
            var transactions =
                await _transactionRepository.GetAllByUserIdAsync(userId);

            return transactions.Select(t => new TransactionDto
            {
                Id = t.Id,
                Type = t.Type,
                Description = t.Description,
                Amount = t.Amount,
                TransactionDate = t.TransactionDate,
                CategoryId = t.CategoryId,
                CategoryName = t.Category?.Name
            }).ToList();
        }

        public async Task<TransactionDto?> GetTransactionByIdAsync(
            int id, string userId)
        {
            var transaction =
                await _transactionRepository.GetByIdAsync(id, userId);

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
            {
                throw new InvalidOperationException(
                    "Transaction amount must be greater than zero.");
            }

            if (string.IsNullOrWhiteSpace(dto.Description))
            {
                throw new InvalidOperationException(
                    "Transaction description is required.");
            }

            if (!Enum.IsDefined(typeof(TransactionType), dto.Type))
            {
                throw new InvalidOperationException(
                    "Invalid transaction type.");
            }

            Category? category = null;

            if (dto.Type == TransactionType.Transfer)
            {
                if (dto.CategoryId != null)
                {
                    throw new InvalidOperationException(
                        "Transfer transactions cannot have a category.");
                }
            }
            else
            {
                if (dto.CategoryId == null)
                {
                    throw new InvalidOperationException(
                        "A category is required for income and expenses.");
                }

                category = await _categoryRepository.GetByIdAsync(
                    dto.CategoryId.Value, userId);

                if (category == null)
                {
                    throw new InvalidOperationException(
                        "Category not found.");
                }

                if (dto.Type == TransactionType.Income &&
                    category.Type != CategoryType.Income)
                {
                    throw new InvalidOperationException(
                        "Please select an income category.");
                }

                if (dto.Type == TransactionType.Expense &&
                    category.Type != CategoryType.Expense)
                {
                    throw new InvalidOperationException(
                        "Please select an expense category.");
                }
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

            await _transactionRepository.AddAsync(transaction);
            await _transactionRepository.SaveChangesAsync();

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

        public async Task<TransactionDto?> UpdateTransactionAsync(
            int id, UpdateTransactionDto dto, string userId)
        {
            if (dto.Amount <= 0)
            {
                throw new InvalidOperationException(
                    "Transaction amount must be greater than zero.");
            }

            if (string.IsNullOrWhiteSpace(dto.Description))
            {
                throw new InvalidOperationException(
                    "Transaction description is required.");
            }

            if (!Enum.IsDefined(typeof(TransactionType), dto.Type))
            {
                throw new InvalidOperationException(
                    "Invalid transaction type.");
            }

            var transaction =
                await _transactionRepository.GetByIdAsync(id, userId);

            if (transaction == null)
            {
                return null;
            }

            Category? category = null;

            if (dto.Type == TransactionType.Transfer)
            {
                if (dto.CategoryId != null)
                {
                    throw new InvalidOperationException(
                        "Transfer transactions cannot have a category.");
                }
            }
            else
            {
                if (dto.CategoryId == null)
                {
                    throw new InvalidOperationException(
                        "A category is required for income and expenses.");
                }

                category = await _categoryRepository.GetByIdAsync(
                    dto.CategoryId.Value, userId);

                if (category == null)
                {
                    throw new InvalidOperationException(
                        "Category not found.");
                }

                if (dto.Type == TransactionType.Income &&
                    category.Type != CategoryType.Income)
                {
                    throw new InvalidOperationException(
                        "Please select an income category.");
                }

                if (dto.Type == TransactionType.Expense &&
                    category.Type != CategoryType.Expense)
                {
                    throw new InvalidOperationException(
                        "Please select an expense category.");
                }
            }

            transaction.Type = dto.Type;
            transaction.Description = dto.Description.Trim();
            transaction.Amount = dto.Amount;
            transaction.TransactionDate = dto.TransactionDate;
            transaction.CategoryId = dto.CategoryId;
            transaction.Category = category;

            await _transactionRepository.UpdateAsync(transaction);
            await _transactionRepository.SaveChangesAsync();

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
            var transaction =
                await _transactionRepository.GetByIdAsync(id, userId);

            if (transaction == null)
            {
                return false;
            }

            await _transactionRepository.DeleteAsync(transaction);
            await _transactionRepository.SaveChangesAsync();

            return true;
        }
    }
}
