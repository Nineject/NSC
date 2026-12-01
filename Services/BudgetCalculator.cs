using NSC.DTOs;
using NSC.Enums;

namespace NSC.Services
{
    public class BudgetCalculator
    {
        private readonly FinanceState finance;
        private readonly ExpenseState expense;
        private readonly SavingState saving;

        public BudgetCalculator(FinanceState finance, ExpenseState expense, SavingState saving)
        {
            this.finance = finance;
            this.expense = expense;
            this.saving = saving;
        }

        public decimal TotalMonthlyIncome => finance.HasAdvance ? (finance.Salary + finance.Advance) : finance.Salary;
        public decimal TotalFixedExpenses => expense.FixedExpenses.Sum(x => x.Cost);
        public decimal UnpaidFixedExpenses => expense.FixedExpenses.Where(x => !x.IsPaid).Sum(x => x.Cost);
        public decimal TotalLimits => expense.Limits.Sum(x => x.MaxAmount);
        public decimal RemainingInLimits => expense.Limits.Sum(x => x.RemainingAmount);

        public decimal RemainingMonthlyIncome
        {
            get
            {
                int currentMonth = DateTime.Today.Month;
                decimal pending = 0;

                if (finance.Salary > 0 && saving.LastSalaryMonth != currentMonth)
                    pending += finance.Salary;

                if (finance.HasAdvance && finance.Advance > 0 && saving.LastAdvanceMonth != currentMonth)
                    pending += finance.Advance;

                return pending;
            }
        }

        public decimal FreeBudget => (saving.CurrentBalance + RemainingMonthlyIncome) - UnpaidFixedExpenses - RemainingInLimits;

        public void ToggleFixedExpensePaid(ExpenseCategory category)
        {
            var fe = expense.FixedExpenses.FirstOrDefault(x => x.NameOfFE == category)
                ?? throw new InvalidOperationException("Платеж не найден");

            if (!fe.IsPaid)
            {
                if (fe.Cost > saving.CurrentBalance)
                    throw new InvalidOperationException($"Недостаточно средств на балансе ({saving.CurrentBalance} BYN)");

                saving.CurrentBalance -= fe.Cost;
                if (fe.NameOfFE == ExpenseCategory.Сбережения)
                {
                    saving.Savings += fe.Cost;
                }
                fe.IsPaid = true;
            }
            else
            {
                saving.CurrentBalance += fe.Cost;
                if (fe.NameOfFE == ExpenseCategory.Сбережения)
                {
                    saving.Savings = Math.Max(0, saving.Savings - fe.Cost);
                }
                fe.IsPaid = false;
            }
        }

        public ExpenseDTO ProcessDailyExpense(string name, ExpenseCategory category, decimal value, DateOnly date)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Укажите название траты");
            if (value <= 0)
                throw new ArgumentException("Сумма должна быть больше 0");
            if (value > saving.CurrentBalance)
                throw new InvalidOperationException($"Недостаточно средств на балансе ({saving.CurrentBalance} BYN)");

            if (category == ExpenseCategory.Прочее)
            {
                if (value > FreeBudget)
                    throw new InvalidOperationException($"Недостаточно свободного резерва на Прочее ({FreeBudget} BYN)");

                saving.CurrentBalance -= value;
            }
            else
            {
                var limit = expense.Limits.FirstOrDefault(x => x.TypeOfLimit == category)
                    ?? throw new InvalidOperationException($"Для категории «{category}» сначала создайте лимит");

                if (value > limit.RemainingAmount)
                    throw new InvalidOperationException($"Недостаточно средств в лимите «{category}» (осталось {limit.RemainingAmount} BYN)");

                limit.RemainingAmount -= value;
                saving.CurrentBalance -= value;
            }

            var newExpense = new ExpenseDTO
            {
                NameOfExpense = name,
                TypeOfExpense = category,
                Value = value,
                Date = date
            };

            expense.Expenses.Add(newExpense);
            return newExpense;
        }

        public void MoveFreeBudgetToSavings(decimal amount)
        {
            if (amount <= 0)
                throw new ArgumentException("Сумма перевода должна быть больше 0");
            if (amount > FreeBudget)
                throw new ArgumentException($"Сумма превышает свободный бюджет ({FreeBudget} BYN)");
            if (amount > saving.CurrentBalance)
                throw new InvalidOperationException($"На карте сейчас доступно только {saving.CurrentBalance} BYN");

            saving.CurrentBalance -= amount;
            saving.Savings += amount;
        }

        public decimal GetDailyAllowance(DateOnly today)
        {
            int daysInMonth = DateTime.DaysInMonth(today.Year, today.Month);
            int remainingDays = daysInMonth - today.Day + 1;

            if (remainingDays <= 0 || RemainingInLimits <= 0) return 0;

            return Math.Round(RemainingInLimits / remainingDays, 2);
        }

        public bool TryAutoCreditIncome(DateTime today) // КОСТЫЛЬ
        {
            bool credited = false;

            if (finance.Salary > 0 && today.Day >= finance.SalaryDay && saving.LastSalaryMonth != today.Month)
            {
                saving.CurrentBalance += finance.Salary;
                saving.LastSalaryMonth = today.Month;
                credited = true;
            }

            if (finance.HasAdvance && finance.Advance > 0 && today.Day >= finance.AdvanceDay && saving.LastAdvanceMonth != today.Month)
            {
                saving.CurrentBalance += finance.Advance;
                saving.LastAdvanceMonth = today.Month;
                credited = true;
            }

            return credited;
        }

        public (decimal DailyNorm, decimal DailyRemaining) GetCategoryDailyProgress(ExpenseCategory category, DateOnly selectedDay)
        {
            var limit = expense.Limits.FirstOrDefault(x => x.TypeOfLimit == category);
            if (limit == null) return (0, 0);

            int daysInMonth = DateTime.DaysInMonth(selectedDay.Year, selectedDay.Month);
            int baseDay = selectedDay < DateOnly.FromDateTime(DateTime.Today) ? DateTime.Today.Day : selectedDay.Day;
            int remainingDays = Math.Max(1, daysInMonth - baseDay + 1);

            decimal spentOnSelectedDay = expense.Expenses
                .Where(x => x.TypeOfExpense == category && x.Date == selectedDay)
                .Sum(x => x.Value);

            decimal availableAtStartOfDay = limit.RemainingAmount + (selectedDay == DateOnly.FromDateTime(DateTime.Today) ? spentOnSelectedDay : 0);
            decimal dailyNorm = Math.Round(availableAtStartOfDay / remainingDays, 2);
            decimal dailyRemaining = Math.Max(0, dailyNorm - spentOnSelectedDay);

            return (dailyNorm, dailyRemaining);
        }

    }
}
