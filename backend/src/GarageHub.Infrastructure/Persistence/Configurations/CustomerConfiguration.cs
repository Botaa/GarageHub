using GarageHub.Domain.Customers;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GarageHub.Infrastructure.Persistence.Configurations;

internal sealed class CustomerConfiguration : IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> builder)
    {
        builder.ToTable("Customers");
        builder.HasKey(customer => customer.Id);

        builder.Property(customer => customer.FirstName).HasMaxLength(100).IsRequired();
        builder.Property(customer => customer.LastName).HasMaxLength(100).IsRequired();
        builder.Property(customer => customer.Email).HasMaxLength(255);
        builder.Property(customer => customer.PhoneNumber).HasMaxLength(50).IsRequired();
        builder.Property(customer => customer.AddressLine).HasMaxLength(255);
        builder.Property(customer => customer.City).HasMaxLength(100);
        builder.Property(customer => customer.PostalCode).HasMaxLength(20);
        builder.Property(customer => customer.Notes).HasMaxLength(2000);
        builder.Property(customer => customer.CreatedAt).HasColumnType("timestamp with time zone");
        builder.Property(customer => customer.UpdatedAt).HasColumnType("timestamp with time zone");

        builder.HasIndex(customer => customer.LastName);
        builder.HasIndex(customer => customer.Email);
        builder.HasIndex(customer => customer.PhoneNumber);
        builder.HasQueryFilter(customer => !customer.IsArchived);
    }
}
