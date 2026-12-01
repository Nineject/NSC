namespace NSC.DTOs
{
    public class SavingDTO
    {
        public decimal FreeBudget { get; set; }
        public decimal Savings { get; set; }
        public decimal TotalMonthlyIncome { get; set; }
        public decimal CurrentBalance { get; set; }
        public int LastSalaryMonth { get; set; }
        public int LastAdvanceMonth { get; set; }

    }
}
