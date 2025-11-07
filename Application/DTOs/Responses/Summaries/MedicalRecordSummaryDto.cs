namespace WebApplication3.Application.DTOs.Responses.Summaries;

public class MedicalRecordSummaryDto
{
    public int RecordId { get; set; }
    
    public DateTime DateOfVisit { get; set; }
    
    public string Diagnosis { get; set; } // The primary diagnosis for quick reference
}