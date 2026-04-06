using BankingSystem.Trade.Domain.Entities;

namespace BankingSystem.Trade.Application.Repositories;

public interface IOrderRepository
{
    void Add(Order order);
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
