using System.ComponentModel.DataAnnotations;

namespace WebApplication3.Application.DTOs.Requests;

public class SubscriptionCreateRequestDto
{
    [Required]
    public string PlanName { get; set; } // e.g., "Standard Clinic Plan"

    [Required]
    [DataType(DataType.Currency)]
    public decimal Price { get; set; }

    [Required]
    public int DurationInDays { get; set; } // e.g., 365 for annual

    public string FeaturesDescription { get; set; } // e.g., "Up to 10 Users"
}