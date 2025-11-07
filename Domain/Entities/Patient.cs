namespace WebApplication3.Domain.Entities;

public class Patient
{
    public int PatientId { get; set; }

    public string FirstName { get; set; }
    public string LastName { get; set; }
    public DateTime DateOfBirth { get; set; }
    public string Gender { get; set; }

    public string Phone { get; set; }
    public string Address { get; set; }

    public int ClinicId { get; set; }
    public Clinic Clinic { get; set; }

    public ICollection<Appointment> Appointments { get; set; }
    public ICollection<MedicalRecord> MedicalRecords { get; set; }
}