using GarageHub.Contracts.Users;

namespace GarageHub.Application.Users;

public interface IUserService
{
    Task<IReadOnlyList<UserResponse>> GetAllAsync(CancellationToken cancellationToken);
    Task<Guid> CreateAsync(CreateUserRequest request, CancellationToken cancellationToken);
}
