namespace BankingSystem.Shared.Interfaces;

public interface IWalletService : IIntegrationContract
{
    Task<bool> HasEnoughBalance(Guid userId, string currency, decimal amount);
}
