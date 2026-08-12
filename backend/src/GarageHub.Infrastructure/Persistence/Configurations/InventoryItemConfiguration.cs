using GarageHub.Domain.Inventory;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GarageHub.Infrastructure.Persistence.Configurations;

internal sealed class InventoryItemConfiguration : IEntityTypeConfiguration<InventoryItem>
{
    public void Configure(EntityTypeBuilder<InventoryItem> builder)
    {
        builder.ToTable("InventoryItems");
        builder.HasKey(item => item.Id);
        builder.Property(item => item.Name).HasMaxLength(200).IsRequired();
        builder.Property(item => item.PartNumber).HasMaxLength(100);
        builder.Property(item => item.Category).HasMaxLength(100);
        builder.Property(item => item.PurchasePrice).HasPrecision(12, 2);
        builder.Property(item => item.SellingPrice).HasPrecision(12, 2);
        builder.Property(item => item.QuantityOnHand).HasPrecision(10, 2);
        builder.Property(item => item.MinimumQuantity).HasPrecision(10, 2);
        builder.Property(item => item.Location).HasMaxLength(100);
        builder.Property(item => item.CreatedAt).HasColumnType("timestamp with time zone");
        builder.Property(item => item.UpdatedAt).HasColumnType("timestamp with time zone");
        builder.Property<uint>("xmin").IsRowVersion();
        builder.Ignore(item => item.IsLowStock);
        builder.HasOne(item => item.Supplier).WithMany().HasForeignKey(item => item.SupplierId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(item => item.Name);
        builder.HasIndex(item => item.PartNumber).IsUnique().HasFilter("\"PartNumber\" IS NOT NULL");
        builder.HasIndex(item => item.SupplierId);
        builder.HasIndex(item => item.QuantityOnHand);
    }
}
