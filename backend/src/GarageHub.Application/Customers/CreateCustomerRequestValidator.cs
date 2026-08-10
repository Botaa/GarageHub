using FluentValidation;
using GarageHub.Contracts.Customers;

namespace GarageHub.Application.Customers;

public sealed class CreateCustomerRequestValidator : AbstractValidator<CreateCustomerRequest>
{
    public CreateCustomerRequestValidator()
    {
        RuleFor(customer => customer.FirstName).NotEmpty().MaximumLength(100);
        RuleFor(customer => customer.LastName).NotEmpty().MaximumLength(100);
        RuleFor(customer => customer.Email).EmailAddress().MaximumLength(255)
            .When(customer => !string.IsNullOrWhiteSpace(customer.Email));
        RuleFor(customer => customer.PhoneNumber).NotEmpty().MaximumLength(50);
        RuleFor(customer => customer.AddressLine).MaximumLength(255);
        RuleFor(customer => customer.City).MaximumLength(100);
        RuleFor(customer => customer.PostalCode).MaximumLength(20);
        RuleFor(customer => customer.Notes).MaximumLength(2000);
    }
}
