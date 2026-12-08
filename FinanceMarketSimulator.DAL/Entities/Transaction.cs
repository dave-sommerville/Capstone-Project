
using System.ComponentModel.DataAnnotations;
using FinanceMarketSimulator.DAL.Enums;

namespace FinanceMarketSimulator.DAL.Entities
{
    public class Transaction
    {
        public int Id { get; set; }

        public TransactionType Type { get; set; }

        [Required]
        [MaxLength(200)]
        public string Description { get; set; } = string.Empty;

        public decimal Amount { get; set; }

        public DateTime TransactionDate { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;

        public ApplicationUser? User { get; set; }

        public int? CategoryId { get; set; }

        public Category? Category { get; set; }
    }
}
