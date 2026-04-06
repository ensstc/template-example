using BankingSystem.Trade.Domain.Entities;

namespace BankingSystem.Trade.Application.Features.Commands.PlaceOrder;

public sealed record PlaceOrderCommand(
    Guid UserId, 
    string Pair, 
    OrderSide Side, 
    decimal Price, 
    decimal Amount);
