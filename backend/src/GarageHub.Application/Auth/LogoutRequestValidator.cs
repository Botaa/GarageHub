using FluentValidation;
using GarageHub.Contracts.Auth;

namespace GarageHub.Application.Auth;

public sealed class LogoutRequestValidator : AbstractValidator<LogoutRequest>
{
    public LogoutRequestValidator()
    {
        RuleFor(request => request.RefreshToken).NotEmpty().MaximumLength(1000);
    }
}
