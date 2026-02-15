using Application.Dtos;

namespace Application.Services.Auth;

public class AuthService : IAuthService
{
    public Task<bool> LoginAsync(LoginDto dto)
    {
        // TODO: Replace with real authentication logic
        return Task.FromResult(dto.Email == "user@example.com" && dto.Password == "password");
    }

    public Task<ProfileDto?> GetProfileAsync(string email)
    {
        // TODO: Replace with real profile lookup
        if (email == "jan@example.com")
        {
            return Task.FromResult<ProfileDto?>(new ProfileDto(
                "Jan De Vries",
                "jan@example.com",
                "+32 470 00 00 00",
                "Customer"
            ));
        }
        return Task.FromResult<ProfileDto?>(null);
    }

    public Task UpdateProfileAsync(ProfileDto profile)
    {
        // TODO: Replace with real update logic
        return Task.CompletedTask;
    }
}
