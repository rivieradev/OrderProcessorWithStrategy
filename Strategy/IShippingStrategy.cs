using OrderProcessorWithStrategy.Models;

namespace OrderProcessorWithStrategy.Strategy;

public interface IShippingStrategy
{
    string ProviderName { get; }
    decimal CalculateShippingCost(Order order);
}