namespace OrderProcessorWithStrategy.Services;

using OrderProcessorWithStrategy.Models;

public interface IOrderProcessorService
{
    decimal CalculateShippingCost(Order order, string shippingProvider);
}