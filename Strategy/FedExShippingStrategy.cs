using OrderProcessorWithStrategy.Models;

namespace OrderProcessorWithStrategy.Strategy;

public class FedExShippingStrategy : IShippingStrategy
{
    public string ProviderName => "FedEx";

    public decimal CalculateShippingCost(Order order)
    {
        return order.TotalWeight * 0.5m;
    }
}