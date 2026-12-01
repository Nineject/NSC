using NSC.Enums;
using NSC.Services;
using Xunit;

namespace NSC.Tests
{
    public class BudgetCalculatorTests
    {
        private static (FinanceState finance, ExpenseState expense, SavingState saving, BudgetCalculator calc) CreateContext(
            decimal salary = 1000, decimal currentBalance = 500, int salaryDay = 10)
        {
            var finance = new FinanceState { Salary = salary, SalaryDay = salaryDay };
            var expense = new ExpenseState();
            var saving = new SavingState { CurrentBalance = currentBalance };
            var calc = new BudgetCalculator(finance, expense, saving);
            return (finance, expense, saving, calc);
        }

        [Fact]
        public void ProcessDailyExpense_CategoryWithLimit_DecreasesLimitAndBalance_KeepsFreeBudget()
        {
            // Arrange
            var (_, expense, saving, calc) = CreateContext(salary: 1000, currentBalance: 500);
            expense.AddOrUpdateLimit(ExpenseCategory.Питание, 300, calc.FreeBudget);
            decimal freeBudgetBeforeSpend = calc.FreeBudget; // 1200

            // Act
            calc.ProcessDailyExpense("Продукты", ExpenseCategory.Питание, 45, DateOnly.FromDateTime(DateTime.Today));

            // Assert
            Assert.Equal(455, saving.CurrentBalance);
            Assert.Equal(255, expense.Limits.First(x => x.TypeOfLimit == ExpenseCategory.Питание).RemainingAmount);
            Assert.Equal(freeBudgetBeforeSpend, calc.FreeBudget);
        }

        [Fact]
        public void ProcessDailyExpense_OtherCategory_SpendsFromFreeBudgetWithoutLimit()
        {
            // Arrange
            var (_, _, saving, calc) = CreateContext(salary: 1000, currentBalance: 500);

            // Act
            calc.ProcessDailyExpense("Аптека", ExpenseCategory.Прочее, 100, DateOnly.FromDateTime(DateTime.Today));

            // Assert
            Assert.Equal(400, saving.CurrentBalance);
            Assert.Equal(1400, calc.FreeBudget);
        }

        [Fact]
        public void ProcessDailyExpense_ExceedsLimit_ThrowsInvalidOperationException()
        {
            // Arrange
            var (_, expense, _, calc) = CreateContext(salary: 1000, currentBalance: 500);
            expense.AddOrUpdateLimit(ExpenseCategory.Досуг, 50, calc.FreeBudget);

            // Act & Assert
            Assert.Throws<InvalidOperationException>(() =>
                calc.ProcessDailyExpense("Кино", ExpenseCategory.Досуг, 60, DateOnly.FromDateTime(DateTime.Today)));
        }

        [Fact]
        public void AddOrUpdateLimit_WhenDecreasedBelowSpentAmount_ThrowsArgumentException()
        {
            // Arrange
            var (_, expense, _, calc) = CreateContext(salary: 1000, currentBalance: 500);
            expense.AddOrUpdateLimit(ExpenseCategory.Питание, 200, calc.FreeBudget);
            calc.ProcessDailyExpense("Ужин", ExpenseCategory.Питание, 50, DateOnly.FromDateTime(DateTime.Today));

            // Act & Assert
            Assert.Throws<ArgumentException>(() =>
                expense.AddOrUpdateLimit(ExpenseCategory.Питание, 40, calc.FreeBudget));
        }

        [Fact]
        public void TryAutoCreditIncome_OnSalaryDay_CreditsOnceAndPreventsDoubleCountingInFreeBudget()
        {
            // Arrange
            var (_, _, saving, calc) = CreateContext(salary: 750, currentBalance: 100, salaryDay: 10);
            var salaryDate = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 10);

            // Act
            bool firstRun = calc.TryAutoCreditIncome(salaryDate);
            bool secondRun = calc.TryAutoCreditIncome(salaryDate);

            // Assert
            Assert.True(firstRun);
            Assert.False(secondRun);
            Assert.Equal(850, saving.CurrentBalance);
            Assert.Equal(850, calc.FreeBudget);
        }

        [Fact]
        public void MoveFreeBudgetToSavings_ValidAmount_TransfersFromBalanceToSavings()
        {
            // Arrange
            var (_, _, saving, calc) = CreateContext(salary: 1000, currentBalance: 400);

            // Act
            calc.MoveFreeBudgetToSavings(250);

            // Assert
            Assert.Equal(150, saving.CurrentBalance);
            Assert.Equal(250, saving.Savings);
        }

        [Fact]
        public void FullMonthlyScenario_PlanPaySpendAndShrinkLimit_ReturnsUnusedLimitToFreeBudget()
        {
            // 1. Arrange: старт с 1000 на балансе и зарплатой 750 (1-го числа)
            var today = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            var dateOnlyToday = DateOnly.FromDateTime(today);
            var (finance, expense, saving, calc) = CreateContext(salary: 750, currentBalance: 1000, salaryDay: 1);

            // Зачисляем зарплату -> итоговый баланс и свободный бюджет = 1750
            calc.TryAutoCreditIncome(today);
            Assert.Equal(1750, saving.CurrentBalance);
            Assert.Equal(1750, calc.FreeBudget);

            // 2. Act (Планирование): 1000 в сбережения, 100 на Досуг, 250 на Еду -> остаётся 400
            expense.AddOrUpdateFixedExpense(ExpenseCategory.Сбережения, 1000, 1, calc.FreeBudget);
            expense.AddOrUpdateLimit(ExpenseCategory.Досуг, 100, calc.FreeBudget);
            expense.AddOrUpdateLimit(ExpenseCategory.Питание, 250, calc.FreeBudget);
            Assert.Equal(400, calc.FreeBudget);

            // 3. Act (Оплата сбережений и реальные траты: 50 на Досуг, 105 на Еду)
            calc.ToggleFixedExpensePaid(ExpenseCategory.Сбережения);
            Assert.Equal(750, saving.CurrentBalance);
            Assert.Equal(1000, saving.Savings);
            Assert.Equal(400, calc.FreeBudget);

            calc.ProcessDailyExpense("Кино", ExpenseCategory.Досуг, 50, dateOnlyToday);
            calc.ProcessDailyExpense("Продукты", ExpenseCategory.Питание, 105, dateOnlyToday);

            // Баланс стал 750 - 50 - 105 = 595; в Досуге осталось 50, в Питании 145; свободный бюджет всё ещё 400
            Assert.Equal(595, saving.CurrentBalance);
            Assert.Equal(400, calc.FreeBudget);

            // 4. Act (Уменьшаем максимум Досуга со 100 до 50 — ровно под уже потраченную сумму)
            expense.AddOrUpdateLimit(ExpenseCategory.Досуг, 50, calc.FreeBudget);

            // 5. Assert: в Досуге остаток 0 из 50, а сэкономленные 50 вернулись в свободный бюджет (400 + 50 = 450)
            var leisureLimit = expense.Limits.First(x => x.TypeOfLimit == ExpenseCategory.Досуг);
            Assert.Equal(50, leisureLimit.MaxAmount);
            Assert.Equal(0, leisureLimit.RemainingAmount);
            Assert.Equal(450, calc.FreeBudget);
        }

    }
}
