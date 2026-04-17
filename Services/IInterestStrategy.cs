namespace BankApp.Services;

public interface IInterestStrategy
{
    decimal Calculate(decimal amount, decimal rate, int days);
}

public class NoInterestStrategy : IInterestStrategy
{
    public decimal Calculate(decimal amount, decimal rate, int days) => amount;
}

public class SimpleInterestStrategy : IInterestStrategy
{
    public decimal Calculate(decimal amount, decimal rate, int days) =>
        amount + (amount * (rate / 100m) * (days / 365m));
}

public class CompoundInterestStrategy : IInterestStrategy
{
    public decimal Calculate(decimal amount, decimal rate, int days) =>
        amount * (decimal)Math.Pow((double)(1 + (rate / 100m) / 365m), days);
}