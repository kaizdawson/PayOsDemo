using Microsoft.EntityFrameworkCore;
using PayOsDemo.Models;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace PayOsDemo.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Wallet> Wallets => Set<Wallet>();
    public DbSet<CoinPackage> CoinPackages => Set<CoinPackage>();
    public DbSet<Transaction> Transactions => Set<Transaction>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Transaction>()
        .HasIndex(x => x.OrderCode)
        .IsUnique();


        modelBuilder.Entity<Wallet>().HasData(
            new Wallet { WalletId = 1, BalanceCoin = 0 },
            new Wallet { WalletId = 2, BalanceCoin = 0 },
            new Wallet { WalletId = 3, BalanceCoin = 0 }
        );

        modelBuilder.Entity<CoinPackage>().HasData(
            new CoinPackage { CoinPackageId = 1, Coin = 100, Money = 10000m },
            new CoinPackage { CoinPackageId = 2, Coin = 200, Money = 20000m },
            new CoinPackage { CoinPackageId = 3, Coin = 500, Money = 50000m }
        );
    }
}
