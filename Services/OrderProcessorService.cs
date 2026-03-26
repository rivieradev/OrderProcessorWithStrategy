using OrderProcessorWithStrategy.Models;
using OrderProcessorWithStrategy.Strategy;

namespace OrderProcessorWithStrategy.Services;

public class OrderProcessorService : IOrderProcessorService
{

    private readonly Dictionary<string, IShippingStrategy> _shippingStrategies;

    public OrderProcessorService(IEnumerable<IShippingStrategy> shippingStrategies)
    {
        _shippingStrategies = shippingStrategies.ToDictionary(s => s.ProviderName, s => s);
    }
    public decimal CalculateShippingCost(Order order, string shippingProvider)
    {
        if (!_shippingStrategies.TryGetValue(shippingProvider, out var strategy))
        {
                    throw new ArgumentException($"Shipping provider '{shippingProvider}' not found.");
        }
        return strategy.CalculateShippingCost(order);
    }
}
