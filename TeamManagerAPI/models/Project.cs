namespace TeamManagerAPI.Models;

public class Project
{
    public int Id { get; set; }
    
    public string Name { get; set; } = null!;
    
    public string? Description { get; set; }

    public string CreatedById { get; set; } = null!;
}