using System.ComponentModel.DataAnnotations;

namespace WebApplication3.Application.DTOs.Requests;

public class AppointmentCreateRequestDto
{
    [Required] public int PatientId { get; set; } // The patient who needs the appointment

    [Required] public int DoctorId { get; set; } // The Doctor assigned to the appointment

    [Required]
    // DateTime should include date and time (e.g., 2026-01-20T14:30:00)
    public DateTime AppointmentDateTime { get; set; }

    public string Notes { get; set; } // Any specific instructions or reason for visit
}