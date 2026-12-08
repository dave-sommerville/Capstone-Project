
using System.ComponentModel.DataAnnotations;
using FinanceMarketSimulator.DAL.Enums;

namespace FinanceMarketSimulator.DAL.Entities
{
    public class Category
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        public CategoryType Type { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;

        public ApplicationUser? User { get; set; }

        public ICollection<Transaction> Transactions { get; set; }
            = new List<Transaction>();

        public ICollection<Budget> Budgets { get; set; }
            = new List<Budget>();
    }
}
