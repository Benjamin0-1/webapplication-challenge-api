namespace Api.Dtos;

public class ClientDto
{
    public int Id { get; set; }
    
    public string FirstName { get; set; }
    
    public string LastName { get; set; }
    
    public string Email { get; set; }
    
    public string RFC  { get; set; }
    
    public bool IsActive { get; set; }
    
    public int ExecutiveId { get; set; }
    
    public int ClientTypeId { get; set; }
    
    public DateTime CreatedAt { get; set; }
}
