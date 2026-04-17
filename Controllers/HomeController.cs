using Microsoft.AspNetCore.Mvc;
using BankApp.Models;
using BankApp.Services;
using System;
using System.Linq;

namespace BankApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly InMemoryDebtRepository _repository;
        private readonly DebtCalculatorService _calculator;

        public HomeController(InMemoryDebtRepository repository, DebtCalculatorService calculator)
        {
            _repository = repository;
            _calculator = calculator;
        }

        // ГОЛОВНА (Тільки активні борги)
        public IActionResult Index()
        {
            var activeDebts = _repository.GetAll()
                .Where(d => _calculator.CalculateCurrentDebt(d) > 0)
                .OrderBy(d => d.DueDate ?? DateTime.MaxValue)
                .ToList();
            return View(activeDebts);
        }

        // АРХІВ (Тільки погашені борги)
        public IActionResult Archive()
        {
            var closedDebts = _repository.GetAll()
                .Where(d => _calculator.CalculateCurrentDebt(d) <= 0)
                .OrderByDescending(d => d.StartDate)
                .ToList();
            return View(closedDebts);
        }

        // ДЕТАЛІ
        public IActionResult Details(int id)
        {
            var debt = _repository.GetById(id);
            if (debt == null) return NotFound();
            ViewBag.CurrentDebtAmount = _calculator.CalculateCurrentDebt(debt);
            return View(debt);
        }

        // ОПЛАТА
        [HttpPost]
        public IActionResult PayDebt(int id, decimal amount)
        {
            var debt = _repository.GetById(id);
            if (debt != null && amount > 0)
            {
                decimal currentRemaining = _calculator.CalculateCurrentDebt(debt);
                decimal actualPayment = amount > currentRemaining ? currentRemaining : amount;
                if (actualPayment > 0) debt.Payments.Add(new Payment { Amount = actualPayment, Date = DateTime.Now });
            }
            return RedirectToAction("Details", new { id = id });
        }

        // СТАТИСТИКА
        public IActionResult Statistics()
        {
            var debts = _repository.GetAll().ToList();
            ViewBag.TotalRemaining = debts.Sum(d => _calculator.CalculateCurrentDebt(d));
            return View(debts);
        }

        // ДОДАВАННЯ
        public IActionResult AddDebt() => View();

        [HttpPost]
        public IActionResult AddDebt(Debt debt)
        {
            if (ModelState.IsValid) 
            { 
                _repository.Add(debt); 
                return RedirectToAction("Index"); 
            }
            return View(debt);
        }

        // ВИДАЛЕННЯ БОРГУ (Тепер працює ідеально!)
        [HttpGet]
        public IActionResult Delete(int id) 
        { 
            _repository.Delete(id); 
            // Після видалення повертаємо користувача в Архів
            return RedirectToAction("Archive"); 
        }
        
        // ВИДАЛЕННЯ ОПЛАТИ
        [HttpPost]
        public IActionResult DeletePayment(int debtId, Guid paymentId)
        {
            var debt = _repository.GetById(debtId);
            if (debt != null)
            {
                var payment = debt.Payments.FirstOrDefault(p => p.Id == paymentId);
                if (payment != null) debt.Payments.Remove(payment);
            }
            return RedirectToAction("Details", new { id = debtId });
        }
    }
}