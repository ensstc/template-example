using BankingSystem.Wallet.Domain.Enums;

namespace BankingSystem.Wallet.Domain.Entities;

public class WalletTransaction
{
    public Guid Id { get; private set; }
    public Guid WalletId { get; private set; }
    public decimal Amount { get; private set; }
    public DateTime TransactionDate { get; private set; }
    public TransactionType Type { get; private set; }
    public string? ReferenceId { get; private set; }

    // Ef Core
    private WalletTransaction() { }

    public WalletTransaction(Guid walletId, decimal amount, TransactionType type, string? referenceId = null)
    {
        Id = Guid.NewGuid();
        WalletId = walletId;
        Amount = amount;
        Type = type;
        ReferenceId = referenceId;
        TransactionDate = DateTime.UtcNow;
    }
}
