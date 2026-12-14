
using FinanceMarketSimulator.DAL.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace FinanceMarketSimulator.DAL.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Asset> Assets { get; set; }

        public DbSet<Wallet> Wallets { get; set; }

        public DbSet<Trade> Trades { get; set; }

        public DbSet<Holding> Holdings { get; set; }


        // Personal Finance DbSets
         public DbSet<Category> Categories { get; set; }

        public DbSet<Transaction> Transactions { get; set; }

        public DbSet<Budget> Budgets { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // User and Wallet relationship
            builder.Entity<Wallet>()
                .HasOne<ApplicationUser>()
                .WithOne()
                .HasForeignKey<Wallet>(w => w.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // Wallet and Trade relationship
            builder.Entity<Trade>()
                .HasOne<Wallet>()
                .WithMany()
                .HasForeignKey(t => t.WalletId)
                .OnDelete(DeleteBehavior.Restrict);

            // Asset and Trade relationship
            builder.Entity<Trade>()
                .HasOne<Asset>()
                .WithMany()
                .HasForeignKey(t => t.AssetId)
                .OnDelete(DeleteBehavior.Restrict);

            // User and Holding relationship
            builder.Entity<Holding>()
                .HasOne<ApplicationUser>()
                .WithMany()
                .HasForeignKey(h => h.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // Asset and Holding relationship
            builder.Entity<Holding>()
                .HasOne<Asset>()
                .WithMany()
                .HasForeignKey(h => h.AssetId)
                .OnDelete(DeleteBehavior.Restrict);

            // One holding per user and asset
            builder.Entity<Holding>()
                .HasIndex(h => new { h.UserId, h.AssetId })
                .IsUnique();

             // =====================================
            // PERSONAL FINANCE RELATIONSHIPS
            // =====================================

            // User and Category relationship (One-to-Many)
            builder.Entity<Category>()
                .HasOne(c => c.User)
                .WithMany()
                .HasForeignKey(c => c.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // User and Transaction relationship (One-to-Many)
            builder.Entity<Transaction>()
                .HasOne(t => t.User)
                .WithMany()
                .HasForeignKey(t => t.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // Category and Transaction relationship (One-to-Many)
            builder.Entity<Transaction>()
                .HasOne(t => t.Category)
                .WithMany(c => c.Transactions)
                .HasForeignKey(t => t.CategoryId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);

            // User and Budget relationship (One-to-Many)
            builder.Entity<Budget>()
                .HasOne(b => b.User)
                .WithMany()
                .HasForeignKey(b => b.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // Category and Budget relationship (One-to-Many)
            builder.Entity<Budget>()
                .HasOne(b => b.Category)
                .WithMany(c => c.Budgets)
                .HasForeignKey(b => b.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);
   

            // Decimal precision
            builder.Entity<Asset>()
                .Property(a => a.CurrentPrice)
                .HasPrecision(18, 8);

            builder.Entity<Wallet>()
                .Property(w => w.Balance)
                .HasPrecision(18, 2);

            builder.Entity<Holding>()
                .Property(h => h.Quantity)
                .HasPrecision(18, 8);

            builder.Entity<Holding>()
                .Property(h => h.AveragePurchasePrice)
                .HasPrecision(18, 8);

            builder.Entity<Trade>()
                .Property(t => t.Quantity)
                .HasPrecision(18, 8);

            builder.Entity<Trade>()
                .Property(t => t.PriceAtExecution)
                .HasPrecision(18, 8);

            builder.Entity<Trade>()
                .Property(t => t.TotalAmount)
                .HasPrecision(18, 2);


            // Personal Finance
            builder.Entity<Transaction>()
                .Property(t => t.Amount)
                .HasPrecision(18, 2);

            builder.Entity<Budget>()
                .Property(b => b.Amount)
                .HasPrecision(18, 2);

            builder.Entity<Budget>()
                .Property(b => b.SpentAmount)
                .HasPrecision(18, 2);
    

            // Sample assets
            var seedDate = new DateTime(
                2026, 12, 1, 0, 0, 0, DateTimeKind.Utc);

            builder.Entity<Asset>().HasData(
                new Asset
                {
                    Id = 1,
                    Symbol = "AAPL",
                    Name = "Apple",
                    Type = AssetType.Stock,
                    CurrentPrice = 200m,
                    LastUpdated = seedDate,
                    IsActive = true
                },
                new Asset
                {
                    Id = 2,
                    Symbol = "MSFT",
                    Name = "Microsoft",
                    Type = AssetType.Stock,
                    CurrentPrice = 420m,
                    LastUpdated = seedDate,
                    IsActive = true
                },
                new Asset
                {
                    Id = 3,
                    Symbol = "TSLA",
                    Name = "Tesla",
                    Type = AssetType.Stock,
                    CurrentPrice = 250m,
                    LastUpdated = seedDate,
                    IsActive = true
                },
                new Asset
                {
                    Id = 4,
                    Symbol = "BTC",
                    Name = "Bitcoin",
                    Type = AssetType.Cryptocurrency,
                    CurrentPrice = 95000m,
                    LastUpdated = seedDate,
                    IsActive = true
                },
                new Asset
                {
                    Id = 5,
                    Symbol = "ETH",
                    Name = "Ethereum",
                    Type = AssetType.Cryptocurrency,
                    CurrentPrice = 3500m,
                    LastUpdated = seedDate,
                    IsActive = true
                }
            );
        }
    }
}
