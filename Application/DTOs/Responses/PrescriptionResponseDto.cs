namespace WebApplication3.Application.DTOs.Responses;
// Used to display a detailed list of medications
public class PrescriptionResponseDto
{
    public int PrescriptionId { get; set; }

    public string MedicationName { get; set; }
    public string Dosage { get; set; }
    public string Frequency { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }

    public int MedicalRecordId { get; set; }
}