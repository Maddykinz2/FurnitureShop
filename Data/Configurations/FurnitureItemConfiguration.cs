using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using FurnitureShop.Models;
namespace FurnitureShop.Data.Configurations;
public class FurnitureItemConfiguration : IEntityTypeConfiguration<FurnitureItem>
{
    /// <summary>Настраивает отображение сущности FurnitureItem на схему PostgreSQL.</summary>
    public void Configure(EntityTypeBuilder<FurnitureItem> b)
    {
        b.ToTable("Furniture");
        b.HasKey(f => f.Id);
        b.Property(f => f.Name).IsRequired().HasMaxLength(200);
        b.Property(f => f.Description).HasMaxLength(2000);
        b.Property(f => f.Price).HasColumnType("decimal(18,2)");
        b.Property(f => f.PhotoUrl).HasMaxLength(500);
        b.HasOne(f => f.Room).WithMany(r => r.Products).HasForeignKey(f => f.RoomId).OnDelete(DeleteBehavior.Restrict);
        b.HasIndex(f => f.RoomId);
    }
}
