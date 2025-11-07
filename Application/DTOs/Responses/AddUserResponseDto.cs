namespace Application.DTOs.Responses;

public class UserResponseDto
{
    public int UserId { get; set; }

    public string FullName => $"{FirstName} {LastName}";
    public string FirstName { get; set; }
    public string LastName { get; set; }

    public string Username { get; set; }
    public string Role { get; set; }

    public int ClinicId { get; set; }
}