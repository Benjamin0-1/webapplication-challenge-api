using Microsoft.EntityFrameworkCore;
using Shared.Entities;
using Shared.Enums;
using Shared.Helpers;

namespace Shared.Seeders;

public class ExecutiveSeeder(DatabaseContext context) : ISeeder
{
    public int Order => 2;

    public async Task SeedAsync()
    {
        if (await context.Executives.AnyAsync())
            return;

        var now = DateTime.UtcNow;

        context.Executives.Add(new ExecutiveEntity
        {
            Id        = (int)UserRole.Executive,
            FirstName = "Carlos",
            LastName  = "Reyes",
            RFC       = "RECC900101XY1",
            Email     = "carlos.reyes@empresa.com",
            Password  = PasswordHasher.Hash("Admin1234!"),
            CreatedAt = now,
            UpdatedAt = now
        });

        await context.SaveChangesAsync();
    }
}
