
using FinanceMarketSimulator.DAL.Enums;

namespace FinanceMarketSimulator.BLL.DTOs
{
    public class TransactionDto
    {
        public int Id { get; set; }

        public TransactionType Type { get; set; }

        public string Description { get; set; } = string.Empty;

        public decimal Amount { get; set; }

        public DateTime TransactionDate { get; set; }

        public int? CategoryId { get; set; }

        public string? CategoryName { get; set; }
    }
}
