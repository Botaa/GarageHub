using GarageHub.Domain.Invoices;

namespace GarageHub.Domain.Tests;

public sealed class InvoiceTests
{
    [Fact]
    public void Items_calculate_net_vat_and_gross_totals()
    {
        var invoice = CreateInvoice(27);
        var labor = invoice.AddItem("Labor", 2, 10000);
        invoice.AddItem("Part", 1, 5000);
        Assert.Equal(20000, labor.NetAmount);
        Assert.Equal(5400, labor.VatAmount);
        Assert.Equal(25000, invoice.NetAmount);
        Assert.Equal(6750, invoice.VatAmount);
        Assert.Equal(31750, invoice.GrossAmount);
    }

    [Fact]
    public void Vat_rounding_uses_two_decimals()
    {
        var invoice = CreateInvoice(27);
        var item = invoice.AddItem("Small", 1, 99.99m);
        Assert.Equal(27.00m, item.VatAmount);
        Assert.Equal(126.99m, item.GrossAmount);
    }

    [Fact]
    public void Invoice_can_be_issued_and_paid()
    {
        var invoice = CreateInvoice(27);
        invoice.AddItem("Labor", 1, 1);
        invoice.ChangeStatus(InvoiceStatus.Issued);
        invoice.ChangeStatus(InvoiceStatus.Paid);
        Assert.Equal(InvoiceStatus.Paid, invoice.Status);
        Assert.NotNull(invoice.IssuedAt);
        Assert.NotNull(invoice.PaidAt);
    }

    [Fact]
    public void Issued_invoice_cannot_be_modified()
    {
        var invoice = CreateInvoice(27);
        invoice.AddItem("Labor", 1, 1);
        invoice.ChangeStatus(InvoiceStatus.Issued);
        Assert.Throws<InvalidOperationException>(() => invoice.AddItem("Part", 1, 1));
    }

    [Fact]
    public void Invalid_status_transition_is_rejected()
    {
        var invoice = CreateInvoice(27);
        Assert.Throws<InvalidOperationException>(() => invoice.ChangeStatus(InvoiceStatus.Paid));
    }

    private static Invoice CreateInvoice(decimal vatRate) => Invoice.Create("INV-TEST", Guid.NewGuid(), Guid.NewGuid(), vatRate, Guid.NewGuid());
}
