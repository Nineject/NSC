using NSC.Enums;

namespace NSC.DTOs
{
    public class FixedExpenseDTO
    {
        public ExpenseCategory NameOfFE {  get; set; }

        public decimal Cost { get; set; }
        public int DayOfPayment { get; set; }
        public bool IsPaid { get; set; } = false;
    }

    public class ListOfFE
    {
        public List<FixedExpenseDTO> Items { get; set; } = new();
    }

}
