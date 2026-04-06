using BankingSystem.Wallet.Domain.Entities;

namespace BankingSystem.Wallet.Application.Repositories;

public interface IWalletRepository
{
    Task<Domain.Entities.Wallet?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<Domain.Entities.Wallet?> GetByUserAndCurrencyAsync(Guid userId, string currency, CancellationToken cancellationToken = default);
}

