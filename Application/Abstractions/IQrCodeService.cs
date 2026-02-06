namespace Application.Abstractions;

public interface IQrCodeService
{
    byte[] GenerateQrCode(string data);
    string GenerateCheckInToken(Guid registrationId);
    Task<bool> ValidateCheckInTokenAsync(string token);
}
