namespace WebApplication3.Domain.Entities;

public class User
{
    public int UserId { get; set; }

    public string Username { get; set; }
    public string Password { get; set; }

    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Role { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public int ClinicId { get; set; }
    public Clinic Clinic { get; set; }

    public ICollection<Appointment> ScheduledAppointments { get; set; }
    public ICollection<MedicalRecord> ManagedRecords { get; set; }
}