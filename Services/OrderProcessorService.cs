using OrderProcessorWithStrategy.Models;

namespace OrderProcessorWithStrategy.Services;

public class OrderProcessorService : IOrderProcessorService
{
    public decimal CalculateShippingCost(Order order, string shippingProvider)
    {
        switch (shippingProvider)
        {
            case "FedEx":
                return CalculateFedExShippingCost(order);
            case "UPS":
                return CalculateUPSShippingCost(order);
            case "DHL":
                return CalculateDHLShippingCost(order);
            default:
                throw new ArgumentException("Invalid shipping provider");
        }
    }

    private decimal CalculateFedExShippingCost(Order order)
    {
        return order.TotalWeight * 0.5m;
    }

    private decimal CalculateUPSShippingCost(Order order)
    {
        return order.TotalWeight * 0.4m;
    }

    private decimal CalculateDHLShippingCost(Order order)
    {
        return order.TotalWeight * 0.6m;
    }
}
