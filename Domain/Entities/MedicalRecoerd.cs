namespace WebApplication3.Domain.Entities;

public class MedicalRecord
{
    public int RecordId { get; set; }

    public DateTime DateOfVisit { get; set; }
    public string VisitSummary { get; set; }
    public string Diagnosis { get; set; }

    public int PatientId { get; set; }
    public Patient Patient { get; set; }

    public int DoctorId { get; set; }
    public User Doctor { get; set; }

    public ICollection<Prescription> Prescriptions { get; set; }
}