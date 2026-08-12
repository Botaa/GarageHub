using GarageHub.Domain.Invoices;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GarageHub.Infrastructure.Persistence.Configurations;

internal sealed class InvoiceConfiguration : IEntityTypeConfiguration<Invoice>
{
    public void Configure(EntityTypeBuilder<Invoice> builder)
    {
        builder.ToTable("Invoices");
        builder.HasKey(invoice => invoice.Id);
        builder.Property(invoice => invoice.InvoiceNumber).HasMaxLength(50).IsRequired();
        builder.Property(invoice => invoice.Status).HasConversion<string>().HasMaxLength(50).IsRequired();
        builder.Property(invoice => invoice.NetAmount).HasPrecision(12, 2);
        builder.Property(invoice => invoice.VatRate).HasPrecision(5, 2);
        builder.Property(invoice => invoice.VatAmount).HasPrecision(12, 2);
        builder.Property(invoice => invoice.GrossAmount).HasPrecision(12, 2);
        builder.Property(invoice => invoice.CreatedAt).HasColumnType("timestamp with time zone");
        builder.Property(invoice => invoice.IssuedAt).HasColumnType("timestamp with time zone");
        builder.Property(invoice => invoice.PaidAt).HasColumnType("timestamp with time zone");
        builder.HasOne(invoice => invoice.WorkOrder).WithOne().HasForeignKey<Invoice>(invoice => invoice.WorkOrderId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(invoice => invoice.Customer).WithMany().HasForeignKey(invoice => invoice.CustomerId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(invoice => invoice.CreatedByUser).WithMany().HasForeignKey(invoice => invoice.CreatedByUserId).OnDelete(DeleteBehavior.Restrict);
        builder.HasMany(invoice => invoice.Items).WithOne(item => item.Invoice).HasForeignKey(item => item.InvoiceId).OnDelete(DeleteBehavior.Cascade);
        builder.Navigation(invoice => invoice.Items).UsePropertyAccessMode(PropertyAccessMode.Field);
        builder.HasIndex(invoice => invoice.InvoiceNumber).IsUnique();
        builder.HasIndex(invoice => invoice.WorkOrderId).IsUnique();
        builder.HasIndex(invoice => invoice.CustomerId);
        builder.HasIndex(invoice => invoice.Status);
    }
}
