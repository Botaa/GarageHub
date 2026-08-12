using FluentValidation;
using GarageHub.Contracts.Chat;

namespace GarageHub.Application.Chat;

public sealed class SendChatMessageRequestValidator : AbstractValidator<SendChatMessageRequest>
{
    public SendChatMessageRequestValidator() => RuleFor(request => request.Content).NotEmpty().MaximumLength(1000);
}
