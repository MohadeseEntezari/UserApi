namespace UserApplication.User.Dtos;

public record UserDto
{
    public Guid Id { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Email { get; set; } 
    public DateTime CreatedAt { get; set; }
}