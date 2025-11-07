using System.ComponentModel.DataAnnotations;

namespace WebApplication3.Application.DTOs.Requests;
// Used by Doctor upon completing a patient visit
public class MedicalRecordCreateRequestDto
{
    [Required]
    public int PatientId { get; set; }

    // DoctorId is typically taken from the authenticated user, but included here for clarity
    // [Required]
    // public int DoctorId { get; set; }

    [Required]
    public string VisitSummary { get; set; }

    [Required]
    public string Diagnosis { get; set; }
    
    // Allows creating prescriptions alongside the record
    public ICollection<PrescriptionCreateRequestDto> Prescriptions { get; set; } 
}