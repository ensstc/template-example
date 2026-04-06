using BankingSystem.Api.Endpoints;
using BankingSystem.Trade.Infrastructure.Data;
using BankingSystem.Wallet.Infrastructure.Data;
using BankingSystem.Wallet.Infrastructure.Services;
using BankingSystem.Shared.Interfaces;
using BankingSystem.Shared.IntegrationEvents;
using BankingSystem.Wallet.Application.Repositories;
using BankingSystem.Wallet.Infrastructure.Repositories;
using BankingSystem.Trade.Application.Repositories;
using BankingSystem.Trade.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using Wolverine;
using Wolverine.Kafka;

var builder = WebApplication.CreateBuilder(args);

// Database
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<WalletDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddDbContext<TradeDbContext>(options =>
    options.UseSqlServer(connectionString));

// Integration Services
builder.Services.AddScoped<IWalletService, WalletService>();
builder.Services.AddScoped<IWalletRepository, WalletRepository>();
builder.Services.AddScoped<IOrderRepository, OrderRepository>();

// Wolverine
builder.Host.UseWolverine(opts =>
{
    // Outbox configuration for both contexts
    // opts.PersistMessagesWithEntityFrameworkCore<WalletDbContext>();
    // opts.PersistMessagesWithEntityFrameworkCore<TradeDbContext>();

    // Kafka transport
    opts.UseKafka("localhost:9092");

    // Publish UpdateBalanceCommand to Kafka
    opts.PublishMessage<OrderCreatedIntegrationEvent>()
        .ToKafkaTopic("wallet-balance-updates");
});

// OpenAPI/Scalar
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference(options =>
    {
        options.WithTitle("CryptoExchange API")
               .WithTheme(ScalarTheme.Moon);
    });
}

// Minimal API Endpoints
app.MapGet("/", () => "CryptoExchange Modular Monolith API is running.");

// Module Endpoints
app.MapWalletEndpoints();
app.MapTradeEndpoints();

app.Run();
