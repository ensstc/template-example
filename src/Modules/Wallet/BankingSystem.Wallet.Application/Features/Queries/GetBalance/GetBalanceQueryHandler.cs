using BankingSystem.Wallet.Application.Repositories;


namespace BankingSystem.Wallet.Application.Features.Queries.GetBalance;

public static class GetBalanceQueryHandler
{
    public static async Task<BalanceDto?> Handle(GetBalanceQuery query, IWalletRepository repository, CancellationToken cancellationToken)
    {
        var wallet = await repository.GetByUserIdAsync(query.UserId, cancellationToken);

        if (wallet == null)
            return null;

        return wallet.ToDto();
    }
}

