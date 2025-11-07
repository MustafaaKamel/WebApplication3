using WebApplication3.Application.DTOs.Requests;
using WebApplication3.Application.DTOs.Responses;
using WebApplication3.Domain.Entities;

namespace WebApplication3.Application.Converters;

public static class SubscriptionConverter
{
    // 1. Request DTO to Entity
    public static Subscription ToEntity(this SubscriptionCreateRequestDto dto)
    {
        return new Subscription
        {
            PlanName = dto.PlanName,
            Price = dto.Price,
            DurationInDays = dto.DurationInDays,
            FeaturesDescription = dto.FeaturesDescription
        };
    }

    public static SubscriptionResponseDto ToResponseDto(this Subscription entity)
    {
        return new SubscriptionResponseDto
        {
            SubscriptionId = entity.SubscriptionId,
            PlanName = entity.PlanName,
            Price = entity.Price,
            DurationInDays = entity.DurationInDays,
            FeaturesDescription = entity.FeaturesDescription
        };
    }
}