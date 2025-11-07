namespace WebApplication3.Application.DTOs.Responses.Summaries;

public class PatientSummaryDto
{
    public int PatientId { get; set; }
    
    public string FullName { get; set; }
    
    public DateTime DateOfBirth { get; set; }
}