
using System;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using StockHub.Domain.Entities;
using StockHub.Infrastructure.Identity;

namespace StockHub.Infrastructure.Persistence;

public class StockHubDbContext
    : IdentityDbContext<AppUser, IdentityRole<Guid>, Guid>
{
    public StockHubDbContext(
        DbContextOptions<StockHubDbContext> options)
        : base(options)
    {
    }

    public DbSet<Category> Categories => Set<Category>();

    public DbSet<Product> Products => Set<Product>();

    public DbSet<Warehouse> Warehouses => Set<Warehouse>();

    public DbSet<Inventory> Inventories => Set<Inventory>();

    public DbSet<User> UserProfiles => Set<User>();

    public DbSet<Receipt> Receipts => Set<Receipt>();

    public DbSet<ReceiptItem> ReceiptItems => Set<ReceiptItem>();

    public DbSet<ApprovalToken> ApprovalTokens => Set<ApprovalToken>();

    protected override void OnModelCreating(
        ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(StockHubDbContext).Assembly);
    }
}
