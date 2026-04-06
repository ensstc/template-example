using BankingSystem.Trade.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BankingSystem.Trade.Infrastructure.Data;

public class TradeDbContext(DbContextOptions<TradeDbContext> options) : DbContext(options)
{
    public DbSet<Order> Orders => Set<Order>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("Trade");

        modelBuilder.Entity<Order>(builder =>
        {
            builder.ToTable("Orders");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Price)
                .HasPrecision(18, 2)
                .IsRequired();

            builder.Property(x => x.Amount)
                .HasPrecision(18, 8)
                .IsRequired();

            builder.Property(x => x.Pair)
                .HasMaxLength(50)
                .IsRequired();

            builder.Property(x => x.Status)
                .HasConversion<string>()
                .HasMaxLength(20);

            builder.Property(x => x.Side)
                .HasConversion<string>()
                .HasMaxLength(10);

            builder.Property(x => x.Type)
                .HasConversion<string>()
                .HasMaxLength(10);
        });

        base.OnModelCreating(modelBuilder);
    }
}
