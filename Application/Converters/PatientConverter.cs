using WebApplication3.Application.DTOs.Requests;
using WebApplication3.Application.DTOs.Responses;
using WebApplication3.Application.DTOs.Responses.Summaries;
using WebApplication3.Domain.Entities;

namespace WebApplication3.Application.Converters;
public static class PatientConverter
{
    // 1. Request DTO to Entity
    public static Patient ToEntity(this PatientCreateRequestDto dto)
    {
        return new Patient
        {
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            DateOfBirth = dto.DateOfBirth,
            Gender = dto.Gender,
            Phone = dto.Phone
            // ClinicId is set by the service layer.
        };
    }

    // 2. Entity to Response DTO (includes nested summary DTOs for related entities)
    public static PatientResponseDto ToResponseDto(this Patient entity)
    {
        return new PatientResponseDto
        {
            PatientId = entity.PatientId,
            FirstName = entity.FirstName,
            LastName = entity.LastName,
            DateOfBirth = entity.DateOfBirth,
            Gender = entity.Gender,
            Phone = entity.Phone,
            // Convert the collection of Medical Records to a list of Summary DTOs
            RecentRecords = entity.MedicalRecords?.Select(r => r.ToSummaryDto()).ToList() 
        };
    }

    // 3. Entity to Summary DTO
    public static PatientSummaryDto ToSummaryDto(this Patient entity)
    {
        return new PatientSummaryDto
        {
            PatientId = entity.PatientId,
            FullName = $"{entity.FirstName} {entity.LastName}",
            DateOfBirth = entity.DateOfBirth
        };
    }
}