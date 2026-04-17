using System;
using BankApp.Models;

namespace BankApp.Services
{
    public class DebtCalculatorService
    {
        public decimal CalculateCurrentDebt(Debt debt)
        {
            decimal interest = 0;

            // Якщо є відсоткова ставка, рахуємо нарахування
            if (debt.InterestRate > 0)
            {
                int daysPassed = (DateTime.Now - debt.StartDate).Days;
                if (daysPassed < 0) daysPassed = 0;

                if (debt.InterestType == "Простий відсоток")
                {
                    // Простий річний відсоток: (Сума * Ставка / 100) / 365 * Кількість днів
                    interest = debt.BaseAmount * (debt.InterestRate / 100m) * (daysPassed / 365m);
                }
                else
                {
                    // Складний відсоток (капіталізація щомісяця) - спрощена формула
                    double monthsPassed = daysPassed / 30.0;
                    double ratePerMonth = (double)(debt.InterestRate / 100m / 12m);
                    double totalWithCompound = (double)debt.BaseAmount * Math.Pow(1 + ratePerMonth, monthsPassed);
                    interest = (decimal)totalWithCompound - debt.BaseAmount;
                }
            }

            decimal totalDebt = debt.BaseAmount + interest;
            decimal remaining = totalDebt - debt.PaidAmount;

            // Борг не може бути меншим за нуль
            return remaining < 0 ? 0 : remaining;
        }
    }
}