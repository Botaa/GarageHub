using GarageHub.Application.Auth;
using GarageHub.Domain.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace GarageHub.Infrastructure.Persistence;

internal sealed class DatabaseSeeder(
    GarageHubDbContext dbContext,
    IPasswordService passwordService,
    IConfiguration configuration)
{
    public async Task SeedAsync(CancellationToken cancellationToken)
    {
        var password = configuration["SeedAdmin:Password"];
        if (string.IsNullOrWhiteSpace(password))
        {
            return;
        }

        var users = new List<(string Email, string FirstName, string LastName, UserRole Role)>
        {
            (
                configuration["SeedAdmin:Email"] ?? "admin@garagehub.local",
                "GarageHub",
                "Admin",
                UserRole.Admin),
        };

        if (bool.TryParse(configuration["SeedDemoUsers:Enabled"], out var seedDemoUsers) && seedDemoUsers)
        {
            users.AddRange([
                ("manager@garagehub.local", "GarageHub", "Manager", UserRole.Manager),
                ("receptionist@garagehub.local", "GarageHub", "Receptionist", UserRole.Receptionist),
                ("mechanic@garagehub.local", "GarageHub", "Mechanic", UserRole.Mechanic),
            ]);
        }

        foreach (var seedUser in users)
        {
            var email = User.NormalizeEmail(seedUser.Email);
            if (await dbContext.Users.AnyAsync(user => user.Email == email, cancellationToken))
            {
                continue;
            }

            var user = User.Create(email, seedUser.FirstName, seedUser.LastName, seedUser.Role);
            user.SetPasswordHash(passwordService.Hash(user, password));
            await dbContext.Users.AddAsync(user, cancellationToken);
        }

        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
