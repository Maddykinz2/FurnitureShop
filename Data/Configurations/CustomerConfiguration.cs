using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using FurnitureShop.Models;
namespace FurnitureShop.Data.Configurations;
public class CustomerConfiguration : IEntityTypeConfiguration<Customer>
{
    /// <summary>Настраивает отображение сущности Customer на схему PostgreSQL.</summary>
    public void Configure(EntityTypeBuilder<Customer> b)
    {
        b.ToTable("Customers");
        b.HasKey(c => c.Id);
        b.Property(c => c.FullName).IsRequired().HasMaxLength(150);
        b.Property(c => c.Email).IsRequired().HasMaxLength(200);
        b.Property(c => c.Phone).HasMaxLength(30);
        b.Property(c => c.Address).HasMaxLength(500);
        b.HasIndex(c => c.Email).IsUnique();
    }
}
