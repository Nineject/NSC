using NSC.DTOs;
using NSC.Enums;

namespace NSC.Services
{
    public class ExpenseState
    {
        public List<ExpenseDTO> Expenses { get; private set; } = new();
        public List<FixedExpenseDTO> FixedExpenses { get; private set;} = new();
        public List<LimitDTO> Limits { get; private set; } = new();

        public void AddExpense(string title, ExpenseCategory category, decimal value, DateOnly date)
        {
            if (String.IsNullOrWhiteSpace(title)) throw new ArgumentException("Укажите название платежа");
            if (value <= 0) throw new ArgumentException("Сумма платежа должна быть больше 0");
            Expenses.Add(new ExpenseDTO
            {
                NameOfExpense = title,
                TypeOfExpense = category,
                Value = value,
                Date = date
            });
            var limit = Limits.FirstOrDefault(x => x.TypeOfLimit == category);
            if(limit != null)
            {
                limit.RemainingAmount -= value;
            }
        }
        public void AddOrUpdateFixedExpense(ExpenseCategory category, decimal value, int day, decimal rem)
        {
            if (value <= 0) throw new ArgumentException("Сумма платежа должна быть больше 0");
            if (day < 1 || day > 31) throw new ArgumentException("День платежа должен быть в диапазоне от 1 до 31");
            var fe = FixedExpenses.FirstOrDefault(x => x.NameOfFE == category);
            var oldCost = fe?.Cost ?? 0;
            var availableToAllocate = rem + oldCost;
            if (value > availableToAllocate) throw new ArgumentException("Недостаточно свободных средств");
            if (fe != null)
            {
                fe.Cost = value;
                fe.DayOfPayment = day;
            }
            else
            {
                FixedExpenses.Add(new FixedExpenseDTO
                {
                    NameOfFE = category,
                    Cost = value,
                    DayOfPayment = day
                });
            }
        }

        public void DeleteFixedExpense(ExpenseCategory category)
        {
            var item = FixedExpenses.FirstOrDefault(x => x.NameOfFE == category);
            if(item != null)
            {
                FixedExpenses.Remove(item);
            }
        }

        public void AddOrUpdateLimit(ExpenseCategory category, decimal max, decimal rem)
        {
            if (max <= 0) throw new ArgumentException("Сумма лимита должна быть больше 0");

            var existing = Limits.FirstOrDefault(x => x.TypeOfLimit == category);
            var oldMax = existing?.MaxAmount ?? 0;
            var availableToAllocate = rem + oldMax;

            if (max > availableToAllocate)
                throw new ArgumentException($"Недостаточно свободных средств. Доступно: {availableToAllocate} BYN");

            if (existing != null)
            {
                var netDelta = existing.RemainingAmount - existing.MaxAmount;
                var newRemaining = max + netDelta;

                if (newRemaining < 0)
                    throw new ArgumentException($"Нельзя установить лимит {max} BYN: по категории уже израсходовано {-netDelta} BYN");

                existing.MaxAmount = max;
                existing.RemainingAmount = newRemaining;
            }
            else
            {
                Limits.Add(new LimitDTO
                {
                    TypeOfLimit = category,
                    MaxAmount = max,
                    RemainingAmount = max
                });
            }
        }


        public void DeleteLimit(ExpenseCategory category)
        {
            var item = Limits.FirstOrDefault(x => x.TypeOfLimit == category);
            if(item != null)
            {
                Limits.Remove(item);
            }
        }

        public void TransferBetweenLimits(ExpenseCategory category1, ExpenseCategory category2, decimal amount)
        {
            if (category1 == category2) throw new ArgumentException("Выберите разные категории");
            if (amount <= 0) throw new ArgumentException("Сумма перевода должна быть больше 0");
            var c1 = Limits.FirstOrDefault(x => x.TypeOfLimit == category1) ?? throw new InvalidOperationException("Категория списания не найдена");
            var c2 = Limits.FirstOrDefault(x => x.TypeOfLimit == category2) ?? throw new InvalidOperationException("Категория пополнения не найдена");
            if (c1.RemainingAmount < amount) throw new InvalidOperationException("Недостаточно средств для передачи");
            c1.RemainingAmount -= amount;
            c2.RemainingAmount += amount;
        }

        public ListOfFE ToFixedExpensesDTO() => new() { Items = FixedExpenses };
        public ListOfLimits ToLimitsDTO() => new() { Items = Limits };

        public void ApplyFixedExpenses(ListOfFE? dto) => FixedExpenses = dto?.Items ?? new();
        public void ApplyLimits(ListOfLimits? dto) => Limits = dto?.Items ?? new();
        public void ApplyExpenses(List<ExpenseDTO> list) => Expenses = list ?? new();
    }
}
