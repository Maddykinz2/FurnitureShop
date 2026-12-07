using Microsoft.EntityFrameworkCore;
using FurnitureShop.Models;
namespace FurnitureShop.Data;
public class FurnitureContext : DbContext
{
    /// <summary>Инициализирует контекст базы данных с указанными настройками.</summary>
    public FurnitureContext(DbContextOptions<FurnitureContext> options) : base(options) { }
    public DbSet<RoomCategory> Rooms => Set<RoomCategory>();
    public DbSet<FurnitureItem> Furniture => Set<FurnitureItem>();
    public DbSet<ItemSpec> ItemSpecs => Set<ItemSpec>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Deal> Deals => Set<Deal>();
    public DbSet<DealLine> DealLines => Set<DealLine>();
    public DbSet<CartEntry> CartEntries => Set<CartEntry>();
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(FurnitureContext).Assembly);
        ShowroomSeeder.Populate(modelBuilder);
    }
}
