namespace WebApplication3.Application.DTOs.Responses;

public class ClinicResponseDto
{
    public Guid ClinicId { get; set; }

    public string Name { get; set; }
    public string Address { get; set; }
    public string ContactPhone { get; set; }

    public SubscriptionResponseDto Subscription { get; set; }

    public DateTime CreatedDate { get; set; } // Useful for audit
}