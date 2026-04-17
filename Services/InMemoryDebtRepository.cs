using BankApp.Models;

namespace BankApp.Services
{
    public class InMemoryDebtRepository
    {
        private readonly List<Debt> _debts = new List<Debt>();
        private int _nextId = 1;

        public IEnumerable<Debt> GetAll() => _debts;
        public Debt? GetById(int id) => _debts.FirstOrDefault(d => d.Id == id);

        public void Add(Debt debt)
        {
            debt.Id = _nextId++;
            _debts.Add(debt);
        }

        public void Delete(int id)
        {
            var debt = GetById(id);
            if (debt != null) _debts.Remove(debt);
        }
    }
}