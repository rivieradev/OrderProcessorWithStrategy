using OrderProcessorWithStrategy.Models;

namespace OrderProcessorWithStrategy.Strategy;

public class DHLShippingStrategy : IShippingStrategy
{
    public string ProviderName => "DHL";

    public decimal CalculateShippingCost(Order order)
    {
        return order.TotalWeight * 0.4m;
    }
}