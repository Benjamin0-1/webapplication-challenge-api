using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using Shared;
using Shared.Entities;
using Shared.Helpers;

namespace Test.Infrastructure;

public class CustomWebApplicationFactory : WebApplicationFactory<Program>
{
    // Must match appsettings.json so the test host validates tokens we generate here.
    private const string JwtSecret   = "dev-only-super-secret-key-do-not-use-in-production-xyz";
    private const string JwtIssuer   = "WebApplicationChallenge";
    private const string JwtAudience = "WebApplicationChallenge";

    private readonly SqliteConnection _connection = new("DataSource=:memory:");

    public CustomWebApplicationFactory() => _connection.Open();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        // Ensure JWT config is always present regardless of appsettings discovery.
        builder.ConfigureAppConfiguration(config =>
            config.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Jwt:Secret"]   = JwtSecret,
                ["Jwt:Issuer"]   = JwtIssuer,
                ["Jwt:Audience"] = JwtAudience
            }));

        builder.ConfigureTestServices(services =>
        {
            var existing = services.SingleOrDefault(
                d => d.ServiceType == typeof(DbContextOptions<DatabaseContext>));
            if (existing is not null)
                services.Remove(existing);

            services.AddDbContext<DatabaseContext>(options =>
                options.UseSqlite(_connection));
        });
    }

    // Generates a JWT directly — bypasses LoginService so tests don't share static
    // JwtService state across parallel factory instances.
    public string GenerateToken(int userId = 1, string email = "ana.martinez@test.com",
                                string firstName = "Ana", string lastName = "Martinez")
    {
        var key   = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(JwtSecret));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: JwtIssuer,
            audience: JwtAudience,
            claims:
            [
                new Claim(JwtRegisteredClaimNames.Sub,        userId.ToString()),
                new Claim(JwtRegisteredClaimNames.Email,      email),
                new Claim(JwtRegisteredClaimNames.GivenName,  firstName),
                new Claim(JwtRegisteredClaimNames.FamilyName, lastName),
            ],
            expires: DateTime.UtcNow.AddHours(1),
            signingCredentials: creds);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    public async Task SeedData()
    {
        using var scope = Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<DatabaseContext>();

        db.Database.EnsureCreated();

        if (await db.ClientTypes.AnyAsync())
            return;

        var now = DateTime.UtcNow;

        db.ClientTypes.AddRange(
            new ClientTypeEntity { Id = 1, Name = "Regular", CreatedAt = now, UpdatedAt = now },
            new ClientTypeEntity { Id = 2, Name = "Premium", CreatedAt = now, UpdatedAt = now }
        );

        db.Executives.Add(new ExecutiveEntity
        {
            Id        = 1,
            FirstName = "Test",
            LastName  = "Executive",
            RFC       = "EXEC900101TE1",
            Email     = "executive@test.com",
            Password  = PasswordHasher.Hash("Admin1234!"),
            CreatedAt = now,
            UpdatedAt = now
        });

        db.Users.AddRange(
            new UserEntity
            {
                Id           = 1,
                FirstName    = "Ana",
                LastName     = "Martinez",
                RFC          = "MAAA950215AB1",
                Email        = "ana.martinez@test.com",
                Password     = PasswordHasher.Hash("Password123!"),
                IsActive     = true,
                ExecutiveId  = 1,
                ClientTypeId = 1,
                CreatedAt    = now,
                UpdatedAt    = now
            },
            new UserEntity
            {
                Id           = 2,
                FirstName    = "Luis",
                LastName     = "Torres",
                RFC          = "TOLU880320LT2",
                Email        = "luis.torres@test.com",
                Password     = PasswordHasher.Hash("Password123!"),
                IsActive     = false,
                ExecutiveId  = 1,
                ClientTypeId = 2,
                CreatedAt    = now,
                UpdatedAt    = now
            }
        );

        await db.SaveChangesAsync();
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (disposing)
            _connection.Dispose();
    }
}
