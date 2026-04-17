namespace BankApp.Services;

public class InterestStrategyFactory
{
    public virtual IInterestStrategy GetStrategy(string type) => type?.ToLower() switch
    {
        "simple" => new SimpleInterestStrategy(),
        "compound" => new CompoundInterestStrategy(),
        _ => new NoInterestStrategy()
    };
}