using Application.DTOs.Responses;
using Microsoft.Extensions.DependencyInjection;
using WebApplication3.Application.DTOs.Requests;
using WebApplication3.Application.DTOs.Responses;
using WebApplication3.Application.DTOs.Responses.Summaries;
using WebApplication3.Domain.Entities;

namespace WebApplication3.Application.Converters;

// public static class UserConverter
// {
//     public static User ToUserEntity(this UserRegistrationRequestDto requestDto)
//     {
//         return new User
//         {
//             
//         };
//     }
//
//     public static UserResponseDto ToAddUserResponse(this UserResponseDto responseDto, DateTime createdAt)
//     {
//         return new UserResponseDto
//         {
//             UserId = responseDto.UserId,
//             FirstName = responseDto.FirstName,
//             LastName = responseDto.LastName,
//             Username = responseDto.Username,
//             Role = responseDto.Role,
//             ClinicId = responseDto.ClinicId
//         };
//     }
//     
//     public static IServiceCollection AddUserService(this IServiceCollection services)
//     {
//         services.AddScoped<IUserService, UserService>();
//         
//         return services;
//     }
//     
//     
// }

public static class UserConverter
{
    public static User ToEntity(this UserRegistrationRequestDto dto)
    {
        return new User
        {
            Username = dto.Username,
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            Role = dto.Role,
            CreatedAt = dto.CreatedAt,
            ClinicId = dto.ClinicId,
            Password = dto.Password,
        };
    }

    public static UserResponseDto ToAddUserResponse(this UserRegistrationRequestDto requestDto)
    {
        return new UserResponseDto
        {
            Username = requestDto.Username,
            FirstName = requestDto.FirstName,
            LastName = requestDto.LastName,
            Role = requestDto.Role,
            ClinicId = requestDto.ClinicId,
        };
    }

    public static UserSummaryDto ToSummaryDto(this User entity)
    {
        return new UserSummaryDto
        {
            UserId = entity.UserId,
            FullName = $"{entity.FirstName} {entity.LastName}",
            Role = entity.Role
        };
    }
    
    public static IServiceCollection AddUserService(this IServiceCollection services)
    {
        services.AddScoped<IUserService, UserService>();

        return services;
    }
}