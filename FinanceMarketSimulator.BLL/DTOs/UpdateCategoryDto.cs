
using FinanceMarketSimulator.DAL.Enums;

namespace FinanceMarketSimulator.BLL.DTOs
{
    public class UpdateCategoryDto
    {
        public string Name { get; set; } = string.Empty;

        public CategoryType Type { get; set; }
    }
}
