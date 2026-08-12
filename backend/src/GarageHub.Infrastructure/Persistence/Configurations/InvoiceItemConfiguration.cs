using GarageHub.Domain.Invoices;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GarageHub.Infrastructure.Persistence.Configurations;

internal sealed class InvoiceItemConfiguration : IEntityTypeConfiguration<InvoiceItem>
{
    public void Configure(EntityTypeBuilder<InvoiceItem> builder)
    {
        builder.ToTable("InvoiceItems");
        builder.HasKey(item => item.Id);
        builder.Property(item => item.Description).HasMaxLength(255).IsRequired();
        builder.Property(item => item.Quantity).HasPrecision(10, 2);
        builder.Property(item => item.UnitPrice).HasPrecision(12, 2);
        builder.Property(item => item.NetAmount).HasPrecision(12, 2);
        builder.Property(item => item.VatAmount).HasPrecision(12, 2);
        builder.Property(item => item.GrossAmount).HasPrecision(12, 2);
        builder.HasIndex(item => item.InvoiceId);
    }
}
