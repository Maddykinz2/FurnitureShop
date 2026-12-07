using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using FurnitureShop.Models;
namespace FurnitureShop.Data.Configurations;
public class RoomCategoryConfiguration : IEntityTypeConfiguration<RoomCategory>
{
    /// <summary>Настраивает отображение сущности RoomCategory на схему PostgreSQL.</summary>
    public void Configure(EntityTypeBuilder<RoomCategory> b)
    {
        b.ToTable("Rooms");
        b.HasKey(r => r.Id);
        b.Property(r => r.Name).IsRequired().HasMaxLength(100);
        b.Property(r => r.Description).HasMaxLength(500);
        b.HasIndex(r => r.Name).IsUnique();
    }
}
