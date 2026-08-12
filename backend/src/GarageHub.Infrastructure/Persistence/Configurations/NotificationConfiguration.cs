using GarageHub.Domain.Notifications;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GarageHub.Infrastructure.Persistence.Configurations;

internal sealed class NotificationConfiguration : IEntityTypeConfiguration<Notification>
{
    public void Configure(EntityTypeBuilder<Notification> builder)
    {
        builder.ToTable("Notifications");
        builder.HasKey(notification => notification.Id);
        builder.Property(notification => notification.Type).HasMaxLength(50).IsRequired();
        builder.Property(notification => notification.Title).HasMaxLength(200).IsRequired();
        builder.Property(notification => notification.Message).HasMaxLength(2000).IsRequired();
        builder.Property(notification => notification.CreatedAt).HasColumnType("timestamp with time zone");
        builder.Property(notification => notification.ReadAt).HasColumnType("timestamp with time zone");
        builder.HasOne(notification => notification.Customer).WithMany().HasForeignKey(notification => notification.CustomerId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(notification => notification.WorkOrder).WithMany().HasForeignKey(notification => notification.WorkOrderId).OnDelete(DeleteBehavior.Cascade);
        builder.HasIndex(notification => notification.CustomerId);
        builder.HasIndex(notification => notification.WorkOrderId);
        builder.HasIndex(notification => notification.CreatedAt);
    }
}
