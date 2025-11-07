using WebApplication3.Application.DTOs.Requests;
using WebApplication3.Application.DTOs.Responses;
using WebApplication3.Application.DTOs.Responses.Summaries;
using WebApplication3.Domain.Entities;

namespace WebApplication3.Application.Converters;

public static class MedicalRecordConverter
{
    // 1. Request DTO to Entity
    public static MedicalRecord ToEntity(this MedicalRecordCreateRequestDto dto)
    {
        return new MedicalRecord
        {
            PatientId = dto.PatientId,
            VisitSummary = dto.VisitSummary,
            Diagnosis = dto.Diagnosis,
            DateOfVisit = DateTime.Today
        };
    }

    public static MedicalRecordResponseDto ToResponseDto(this MedicalRecord entity)
    {
        return new MedicalRecordResponseDto
        {
            RecordId = entity.RecordId,
            DateOfVisit = entity.DateOfVisit,
            VisitSummary = entity.VisitSummary,
            Diagnosis = entity.Diagnosis,
            // Map related entities
            Doctor = entity.Doctor.ToSummaryDto(),
            Prescriptions = entity.Prescriptions?.Select(p => p.ToResponseDto()).ToList()
        };
    }

    public static MedicalRecordSummaryDto ToSummaryDto(this MedicalRecord entity)
    {
        return new MedicalRecordSummaryDto
        {
            RecordId = entity.RecordId,
            DateOfVisit = entity.DateOfVisit,
            Diagnosis = entity.Diagnosis
        };
    }
}