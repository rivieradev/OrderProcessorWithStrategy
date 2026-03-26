using Microsoft.AspNetCore.Mvc;
using OrderProcessorWithStrategy.Services;
using OrderProcessorWithStrategy.Models;

namespace OrderProcessorWithStrategy.Controllers;

[ApiController]
[Route("[controller]")]
public class OrderProcessorController : ControllerBase
{
    private readonly IOrderProcessorService _orderProcessorService;

    public OrderProcessorController(IOrderProcessorService orderProcessorService)
    {
        _orderProcessorService = orderProcessorService;
    }

    [HttpGet("CalculateShippingCostFedEx")]
    public IActionResult CalculateShippingCostFedEx()
    {
        var order = new Order
        {
            TotalWeight = 10.0m
        };
        var cost = _orderProcessorService.CalculateShippingCost(order, "FedEx");
        return Ok(cost);
    }

    [HttpGet("CalculateShippingCostUPS")]
    public IActionResult CalculateShippingCostUPS()
    {
        var order = new Order
        {
            TotalWeight = 10.0m
        };
        var cost = _orderProcessorService.CalculateShippingCost(order, "UPS");
        return Ok(cost);
    }
    
    [HttpGet("CalculateShippingCostDHL")]
    public IActionResult CalculateShippingCostDHL()
    {
        var order = new Order
        {
            TotalWeight = 10.0m
        };
        var cost = _orderProcessorService.CalculateShippingCost(order, "DHL");
        return Ok(cost);
    }

}
