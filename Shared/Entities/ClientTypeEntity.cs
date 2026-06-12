namespace Shared.Entities;

public class ClientTypeEntity : EntityBase
{
    public string Name { get; set; } // "Premium", "Regular", "Corporate", etc.

    public ICollection<UserEntity> Clients { get; set; }
}
