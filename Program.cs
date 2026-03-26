using OrderProcessorWithStrategy.Services;
using OrderProcessorWithStrategy.Strategy;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddTransient<IOrderProcessorService, OrderProcessorService>();
builder.Services.AddTransient<IShippingStrategy, FedExShippingStrategy>();
builder.Services.AddTransient<IShippingStrategy, UPSShippingStrategy>();
builder.Services.AddTransient<IShippingStrategy, DHLShippingStrategy>();

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
