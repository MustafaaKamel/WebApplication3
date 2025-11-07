namespace WebApplication3.Domain.Entities;

public class Subscription
{
    public Guid SubscriptionId { get; set; }

    public string PlanName { get; set; }
    public decimal Price { get; set; }
    public int DurationInDays { get; set; }
    public string FeaturesDescription { get; set; }

    public ICollection<Clinic> Clinics { get; set; }
}