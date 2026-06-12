namespace Shared.Entities;

public class UserEntity : EntityBase // <- UserEntity es para "Cliente"
{
    public string FirstName { get; set; }
    
    public string LastName { get; set; }
    
    public string RFC { get; set; }
    
    public string Email { get; set; }
    
    // hashed password
    public string Password { get; set; } // this will be hashed and then compared.
    
    public bool IsActive { get; set; }
    
    public string Status => IsActive ? "Active" : "Inactive";
    
    // Un ejecutivo puede atender a varios clientes
    public int ExecutiveId { get; set; }
    public ExecutiveEntity Executive { get; set; } 
    
    // no es requerido definir el tipo de cliente inicialmente.
    public int? ClientTypeId { get; set; }
    public ClientTypeEntity ClientType { get; set; }
}
