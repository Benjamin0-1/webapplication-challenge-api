namespace Shared.Entities;

public class ExecutiveEntity : EntityBase // <- para "Ejecutivo"
{
    public string FirstName { get; set; }
    
    public string LastName { get; set; }
    
    public string RFC { get; set; }
    
    public string Email { get; set; }
    
    public string Password { get; set; }
    
    public ICollection<UserEntity> Clients { get; set; }
}
