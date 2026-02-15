using Application.Dtos;

namespace Application.Services.Auth;

public interface IAuthService
{
    Task<bool> LoginAsync(LoginDto dto);
    Task<ProfileDto?> GetProfileAsync(string email);
    Task UpdateProfileAsync(ProfileDto profile);
}
