using GarageHub.Domain.WorkOrders;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GarageHub.Infrastructure.Persistence.Configurations;

internal sealed class WorkOrderItemConfiguration : IEntityTypeConfiguration<WorkOrderItem>
{
    public void Configure(EntityTypeBuilder<WorkOrderItem> builder)
    {
        builder.ToTable("WorkOrderItems");
        builder.HasKey(item => item.Id);
        builder.Property(item => item.Description).HasMaxLength(255).IsRequired();
        builder.Property(item => item.Quantity).HasPrecision(10, 2);
        builder.Property(item => item.UnitPrice).HasPrecision(12, 2);
        builder.Property(item => item.CreatedAt).HasColumnType("timestamp with time zone");
        builder.Ignore(item => item.TotalPrice);
        builder.HasOne(item => item.InventoryItem).WithMany().HasForeignKey(item => item.InventoryItemId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(item => item.WorkOrderId);
        builder.HasIndex(item => item.InventoryItemId);
    }
}
