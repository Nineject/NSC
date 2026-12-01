using NSC.DTOs;

namespace NSC.Services
{
    public class SavingState
    {
        private decimal freeBudget;
        private decimal savings;
        private decimal totalMonthlyIncome;
        private decimal currentBalance;
        public int LastSalaryMonth { get; set; } //КОСТЫЛЬ
        public int LastAdvanceMonth { get; set; } //КОСТЫЛЬ

        public decimal FreeBudget
        {
            get
            {
                return freeBudget;
            }
            set
            {
                if (value < 0)
                {
                    throw new ArgumentException("Свободный бюджет не может быть отрицательным");
                }
                freeBudget = value;
            }
        }
        public decimal Savings
        {
            get
            {
                return savings;
            }
            set
            {
                if (value < 0)
                {
                    throw new ArgumentException("Сбережения не могут быть отрицательными");
                }
                savings = value;
            }
        }
        public decimal TotalMonthlyIncome
        {
            get
            {
                return totalMonthlyIncome;
            }
            set
            {
                if (value < 0)
                {
                    throw new ArgumentException("Общий доход за месяц не может быть равен нулю");
                }
                totalMonthlyIncome = value;
            }
        }

        public decimal CurrentBalance
        {
            get
            {
                return currentBalance;
            }
            set
            {
                if (value < 0)
                {
                    throw new ArgumentException("Баланс не может быть отрицательным");
                }
                currentBalance = value;
            }
        }

        public SavingDTO ToDTO() => new()
        {
            FreeBudget = freeBudget,
            Savings = savings,
            TotalMonthlyIncome = totalMonthlyIncome,
            CurrentBalance = currentBalance,
            LastSalaryMonth = LastSalaryMonth, //КОСТЫЛЬ
            LastAdvanceMonth = LastAdvanceMonth //КОСТЫЛЬ
        };
        public void ApplyFromDTO(SavingDTO? dto)
        {
            if (dto == null) return;
            FreeBudget = dto.FreeBudget;
            Savings = dto.Savings;
            TotalMonthlyIncome = dto.TotalMonthlyIncome;
            CurrentBalance = dto.CurrentBalance;
            LastSalaryMonth = dto.LastSalaryMonth; //КОСТЫЛЬ
            LastAdvanceMonth = dto.LastAdvanceMonth; //КОСТЫЛЬ
        }
    }
}
