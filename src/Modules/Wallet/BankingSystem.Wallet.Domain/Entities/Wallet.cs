using BankingSystem.Wallet.Domain.Enums;

namespace BankingSystem.Wallet.Domain.Entities;

public class Wallet
{
    private readonly List<WalletTransaction> _transactions = new();

    public Guid Id { get; private set; }
    public Guid UserId { get; private set; }
    public string Currency { get; private set; } = string.Empty;
    public decimal Balance { get; private set; }
    public byte[] Version { get; private set; } = null!;
    public IReadOnlyCollection<WalletTransaction> Transactions => _transactions.AsReadOnly();

    // Ef Core
    private Wallet() { }

    public Wallet(Guid userId, string currency)
    {
        Id = Guid.NewGuid();
        UserId = userId;
        Currency = currency;
        Balance = 0;
        Version = Guid.NewGuid().ToByteArray(); // Initial version
    }

    public void Deposit(decimal amount, string? referenceId = null)
    {
        if (amount <= 0)
            throw new ArgumentOutOfRangeException(nameof(amount), "Deposit amount must be positive.");

        _transactions.Add(new WalletTransaction(Id, amount, TransactionType.Deposit, referenceId));
        Balance += amount;
    }

    public void Withdraw(decimal amount, string? referenceId = null)
    {
        if (amount <= 0)
            throw new ArgumentOutOfRangeException(nameof(amount), "Withdrawal amount must be positive.");

        if (Balance < amount)
            throw new InvalidOperationException("Insufficient balance.");

        _transactions.Add(new WalletTransaction(Id, amount, TransactionType.Withdrawal, referenceId));
        Balance -= amount;
    }
}
