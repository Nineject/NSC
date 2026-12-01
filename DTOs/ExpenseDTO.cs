using NSC.Enums;

namespace NSC.DTOs
{
    public class ExpenseDTO
    {
        public string NameOfExpense { get; set; }
        public ExpenseCategory TypeOfExpense { get; set; }
        public decimal Value { get; set; }
        public DateOnly Date { get; set; }
    }
}
