using BankingSystem.Wallet.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BankingSystem.Wallet.Infrastructure.Data;

public class WalletDbContext : DbContext
{
    public const string DefaultSchema = "Wallet";

    public WalletDbContext(DbContextOptions<WalletDbContext> options) : base(options)
    {
    }

    public DbSet<Domain.Entities.Wallet> Wallets => Set<Domain.Entities.Wallet>();
    public DbSet<WalletTransaction> WalletTransactions => Set<WalletTransaction>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(DefaultSchema);

        modelBuilder.Entity<Domain.Entities.Wallet>(builder =>
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.UserId).IsRequired();
            builder.Property(x => x.Currency)
                .HasMaxLength(10)
                .IsRequired();
            builder.Property(x => x.Balance).HasPrecision(18, 2);
            
            // Optimistic Concurrency
            builder.Property(x => x.Version).IsRowVersion();

            builder.Metadata.FindNavigation(nameof(Domain.Entities.Wallet.Transactions))!
                .SetPropertyAccessMode(PropertyAccessMode.Field);
        });

        modelBuilder.Entity<WalletTransaction>(builder =>
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Amount).HasPrecision(18, 2);
            builder.Property(x => x.ReferenceId).HasMaxLength(100);
            builder.Property(x => x.TransactionDate).IsRequired();
        });

        base.OnModelCreating(modelBuilder);
    }
}
