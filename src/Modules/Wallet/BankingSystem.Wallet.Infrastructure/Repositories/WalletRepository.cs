using BankingSystem.Wallet.Domain.Entities;
using BankingSystem.Wallet.Application.Repositories;
using BankingSystem.Wallet.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace BankingSystem.Wallet.Infrastructure.Repositories;

public class WalletRepository(WalletDbContext context) : IWalletRepository
{
    public Task<Domain.Entities.Wallet?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return context.Wallets
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.UserId == userId, cancellationToken);
    }

    public Task<Domain.Entities.Wallet?> GetByUserAndCurrencyAsync(Guid userId, string currency, CancellationToken cancellationToken = default)
    {
        return context.Wallets
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.UserId == userId && x.Currency == currency, cancellationToken);
    }
}

