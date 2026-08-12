using GarageHub.Domain.Appointments;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GarageHub.Infrastructure.Persistence.Configurations;

internal sealed class AppointmentConfiguration : IEntityTypeConfiguration<Appointment>
{
    public void Configure(EntityTypeBuilder<Appointment> builder)
    {
        builder.ToTable("Appointments");
        builder.HasKey(appointment => appointment.Id);

        builder.Property(appointment => appointment.ScheduledStart).HasColumnType("timestamp with time zone");
        builder.Property(appointment => appointment.ProblemDescription).HasMaxLength(2000).IsRequired();
        builder.Property(appointment => appointment.Status).HasConversion<string>().HasMaxLength(50).IsRequired();
        builder.Property(appointment => appointment.Notes).HasMaxLength(2000);
        builder.Property(appointment => appointment.CreatedAt).HasColumnType("timestamp with time zone");
        builder.Property(appointment => appointment.UpdatedAt).HasColumnType("timestamp with time zone");

        builder.HasOne(appointment => appointment.Customer)
            .WithMany()
            .HasForeignKey(appointment => appointment.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(appointment => appointment.Vehicle)
            .WithMany()
            .HasForeignKey(appointment => appointment.VehicleId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(appointment => appointment.CreatedByUser)
            .WithMany()
            .HasForeignKey(appointment => appointment.CreatedByUserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(appointment => appointment.ScheduledStart);
        builder.HasIndex(appointment => appointment.Status);
        builder.HasIndex(appointment => appointment.CustomerId);
        builder.HasIndex(appointment => appointment.VehicleId);
        builder.HasIndex(appointment => appointment.CreatedByUserId);
    }
}
