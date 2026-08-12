using GarageHub.Domain.Users;

namespace GarageHub.Application.Auth;

public interface IPasswordService
{
    string Hash(User user, string password);
    bool Verify(User user, string passwordHash, string password);
}
