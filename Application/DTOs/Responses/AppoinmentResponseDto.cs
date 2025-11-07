using WebApplication3.Application.DTOs.Responses.Summaries;

namespace WebApplication3.Application.DTOs.Responses;

// Used to return appointment details
public class AppointmentResponseDto
{
    public int AppointmentId { get; set; }

    public DateTime AppointmentDateTime { get; set; }

    public string Status { get; set; } // e.g., "Scheduled", "Completed", "Cancelled"

    // Nested DTOs for displaying linked information
    public PatientSummaryDto Patient { get; set; } 
    public UserSummaryDto Doctor { get; set; } 

    public string Notes { get; set; }
}