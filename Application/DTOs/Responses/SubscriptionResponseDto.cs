namespace WebApplication3.Application.DTOs.Responses;

public class SubscriptionResponseDto
{
    public Guid SubscriptionId { get; set; } // Using Guid as recommended for PK

    public string PlanName { get; set; }

    public decimal Price { get; set; }

    public int DurationInDays { get; set; }

    public string FeaturesDescription { get; set; }
}