using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using FurnitureShop.Models;
namespace FurnitureShop.Data.Configurations;
public class ItemSpecConfiguration : IEntityTypeConfiguration<ItemSpec>
{
    /// <summary>Настраивает отображение сущности ItemSpec на схему PostgreSQL.</summary>
    public void Configure(EntityTypeBuilder<ItemSpec> b)
    {
        b.ToTable("ItemSpecs");
        b.HasKey(s => s.Id);
        b.Property(s => s.Material).HasMaxLength(150);
        b.Property(s => s.Colour).HasMaxLength(100);
        b.Property(s => s.Dimensions).HasMaxLength(100);
        b.HasOne(s => s.Furniture).WithOne(f => f.Spec).HasForeignKey<ItemSpec>(s => s.FurnitureId).OnDelete(DeleteBehavior.Cascade);
        b.HasIndex(s => s.FurnitureId).IsUnique();
    }
}
