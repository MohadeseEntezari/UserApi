using System.ComponentModel.DataAnnotations;

namespace UserApplication.User.Dtos;

public record CreateUserDto
{
    [Required]
    public string FirstName { get; set; }
    [Required]
    public string LastName { get; set; }

    [Required, EmailAddress]
    public string Email { get; set; } 
}
