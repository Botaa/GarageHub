using FluentValidation;
using GarageHub.Application.Auth;
using GarageHub.Application.Common.Exceptions;
using GarageHub.Contracts.Users;
using GarageHub.Domain.Users;

namespace GarageHub.Application.Users;

internal sealed class UserService(
    IUserRepository repository,
    IPasswordService passwordService,
    IValidator<CreateUserRequest> validator) : IUserService
{
    public async Task<IReadOnlyList<UserResponse>> GetAllAsync(CancellationToken cancellationToken) =>
        (await repository.GetAllAsync(cancellationToken)).Select(Map).ToArray();

    public async Task<Guid> CreateAsync(
        CreateUserRequest request,
        CancellationToken cancellationToken)
    {
        var validation = await validator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
        {
            throw new RequestValidationException(validation.Errors);
        }

        var normalizedEmail = User.NormalizeEmail(request.Email);
        if (await repository.GetByEmailAsync(normalizedEmail, cancellationToken) is not null)
        {
            throw new ConflictException($"A user with email '{normalizedEmail}' already exists.");
        }

        var role = Enum.Parse<UserRole>(request.Role, true);
        var user = User.Create(normalizedEmail, request.FirstName, request.LastName, role);
        user.SetPasswordHash(passwordService.Hash(user, request.Password));

        await repository.AddAsync(user, cancellationToken);
        await repository.SaveChangesAsync(cancellationToken);
        return user.Id;
    }

    private static UserResponse Map(User user) => new(
        user.Id,
        user.Email,
        user.FirstName,
        user.LastName,
        user.Role.ToString(),
        user.IsActive,
        user.CreatedAt);
}
