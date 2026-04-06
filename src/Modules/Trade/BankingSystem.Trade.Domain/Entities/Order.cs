namespace BankingSystem.Trade.Domain.Entities;

public enum OrderStatus
{
    Pending,
    Filled,
    Rejected
}

public enum OrderType
{
    Limit
}

public class Order
{
    public Guid Id { get; private set; }
    public Guid UserId { get; private set; }
    public string Pair { get; private set; } = string.Empty;
    public OrderSide Side { get; private set; }
    public OrderType Type { get; private set; }
    public decimal Price { get; private set; }
    public decimal Amount { get; private set; }
    public OrderStatus Status { get; private set; }
    public DateTime CreatedAt { get; private set; }

    private Order() { } // EF Core

    public Order(Guid userId, string pair, OrderSide side, decimal price, decimal amount)
    {
        if (amount <= 0) throw new ArgumentException("Amount must be greater than zero.", nameof(amount));
        if (price <= 0) throw new ArgumentException("Price must be greater than zero.", nameof(price));

        Id = Guid.NewGuid();
        UserId = userId;
        Pair = pair;
        Side = side;
        Type = OrderType.Limit;
        Price = price;
        Amount = amount;
        Status = OrderStatus.Pending;
        CreatedAt = DateTime.UtcNow;
    }

    public void Reject()
    {
        Status = OrderStatus.Rejected;
    }

    public void Fill()
    {
        Status = OrderStatus.Filled;
    }
}

public enum OrderSide
{
    Buy,
    Sell
}
