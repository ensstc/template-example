using BankingSystem.Trade.Application.Features.Commands.PlaceOrder;
using BankingSystem.Api.Models;
using Wolverine;

namespace BankingSystem.Api.Endpoints;

public static class TradeEndpoints
{
    public static void MapTradeEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/trade");

        group.MapPost("/place-order", async (PlaceOrderCommand command, IMessageBus bus) =>
        {
            var result = await bus.InvokeAsync<Guid>(command);

            return Results.Ok(new PlaceOrderResponse(result, "Order placed successfully."));
        });
    }
}

