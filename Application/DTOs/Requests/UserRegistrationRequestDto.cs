using System.ComponentModel.DataAnnotations;

namespace WebApplication3.Application.DTOs.Requests;

public class UserRegistrationRequestDto
{
    [Required] [EmailAddress] public string Username { get; set; }

    [Required] [MinLength(8)] public string Password { get; set; }

    [Required] public string FirstName { get; set; }

    [Required] public string LastName { get; set; }

    [Required] public string Role { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public int ClinicId { get; set; }

    public bool IsValid()
    {
        if (string.IsNullOrEmpty(Username) || string.IsNullOrEmpty(Password) ||
            string.IsNullOrEmpty(FirstName) || string.IsNullOrEmpty(LastName) ||
            string.IsNullOrEmpty(Role))
        {
            return false;
        }

        return true;
    }
}