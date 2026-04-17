using System;
using System.Linq;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;
using Xunit;
using BankApp.Models;
using BankApp.Services;
using BankApp.Controllers;

namespace BankApp.Tests
{
    public class BankAppTests
    {
        // ==========================================
        // 1. ТЕСТИ ДЛЯ МОДЕЛЕЙ ДАНИХ
        // ==========================================
        [Fact]
        public void МодельБоргу_ПовиннаІніціалізуватися_ЗПорожнімСпискомПлатежів()
        {
            var debt = new Debt();
            Assert.NotNull(debt.Payments);
            Assert.Empty(debt.Payments);
        }

        [Fact]
        public void МодельПлатежу_ПовиннаПравильно_ЗберігатиЗначення()
        {
            var date = DateTime.Now;
            var payment = new Payment { Amount = 500.50m, Date = date };
            
            Assert.Equal(500.50m, payment.Amount);
            Assert.Equal(date, payment.Date);
        }

        // ==========================================
        // 2. ТЕСТИ ФАБРИКИ СТРАТЕГІЙ ВІДСОТКІВ
        // ==========================================
        [Fact]
        public void ФабрикаСтратегій_ПовиннаПовертати_ПравильніСтратегії()
        {
            var factory = new InterestStrategyFactory();
            
            Assert.NotNull(factory.GetStrategy("Простий відсоток"));
            Assert.NotNull(factory.GetStrategy("Складний відсоток"));
            Assert.NotNull(factory.GetStrategy("Без відсотків"));
        }

        // ==========================================
        // 3. ТЕСТИ ДЛЯ КАЛЬКУЛЯТОРА БОРГІВ
        // ==========================================
        [Fact]
        public void Калькулятор_ПовиненПравильно_ВідніматиПлатежі()
        {
            var calculator = new DebtCalculatorService();
            var debt = new Debt { BaseAmount = 1000, InterestRate = 0 };
            debt.Payments.Add(new Payment { Amount = 300 });

            Assert.Equal(700, calculator.CalculateCurrentDebt(debt));
        }

        [Fact]
        public void Калькулятор_ПовиненВраховувати_КількаПлатежів()
        {
            var calculator = new DebtCalculatorService();
            var debt = new Debt { BaseAmount = 1000, InterestRate = 0 };
            debt.Payments.Add(new Payment { Amount = 200 });
            debt.Payments.Add(new Payment { Amount = 300 });

            Assert.Equal(500, calculator.CalculateCurrentDebt(debt));
        }

        [Fact]
        public void Калькулятор_НеПовиненПовертати_ВідємнийБорг()
        {
            var calculator = new DebtCalculatorService();
            var debt = new Debt { BaseAmount = 500, InterestRate = 0 };
            debt.Payments.Add(new Payment { Amount = 600 }); 

            Assert.Equal(0, calculator.CalculateCurrentDebt(debt));
        }

        [Fact]
        public void Калькулятор_ПростийВідсоток_ПовиненРахуватиПравильно()
        {
            var calculator = new DebtCalculatorService();
            var debt = new Debt { BaseAmount = 1000, InterestRate = 10, InterestType = "Простий відсоток", StartDate = DateTime.Now.AddDays(-365) };

            Assert.Equal(1100, calculator.CalculateCurrentDebt(debt));
        }

        [Fact]
        public void Калькулятор_СкладнийВідсоток_ПовиненРахуватиПравильно()
        {
            var calculator = new DebtCalculatorService();
            var debt = new Debt { BaseAmount = 1000, InterestRate = 12, InterestType = "Складний відсоток", StartDate = DateTime.Now.AddDays(-60) };

            var remaining = Math.Round(calculator.CalculateCurrentDebt(debt), 2);
            Assert.True(remaining >= 1020m && remaining <= 1021m); 
        }

        // ==========================================
        // 4. ТЕСТИ ДЛЯ БАЗИ ДАНИХ (РЕПОЗИТОРІЮ)
        // ==========================================
        [Fact]
        public void Репозиторій_ДодаванняБоргу_ПовинноЗбільшуватиКількість()
        {
            var repo = new InMemoryDebtRepository();
            var initialCount = repo.GetAll().Count();
            repo.Add(new Debt { Name = "Тестовий борг" });
            Assert.Equal(initialCount + 1, repo.GetAll().Count());
        }

        [Fact]
        public void Репозиторій_ОтриматиВсі_ПовиненПовертати_ВсіДоданіЕлементи()
        {
            var repo = new InMemoryDebtRepository();
            repo.Add(new Debt { Name = "Борг 1" });
            repo.Add(new Debt { Name = "Борг 2" });
            Assert.True(repo.GetAll().Count() >= 2);
        }

        [Fact]
        public void Репозиторій_ВидаленняБоргу_ПовинноВилучатиЕлемент()
        {
            var repo = new InMemoryDebtRepository();
            var debt = new Debt { Name = "Борг для видалення" };
            repo.Add(debt); 
            repo.Delete(debt.Id); 
            Assert.Null(repo.GetById(debt.Id)); 
        }

        [Fact]
        public void Репозиторій_ОтриматиЗаId_ПовиненПовертати_ПравильнийЕлемент()
        {
            var repo = new InMemoryDebtRepository();
            var debt = new Debt { Name = "Цільовий борг" };
            repo.Add(debt);
            var result = repo.GetById(debt.Id); 
            Assert.NotNull(result);
            Assert.Equal("Цільовий борг", result.Name);
        }

        // ==========================================
        // 5. ТЕСТИ ДЛЯ КОНТРОЛЕРА (HomeController)
        // ==========================================
        [Fact]
        public void Контролер_Index_ПовиненПовертати_ТількиАктивніБорги()
        {
            var repo = new InMemoryDebtRepository();
            var calc = new DebtCalculatorService();
            var controller = new HomeController(repo, calc);

            repo.Add(new Debt { Name = "Активний борг", BaseAmount = 1000, InterestRate = 0 });
            var closedDebt = new Debt { Name = "Закритий борг", BaseAmount = 500, InterestRate = 0 };
            closedDebt.Payments.Add(new Payment { Amount = 500 }); 
            repo.Add(closedDebt);

            var result = controller.Index() as ViewResult;
            var model = result?.Model as IEnumerable<Debt>;

            Assert.NotNull(result);
            Assert.NotNull(model);
            Assert.Single(model!); 
            Assert.Equal("Активний борг", model!.First().Name);
        }

        [Fact]
        public void Контролер_Archive_ПовиненПовертати_ТількиЗакритіБорги()
        {
            var repo = new InMemoryDebtRepository();
            var calc = new DebtCalculatorService();
            var controller = new HomeController(repo, calc);

            repo.Add(new Debt { Name = "Активний борг", BaseAmount = 1000, InterestRate = 0 });
            var closedDebt = new Debt { Name = "Закритий борг", BaseAmount = 500, InterestRate = 0 };
            closedDebt.Payments.Add(new Payment { Amount = 500 });
            repo.Add(closedDebt);

            var result = controller.Archive() as ViewResult;
            var model = result?.Model as IEnumerable<Debt>;

            Assert.NotNull(result);
            Assert.NotNull(model);
            Assert.Single(model!);
            Assert.Equal("Закритий борг", model!.First().Name);
        }

        [Fact]
        public void Контролер_AddDebt_GET_ПовиненПовертати_View()
        {
            var controller = new HomeController(new InMemoryDebtRepository(), new DebtCalculatorService());
            var result = controller.AddDebt() as ViewResult;
            Assert.NotNull(result);
        }

        [Fact]
        public void Контролер_Statistics_GET_ПовиненПовертати_View()
        {
            var controller = new HomeController(new InMemoryDebtRepository(), new DebtCalculatorService());
            var result = controller.Statistics() as ViewResult;
            Assert.NotNull(result);
        }

        [Fact]
        public void Контролер_Details_ПовиненПовертатиViewЗМоделлю_ЯкщоIdПравильний()
        {
            var repo = new InMemoryDebtRepository();
            var calc = new DebtCalculatorService();
            var controller = new HomeController(repo, calc);

            var debt = new Debt { Name = "Деталі тесту" };
            repo.Add(debt);

            var result = controller.Details(debt.Id) as ViewResult;
            var model = result?.Model as Debt;

            Assert.NotNull(result);
            Assert.NotNull(model);
            Assert.Equal("Деталі тесту", model.Name);
        }

        [Fact]
        public void Контролер_PayDebt_ПовиненОброблятиПлатіж()
        {
            var repo = new InMemoryDebtRepository();
            var controller = new HomeController(repo, new DebtCalculatorService());
            
            var debt = new Debt { Name = "Борг для оплати", BaseAmount = 500 };
            repo.Add(debt);

            // Викликаємо метод із двома параметрами (ID та сума платежу)
            var result = controller.PayDebt(debt.Id, 100m);
            
            Assert.NotNull(result);
        }

        [Fact]
        public void Контролер_AddDebt_POST_ПовиненЗберігатиБорг()
        {
            var repo = new InMemoryDebtRepository();
            var controller = new HomeController(repo, new DebtCalculatorService());
            
            var newDebt = new Debt { Name = "Новий ноутбук", BaseAmount = 1500 };

            // Імітуємо відправку форми
            controller.AddDebt(newDebt);

            // Перевіряємо, чи борг є в базі
            var allDebts = repo.GetAll();
            Assert.Contains(allDebts, d => d.Name == "Новий ноутбук");
        }
    }
}