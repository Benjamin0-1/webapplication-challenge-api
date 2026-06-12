using Microsoft.EntityFrameworkCore;
using Shared.Entities;
using Shared.Enums;
using Shared.Helpers;

namespace Shared.Seeders;

public class UserSeeder(DatabaseContext context) : ISeeder
{
    public int Order => 3;

    public async Task SeedAsync()
    {
        if (await context.Users.AnyAsync())
            return;

        var now = DateTime.UtcNow;

        context.Users.AddRange(
            new UserEntity
            {
                Id           = 1,
                FirstName    = "Ana",
                LastName     = "Martinez",
                RFC          = "MAAA950215AB2",
                Email        = "ana.martinez@correo.com",
                Password     = PasswordHasher.Hash("Password123!"),
                IsActive     = true,
                ExecutiveId  = (int)UserRole.Executive,
                ClientTypeId = 1,
                CreatedAt    = now,
                UpdatedAt    = now
            },
            new UserEntity
            {
                Id           = 2,
                FirstName    = "Luis",
                LastName     = "Torres",
                RFC          = "TOLU880320CD3",
                Email        = "luis.torres@correo.com",
                Password     = PasswordHasher.Hash("Password123!"),
                IsActive     = true,
                ExecutiveId  = (int)UserRole.Executive,
                ClientTypeId = 2,
                CreatedAt    = now,
                UpdatedAt    = now
            },
            new UserEntity
            {
                Id           = 3,
                FirstName    = "Elena",
                LastName     = "Rios",
                RFC          = "RIOE920710EF4",
                Email        = "elena.rios@correo.com",
                Password     = PasswordHasher.Hash("Password123!"),
                IsActive     = true,
                ExecutiveId  = (int)UserRole.Executive,
                ClientTypeId = 3,
                CreatedAt    = now,
                UpdatedAt    = now
            }
        );

        await context.SaveChangesAsync();
    }
}
