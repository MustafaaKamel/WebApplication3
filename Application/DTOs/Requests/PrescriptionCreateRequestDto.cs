using System.ComponentModel.DataAnnotations;

namespace WebApplication3.Application.DTOs.Requests;

// Used by Doctor within the Medical Record creation flow
public class PrescriptionCreateRequestDto
{
    [Required]
    public string MedicationName { get; set; }

    [Required]
    public string Dosage { get; set; } // e.g., "500 mg"
    
    [Required]
    public string Frequency { get; set; } // e.g., "Twice Daily (BID)"

    [Required]
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }

    // Note: The MedicalRecordId foreign key is set by the API when saving the parent record.
}