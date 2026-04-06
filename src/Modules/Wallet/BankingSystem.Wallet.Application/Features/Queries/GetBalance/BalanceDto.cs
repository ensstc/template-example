namespace BankingSystem.Wallet.Application.Features.Queries.GetBalance;

public record BalanceDto(Guid WalletId, Guid UserId, decimal Balance);

public static class BalanceMappingExtensions
{
    public static BalanceDto ToDto(this Domain.Entities.Wallet wallet)
    {
        return new BalanceDto(wallet.Id, wallet.UserId, wallet.Balance);
    }
}
