using WebApplication3.Application.DTOs.Requests;
using WebApplication3.Application.DTOs.Responses;
using WebApplication3.Domain.Entities;

namespace WebApplication3.Application.Converters;

public static class AppointmentConverter
{
    // 1. Request DTO to Entity
    public static Appointment ToEntity(this AppointmentCreateRequestDto dto)
    {
        return new Appointment
        {
            PatientId = dto.PatientId,
            DoctorId = dto.DoctorId,
            AppointmentDate = dto.AppointmentDateTime,
            Notes = dto.Notes,
            Status = "Scheduled" // Default status
        };
    }

    // 2. Entity to Response DTO
    public static AppointmentResponseDto ToResponseDto(this Appointment entity)
    {
        return new AppointmentResponseDto
        {
            AppointmentId = entity.AppointmentId,
            AppointmentDateTime = entity.AppointmentDate,
            Status = entity.Status,
            Notes = entity.Notes,
            // Use the Summary Converters for the nested entities
            Patient = entity.Patient.ToSummaryDto(),
            Doctor = entity.Doctor.ToSummaryDto() 
        };
    }
}