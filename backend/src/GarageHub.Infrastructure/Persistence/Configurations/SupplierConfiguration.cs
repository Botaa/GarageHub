using GarageHub.Domain.Inventory;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GarageHub.Infrastructure.Persistence.Configurations;

internal sealed class SupplierConfiguration : IEntityTypeConfiguration<Supplier>
{
    public void Configure(EntityTypeBuilder<Supplier> builder)
    {
        builder.ToTable("Suppliers");
        builder.HasKey(supplier => supplier.Id);
        builder.Property(supplier => supplier.Name).HasMaxLength(200).IsRequired();
        builder.Property(supplier => supplier.Email).HasMaxLength(255);
        builder.Property(supplier => supplier.PhoneNumber).HasMaxLength(50);
        builder.Property(supplier => supplier.Address).HasMaxLength(255);
        builder.Property(supplier => supplier.Notes).HasMaxLength(2000);
        builder.Property(supplier => supplier.CreatedAt).HasColumnType("timestamp with time zone");
        builder.HasIndex(supplier => supplier.Name);
    }
}
