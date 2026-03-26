using OrderProcessorWithStrategy.Models;

namespace OrderProcessorWithStrategy.Strategy;

public class UPSShippingStrategy : IShippingStrategy
{
    public string ProviderName => "UPS";

    public decimal CalculateShippingCost(Order order)
    {
        return order.TotalWeight * 0.4m;
    }
}