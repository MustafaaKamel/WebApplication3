namespace WebApplication3.Domain.Entities;

public class Clinic
{
    public Guid ClinicId { get; set; }

    public string Name { get; set; }
    public string Address { get; set; }
    public string ContactPhone { get; set; }

    public int SubscriptionId { get; set; }
    public Subscription Subscription { get; set; } 

    public ICollection<User> Users { get; set; }
    public ICollection<Patient> Patients { get; set; }
}