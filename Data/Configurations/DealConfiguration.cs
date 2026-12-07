using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using FurnitureShop.Models;
namespace FurnitureShop.Data.Configurations;
public class DealConfiguration : IEntityTypeConfiguration<Deal>
{
    /// <summary>Настраивает отображение сущности Deal на схему PostgreSQL.</summary>
    public void Configure(EntityTypeBuilder<Deal> b)
    {
        b.ToTable("Deals");
        b.HasKey(d => d.Id);
        b.Property(d => d.Status).HasConversion<string>().HasMaxLength(30);
        b.Property(d => d.TotalAmount).HasColumnType("decimal(18,2)");
        b.Property(d => d.DeliveryAddress).HasMaxLength(500);
        b.HasOne(d => d.Customer).WithMany(c => c.Deals).HasForeignKey(d => d.CustomerId).OnDelete(DeleteBehavior.Restrict);
        b.HasIndex(d => d.CustomerId);
    }
}
public class DealLineConfiguration : IEntityTypeConfiguration<DealLine>
{
    /// <summary>Настраивает отображение сущности DealLine на схему PostgreSQL.</summary>
    public void Configure(EntityTypeBuilder<DealLine> b)
    {
        b.ToTable("DealLines");
        b.HasKey(l => l.Id);
        b.Property(l => l.PriceSnapshot).HasColumnType("decimal(18,2)");
        b.Ignore(l => l.LineAmount);
        b.HasOne(l => l.Deal).WithMany(d => d.Lines).HasForeignKey(l => l.DealId).OnDelete(DeleteBehavior.Cascade);
        b.HasOne(l => l.Furniture).WithMany(f => f.DealLines).HasForeignKey(l => l.FurnitureId).OnDelete(DeleteBehavior.Restrict);
        b.HasIndex(l => l.DealId);
        b.HasIndex(l => l.FurnitureId);
    }
}
public class CartEntryConfiguration : IEntityTypeConfiguration<CartEntry>
{
    /// <summary>Настраивает отображение сущности CartEntry на схему PostgreSQL.</summary>
    public void Configure(EntityTypeBuilder<CartEntry> b)
    {
        b.ToTable("CartEntries");
        b.HasKey(e => e.Id);
        b.HasOne(e => e.Customer).WithMany(c => c.CartEntries).HasForeignKey(e => e.CustomerId).OnDelete(DeleteBehavior.Cascade);
        b.HasOne(e => e.Furniture).WithMany(f => f.CartEntries).HasForeignKey(e => e.FurnitureId).OnDelete(DeleteBehavior.Cascade);
        b.HasIndex(e => e.CustomerId);
        b.HasIndex(e => e.FurnitureId);
    }
}
