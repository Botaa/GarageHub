using FluentValidation;
using GarageHub.Contracts.Users;
using GarageHub.Domain.Users;

namespace GarageHub.Application.Users;

public sealed class CreateUserRequestValidator : AbstractValidator<CreateUserRequest>
{
    public CreateUserRequestValidator()
    {
        RuleFor(user => user.Email).NotEmpty().EmailAddress().MaximumLength(255);
        RuleFor(user => user.FirstName).NotEmpty().MaximumLength(100);
        RuleFor(user => user.LastName).NotEmpty().MaximumLength(100);
        RuleFor(user => user.Role)
            .NotEmpty()
            .Must(role => Enum.TryParse<UserRole>(role, true, out _))
            .WithMessage("The selected role is invalid.");
        RuleFor(user => user.Password)
            .MinimumLength(8)
            .MaximumLength(200)
            .Matches("[A-Z]").WithMessage("The password must contain an uppercase letter.")
            .Matches("[a-z]").WithMessage("The password must contain a lowercase letter.")
            .Matches("[0-9]").WithMessage("The password must contain a number.");
    }
}
