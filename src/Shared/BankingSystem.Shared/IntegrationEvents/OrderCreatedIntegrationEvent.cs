namespace BankingSystem.Shared.IntegrationEvents;

public record OrderCreatedIntegrationEvent(
    Guid UserId, 
    string Currency, 
    decimal Amount, 
    string TransactionType, 
    Guid ReferenceId);
