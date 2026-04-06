using BankingSystem.Wallet.Application.Features.Queries.GetBalance;
using BankingSystem.Api.Models;
using Wolverine;

namespace BankingSystem.Api.Endpoints;

public static class WalletEndpoints
{
    public static void MapWalletEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/wallet");

        group.MapGet("/{userId:guid}/balance", async (Guid userId, IMessageBus bus) =>
        {
            var result = await bus.InvokeAsync<BalanceDto?>(new GetBalanceQuery(userId));

            return result is not null 
                ? Results.Ok(result) 
                : Results.NotFound(new ErrorResponse("Wallet not found for the given user."));
        });
    }
}

