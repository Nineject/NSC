using NSC.DTOs;

namespace NSC.Services
{
    public class FinanceState
    {
        private decimal salary;
        private decimal advance;
        public bool HasAdvance { get; set; }
        private int salaryDay;
        private int advanceDay;

        public decimal Salary
        {
            get
            {
                return salary;
            }
            set
            {
                if (value <= 0)
                {
                    throw new ArgumentException("Зарплата не может быть отрицательной или равной нулю");
                }
                salary = value;
            }
        }

        public decimal Advance
        {
            get
            {
                return advance;
            }
            set
            {
                if (value <= 0)
                {
                    throw new ArgumentException("Аванс не может быть отрицательным или равен нулю");
                }
                advance = value;
            }
        }
        public int SalaryDay
        {
            get
            {
                return salaryDay;
            }
            set
            {
                if (value < 1 || value > 31)
                {
                    throw new ArgumentException("День получки зарплаты должен быть в диапазоне от 1 до 31");
                }
                salaryDay = value;
            }
        }
        public int AdvanceDay
        {
            get
            {
                return advanceDay;
            }
            set
            {
                if (value < 1 || value > 31)
                {
                    throw new ArgumentException("День получки аванса должен быть в диапазоне от 1 до 31");
                }
                advanceDay = value;
            }
        }

        public FinanceDTO ToDTO() => new()
        {
            Salary = salary,
            SalaryDay = salaryDay,
            HasAdvance = HasAdvance,
            Advance = HasAdvance ? advance : 0,
            AdvanceDay = HasAdvance ? advanceDay : 0
        };

        public void ApplyFromDTO(FinanceDTO? dto)
        {
            if (dto == null) return;
            Salary = dto.Salary;
            SalaryDay = dto.SalaryDay;
            HasAdvance = dto.HasAdvance;
            if (dto.HasAdvance)
            {
                Advance = dto.Advance;
                AdvanceDay = dto.AdvanceDay;
            }
            else
            {
                HasAdvance = false;
                advance = 0;
                advanceDay = 0;
            }
        }
    }
}
