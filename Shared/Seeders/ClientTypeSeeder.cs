using Microsoft.EntityFrameworkCore;
using Shared.Entities;

namespace Shared.Seeders;

public class ClientTypeSeeder(DatabaseContext context) : ISeeder
{
    public int Order => 1;

    public async Task SeedAsync()
    {
        if (await context.ClientTypes.AnyAsync())
            return;

        var now = DateTime.UtcNow;

        context.ClientTypes.AddRange(
            new ClientTypeEntity { Id = 1, Name = "Regular",   CreatedAt = now, UpdatedAt = now },
            new ClientTypeEntity { Id = 2, Name = "Premium",   CreatedAt = now, UpdatedAt = now },
            new ClientTypeEntity { Id = 3, Name = "Corporate", CreatedAt = now, UpdatedAt = now }
        );

        await context.SaveChangesAsync();
    }
}
