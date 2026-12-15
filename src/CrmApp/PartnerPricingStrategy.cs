namespace CrmApp;

public class PartnerPricingStrategy : IPricingStrategy
{
    public string CustomerType => "Partner";
    public double Calculate(double price) => (price - price * 0.15) * 1.25;
}
