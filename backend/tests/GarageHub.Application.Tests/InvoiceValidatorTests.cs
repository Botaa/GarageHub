using GarageHub.Application.Invoices;
using GarageHub.Contracts.Invoices;

namespace GarageHub.Application.Tests;

public sealed class InvoiceValidatorTests
{
    [Theory]
    [InlineData(27, true)]
    [InlineData(0, true)]
    [InlineData(-1, false)]
    [InlineData(101, false)]
    public async Task Vat_rate_must_be_between_zero_and_hundred(decimal rate, bool expected)
    {
        var result = await new GenerateInvoiceRequestValidator().ValidateAsync(new GenerateInvoiceRequest(rate));
        Assert.Equal(expected, result.IsValid);
    }

    [Theory]
    [InlineData("Issued", true)]
    [InlineData("Paid", true)]
    [InlineData("Unknown", false)]
    public async Task Status_must_be_known(string status, bool expected)
    {
        var result = await new ChangeInvoiceStatusRequestValidator().ValidateAsync(new ChangeInvoiceStatusRequest(status));
        Assert.Equal(expected, result.IsValid);
    }
}
