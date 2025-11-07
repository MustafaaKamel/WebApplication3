using Application.DTOs.Responses;
using WebApplication3.Application.Converters;
using WebApplication3.Application.DTOs.Requests;

public interface IUserService
{
    Task<UserResponseDto> AddUser(UserRegistrationRequestDto requestDto);
}

internal sealed class UserService : IUserService
{
    private readonly IUserRepository _userRepository;

    public UserService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<UserResponseDto> AddUser(UserRegistrationRequestDto requestDto)
    {
        try
        {
            if (!requestDto.IsValid())
            {
                return UserErrors.InvalidRequest();
            }

            var userEntity = requestDto.ToEntity();

            await _userRepository.AddUserAsync(userEntity);

            var response = requestDto.ToAddUserResponse();

            return response;
        }
        catch (Exception ex)
        {
            throw new ArgumentException("Unexpected Error!");
        }
    }
}


public static class UserErrors
{
    public static UserResponseDto InvalidRequest()
    {
        return new UserResponseDto();
    }
}