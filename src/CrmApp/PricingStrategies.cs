namespace CrmApp;

public interface IPricingStrategy
{
    string CustomerType { get; }
    double Calculate(double price);
}

public class StandardPricingStrategy : IPricingStrategy
{
    public string CustomerType => "Standard";
    public double Calculate(double price) => price * 1.25;
}

public class PremiumPricingStrategy : IPricingStrategy
{
    public string CustomerType => "Premium";
    public double Calculate(double price) => (price - price * 0.1) * 1.25;
}

public class VipPricingStrategy : IPricingStrategy
{
    public string CustomerType => "VIP";
    public double Calculate(double price) => price * 1.25 - price * 0.2;
}

public class PricingCalculator
{
    private readonly IEnumerable<IPricingStrategy> _strategies;
    private readonly IPricingStrategy _fallback = new StandardPricingStrategy();

    public PricingCalculator() : this(new IPricingStrategy[]
    {
        new StandardPricingStrategy(),
        new PremiumPricingStrategy(),
        new VipPricingStrategy()
    })
    {
    }

    public PricingCalculator(IEnumerable<IPricingStrategy> strategies)
    {
        _strategies = strategies;
    }

    public double Calculate(Customer customer, double price)
    {
        var strategy = _strategies.FirstOrDefault(s => s.CustomerType == customer.Type) ?? _fallback;
        return strategy.Calculate(price);
    }
}
