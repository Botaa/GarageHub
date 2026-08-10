using GarageHub.Domain.Customers;

namespace GarageHub.Domain.Tests;

public sealed class CustomerTests
{
    [Fact]
    public void Create_normalizes_customer_data()
    {
        var customer = Customer.Create(
            "  Péter ",
            " Kovács  ",
            " peter@example.com ",
            " +36301234567 ",
            null,
            " ",
            "8200",
            null);

        Assert.Equal("Péter", customer.FirstName);
        Assert.Equal("Kovács", customer.LastName);
        Assert.Equal("peter@example.com", customer.Email);
        Assert.Equal("+36301234567", customer.PhoneNumber);
        Assert.Null(customer.City);
        Assert.False(customer.IsArchived);
    }

    [Fact]
    public void Archive_marks_customer_as_archived()
    {
        var customer = Customer.Create(
            "Péter", "Kovács", null, "+36301234567", null, null, null, null);

        customer.Archive();

        Assert.True(customer.IsArchived);
        Assert.NotNull(customer.UpdatedAt);
    }
}
