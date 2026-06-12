namespace Shared.Seeders;

public interface ISeeder
{
    int Order { get; }
    Task SeedAsync();
}
