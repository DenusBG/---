using System;
using System.Collections.Generic;
using System.Linq;

namespace BankApp.Models
{
    public class Payment
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public decimal Amount { get; set; }
        public DateTime Date { get; set; } = DateTime.Now;
    }

    public class Debt
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal BaseAmount { get; set; }
        
        // Нові поля для фінансового трекера
        public string Direction { get; set; } = "OwesMe"; // "OwesMe" (Мені винні) або "IOwe" (Я винен)
        public string Currency { get; set; } = "₴"; // ₴, $, €
        public DateTime? DueDate { get; set; } // Очікувана дата повернення
        public string Category { get; set; } = "Інше"; 
        public string Notes { get; set; } = string.Empty;

        // Поля для відсотків
        public decimal InterestRate { get; set; }
        public DateTime StartDate { get; set; } = DateTime.Now;
        public string InterestType { get; set; } = "Простий відсоток";

        public List<Payment> Payments { get; set; } = new List<Payment>();
        public decimal PaidAmount => Payments.Sum(p => p.Amount);
    }
}