using WebApplication3.Application.DTOs.Responses.Summaries;

namespace WebApplication3.Application.DTOs.Responses;

public class MedicalRecordResponseDto
{
    public int RecordId { get; set; }

    public DateTime DateOfVisit { get; set; }

    public string VisitSummary { get; set; }

    public string Diagnosis { get; set; }

    public UserSummaryDto Doctor { get; set; }

    public ICollection<PrescriptionResponseDto> Prescriptions { get; set; }
}