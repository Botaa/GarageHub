using GarageHub.Domain.WorkOrders;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GarageHub.Infrastructure.Persistence.Configurations;

internal sealed class WorkOrderConfiguration : IEntityTypeConfiguration<WorkOrder>
{
    public void Configure(EntityTypeBuilder<WorkOrder> builder)
    {
        builder.ToTable("WorkOrders");
        builder.HasKey(workOrder => workOrder.Id);
        builder.Property(workOrder => workOrder.WorkOrderNumber).HasMaxLength(50).IsRequired();
        builder.Property(workOrder => workOrder.ReportedIssue).HasMaxLength(2000).IsRequired();
        builder.Property(workOrder => workOrder.Diagnosis).HasMaxLength(4000);
        builder.Property(workOrder => workOrder.WorkPerformed).HasMaxLength(4000);
        builder.Property(workOrder => workOrder.Status).HasConversion<string>().HasMaxLength(50).IsRequired();
        builder.Property(workOrder => workOrder.LaborHours).HasPrecision(8, 2);
        builder.Property(workOrder => workOrder.LaborRate).HasPrecision(12, 2);
        builder.Property(workOrder => workOrder.PartsTotal).HasPrecision(12, 2);
        builder.Ignore(workOrder => workOrder.LaborTotal);
        builder.Ignore(workOrder => workOrder.TotalAmount);
        builder.Property(workOrder => workOrder.CreatedAt).HasColumnType("timestamp with time zone");
        builder.Property(workOrder => workOrder.UpdatedAt).HasColumnType("timestamp with time zone");
        builder.Property(workOrder => workOrder.ClosedAt).HasColumnType("timestamp with time zone");

        builder.HasOne(workOrder => workOrder.Customer).WithMany().HasForeignKey(workOrder => workOrder.CustomerId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(workOrder => workOrder.Vehicle).WithMany().HasForeignKey(workOrder => workOrder.VehicleId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(workOrder => workOrder.Appointment).WithMany().HasForeignKey(workOrder => workOrder.AppointmentId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(workOrder => workOrder.AssignedMechanic).WithMany().HasForeignKey(workOrder => workOrder.AssignedMechanicId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(workOrder => workOrder.CreatedByUser).WithMany().HasForeignKey(workOrder => workOrder.CreatedByUserId).OnDelete(DeleteBehavior.Restrict);
        builder.HasMany(workOrder => workOrder.StatusHistory).WithOne(history => history.WorkOrder).HasForeignKey(history => history.WorkOrderId);
        builder.Navigation(workOrder => workOrder.StatusHistory).UsePropertyAccessMode(PropertyAccessMode.Field);
        builder.HasMany(workOrder => workOrder.Items).WithOne(item => item.WorkOrder).HasForeignKey(item => item.WorkOrderId);
        builder.Navigation(workOrder => workOrder.Items).UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.HasIndex(workOrder => workOrder.WorkOrderNumber).IsUnique();
        builder.HasIndex(workOrder => workOrder.AppointmentId).IsUnique();
        builder.HasIndex(workOrder => workOrder.Status);
        builder.HasIndex(workOrder => workOrder.CustomerId);
        builder.HasIndex(workOrder => workOrder.VehicleId);
        builder.HasIndex(workOrder => workOrder.AssignedMechanicId);
        builder.HasIndex(workOrder => workOrder.CreatedAt);
    }
}
