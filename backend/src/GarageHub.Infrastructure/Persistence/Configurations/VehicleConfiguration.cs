using GarageHub.Domain.Vehicles;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GarageHub.Infrastructure.Persistence.Configurations;

internal sealed class VehicleConfiguration : IEntityTypeConfiguration<Vehicle>
{
    public void Configure(EntityTypeBuilder<Vehicle> builder)
    {
        builder.ToTable("Vehicles");
        builder.HasKey(vehicle => vehicle.Id);

        builder.Property(vehicle => vehicle.LicensePlate).HasMaxLength(20).IsRequired();
        builder.Property(vehicle => vehicle.Vin).HasMaxLength(50);
        builder.Property(vehicle => vehicle.Make).HasMaxLength(100).IsRequired();
        builder.Property(vehicle => vehicle.Model).HasMaxLength(100).IsRequired();
        builder.Property(vehicle => vehicle.FuelType).HasMaxLength(50);
        builder.Property(vehicle => vehicle.EngineCode).HasMaxLength(100);
        builder.Property(vehicle => vehicle.Notes).HasMaxLength(2000);
        builder.Property(vehicle => vehicle.CreatedAt).HasColumnType("timestamp with time zone");
        builder.Property(vehicle => vehicle.UpdatedAt).HasColumnType("timestamp with time zone");

        builder.HasOne(vehicle => vehicle.Customer)
            .WithMany(customer => customer.Vehicles)
            .HasForeignKey(vehicle => vehicle.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(vehicle => vehicle.CustomerId);
        builder.HasIndex(vehicle => vehicle.Vin);
        builder.HasIndex(vehicle => vehicle.LicensePlate)
            .IsUnique()
            .HasFilter("\"IsArchived\" = false");
        builder.HasQueryFilter(vehicle => !vehicle.IsArchived);
    }
}
