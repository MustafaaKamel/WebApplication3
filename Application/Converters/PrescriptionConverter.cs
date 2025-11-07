using WebApplication3.Application.DTOs.Requests;
using WebApplication3.Application.DTOs.Responses;
using WebApplication3.Domain.Entities;

namespace WebApplication3.Application.Converters;

public static class PrescriptionConverter
{
    public static Prescription ToEntity(this PrescriptionCreateRequestDto dto)
    {
        return new Prescription
        {
            MedicationName = dto.MedicationName,
            Dosage = dto.Dosage,
            Frequency = dto.Frequency,
            StartDate = dto.StartDate,
            EndDate = dto.EndDate
            // MedicalRecordId is set by the service layer when saving the parent record.
        };
    }

    public static PrescriptionResponseDto ToResponseDto(this Prescription entity)
    {
        return new PrescriptionResponseDto
        {
            PrescriptionId = entity.PrescriptionId,
            MedicationName = entity.MedicationName,
            Dosage = entity.Dosage,
            Frequency = entity.Frequency,
            StartDate = entity.StartDate,
            EndDate = entity.EndDate,
            MedicalRecordId = entity.MedicalRecordId
        };
    }
}