using GarageHub.Domain.Inventory;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GarageHub.Infrastructure.Persistence.Configurations;

internal sealed class StockMovementConfiguration : IEntityTypeConfiguration<StockMovement>
{
    public void Configure(EntityTypeBuilder<StockMovement> builder)
    {
        builder.ToTable("StockMovements");
        builder.HasKey(movement => movement.Id);
        builder.Property(movement => movement.Type).HasConversion<string>().HasMaxLength(50).IsRequired();
        builder.Property(movement => movement.Quantity).HasPrecision(10, 2);
        builder.Property(movement => movement.Reason).HasMaxLength(1000);
        builder.Property(movement => movement.CreatedAt).HasColumnType("timestamp with time zone");
        builder.HasOne(movement => movement.InventoryItem).WithMany().HasForeignKey(movement => movement.InventoryItemId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(movement => movement.WorkOrder).WithMany().HasForeignKey(movement => movement.WorkOrderId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(movement => movement.CreatedByUser).WithMany().HasForeignKey(movement => movement.CreatedByUserId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(movement => movement.InventoryItemId);
        builder.HasIndex(movement => movement.WorkOrderId);
        builder.HasIndex(movement => movement.CreatedAt);
    }
}
