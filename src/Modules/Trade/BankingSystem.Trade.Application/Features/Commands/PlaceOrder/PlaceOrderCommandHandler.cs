using BankingSystem.Shared.IntegrationEvents;
using BankingSystem.Shared.Interfaces;
using BankingSystem.Trade.Application.Repositories;
using BankingSystem.Trade.Domain.Entities;
using Microsoft.Extensions.Logging;
using Wolverine;

namespace BankingSystem.Trade.Application.Features.Commands.PlaceOrder;

public class PlaceOrderCommandHandler(
    IOrderRepository orderRepository,
    IWalletService walletService,
    IMessageBus bus,
    ILogger<PlaceOrderCommandHandler> logger)
{
    public async Task<Guid> Handle(PlaceOrderCommand command, CancellationToken cancellationToken)
    {
        // 1. Determine currency to check (Simple logic: Buy BTC/USDT -> check USDT)
        var currencyToCheck = command.Side == OrderSide.Buy 
            ? command.Pair.Split('/')[1] 
            : command.Pair.Split('/')[0];

        var amountToCheck = command.Side == OrderSide.Buy 
            ? command.Amount * command.Price 
            : command.Amount;

        // 2. Sync validation via Integration Interface
        var hasBalance = await walletService.HasEnoughBalance(command.UserId, currencyToCheck, amountToCheck);
        if (!hasBalance)
        {
            logger.LogWarning("User {UserId} has insufficient balance for {Amount} {Currency}", 
                command.UserId, amountToCheck, currencyToCheck);
            throw new InvalidOperationException("Insufficient balance.");
        }

        // 3. Create Order entity
        var order = new Order(command.UserId, command.Pair, command.Side, command.Price, command.Amount);
        orderRepository.Add(order);

        // 4. Publish async event via Wolverine Outbox
        await bus.PublishAsync(new OrderCreatedIntegrationEvent(
            command.UserId, 
            currencyToCheck, 
            amountToCheck, 
            "Withdrawal", 
            order.Id));

        // 5. Complete transaction
        await orderRepository.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Order {OrderId} placed successfully for user {UserId}", order.Id, command.UserId);

        return order.Id;
    }
}

