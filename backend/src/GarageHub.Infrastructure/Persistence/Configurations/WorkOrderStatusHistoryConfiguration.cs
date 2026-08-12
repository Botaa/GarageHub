using GarageHub.Domain.WorkOrders;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GarageHub.Infrastructure.Persistence.Configurations;

internal sealed class WorkOrderStatusHistoryConfiguration : IEntityTypeConfiguration<WorkOrderStatusHistory>
{
    public void Configure(EntityTypeBuilder<WorkOrderStatusHistory> builder)
    {
        builder.ToTable("WorkOrderStatusHistory");
        builder.HasKey(history => history.Id);
        builder.Property(history => history.FromStatus).HasConversion<string>().HasMaxLength(50);
        builder.Property(history => history.ToStatus).HasConversion<string>().HasMaxLength(50).IsRequired();
        builder.Property(history => history.CreatedAt).HasColumnType("timestamp with time zone");
        builder.HasOne(history => history.ChangedByUser).WithMany().HasForeignKey(history => history.ChangedByUserId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(history => history.WorkOrderId);
        builder.HasIndex(history => history.CreatedAt);
    }
}
