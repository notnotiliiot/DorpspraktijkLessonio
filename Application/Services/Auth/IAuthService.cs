using Application.Dtos;

namespace Application.Services.Auth;

public interface IAuthService
{
    Task<bool> LoginAsync(LoginDto dto);
}
