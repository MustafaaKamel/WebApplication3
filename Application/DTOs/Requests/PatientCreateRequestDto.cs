using System.ComponentModel.DataAnnotations;

namespace WebApplication3.Application.DTOs.Requests;
public class PatientCreateRequestDto
{
    [Required]
    public string FirstName { get; set; }

    [Required]
    public string LastName { get; set; }

    [Required]
    [DataType(DataType.Date)]
    public DateTime DateOfBirth { get; set; }

    public string Gender { get; set; }

    [Required]
    [Phone]
    public string Phone { get; set; }
}