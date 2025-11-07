using WebApplication3.Application.DTOs.Responses.Summaries;

namespace WebApplication3.Application.DTOs.Responses;

public class PatientResponseDto
{
    public int PatientId { get; set; }

    public string FullName => $"{FirstName} {LastName}";
    public string FirstName { get; set; }
    public string LastName { get; set; }

    public int Age => DateTime.Today.Year - DateOfBirth.Year;
    public DateTime DateOfBirth { get; set; }

    public string Gender { get; set; }
    public string Phone { get; set; }

    public ICollection<MedicalRecordSummaryDto> RecentRecords { get; set; }
}