using MerchStore.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace MerchStore.Infrastructure;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users { get; set; }
    public DbSet<CoinTransfer> CoinTransfers { get; set; }
    public DbSet<BoughtMerch> BoughtMerch { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.Entity<CoinTransfer>(e =>
        {
            e.HasOne<User>()
                .WithMany()
                .HasForeignKey(x => x.FromUserId)
                .OnDelete(DeleteBehavior.Restrict);

            e.HasOne<User>()
                .WithMany()
                .HasForeignKey(o => o.ToUserId)
                .OnDelete(DeleteBehavior.Restrict);
        });
        builder.Entity<BoughtMerch>(e =>
        {
            e.HasOne<User>()
                .WithMany()
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}