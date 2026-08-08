namespace TeamManagerAPI.dtos;

public class CreateProjectDto
{
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
}