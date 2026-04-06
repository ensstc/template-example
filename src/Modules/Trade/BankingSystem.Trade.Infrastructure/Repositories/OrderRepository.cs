using BankingSystem.Trade.Application.Repositories;
using BankingSystem.Trade.Domain.Entities;
using BankingSystem.Trade.Infrastructure.Data;

namespace BankingSystem.Trade.Infrastructure.Repositories;

public class OrderRepository(TradeDbContext context) : IOrderRepository
{
    public void Add(Order order)
    {
        context.Orders.Add(order);
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return context.SaveChangesAsync(cancellationToken);
    }
}
