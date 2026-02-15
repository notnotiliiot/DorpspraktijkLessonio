using Application.Dtos;

namespace Application.Services.Auth;

public class AuthService : IAuthService
{
    public Task<bool> LoginAsync(LoginDto dto)
    {
        // TODO: Replace with real authentication logic
        return Task.FromResult(dto.Email == "user@example.com" && dto.Password == "password");
    }
}
