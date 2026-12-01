using NSC.Enums;

namespace NSC.DTOs
{
    public class LimitDTO
    {
        public ExpenseCategory TypeOfLimit { get; set; }
        public decimal MaxAmount { get; set; }
        public decimal RemainingAmount { get; set; }
    }

    public class ListOfLimits
    {
        public List<LimitDTO> Items { get; set; } = new();
    }
}