using BankingSystem.Shared.Interfaces;
using BankingSystem.Wallet.Application.Repositories;

namespace BankingSystem.Wallet.Infrastructure.Services;

public class WalletService(IWalletRepository repository) : IWalletService
{
    public async Task<bool> HasEnoughBalance(Guid userId, string currency, decimal amount)
    {
        var wallet = await repository.GetByUserAndCurrencyAsync(userId, currency);

        if (wallet == null)
            return false;

        return wallet.Balance >= amount;
    }
}

