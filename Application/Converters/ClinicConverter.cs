using WebApplication3.Application.DTOs.Requests;
using WebApplication3.Application.DTOs.Responses;
using WebApplication3.Domain.Entities;

namespace WebApplication3.Application.Converters;

public static class ClinicConverter
{
    public static Clinic ToEntity(this ClinicCreateRequestDto dto)
    {
        return new Clinic
        {
            Name = dto.Name,
            Address = dto.Address,
            ContactPhone = dto.ContactPhone,
            SubscriptionId = dto.SubscriptionId,
        };
    }

    public static ClinicResponseDto ToResponseDto(this Clinic entity)
    {
        return new ClinicResponseDto
        {
            ClinicId = entity.ClinicId,
            Name = entity.Name,
            Address = entity.Address,
            ContactPhone = entity.ContactPhone,
            Subscription = entity.Subscription?.ToResponseDto(), 
            CreatedDate = DateTime.Now
        };
    }
}