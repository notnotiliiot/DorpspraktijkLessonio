using Application.Abstractions;
using QRCoder;
using System.Text.Json;
using System.Text;

namespace Infrastructure.Services;

public class QrCodeService : IQrCodeService
{
    public byte[] GenerateQrCode(string data)
    {
        using var qrGenerator = new QRCodeGenerator();
        using var qrCodeData = qrGenerator.CreateQrCode(data, QRCodeGenerator.ECCLevel.Q);
        using var qrCode = new PngByteQRCode(qrCodeData);
        return qrCode.GetGraphic(20);
    }

    public string GenerateCheckInToken(Guid registrationId)
    {
        var payload = new
        {
            RegistrationId = registrationId,
            ExpiresAt = DateTime.UtcNow.AddHours(2)
        };
        return Convert.ToBase64String(Encoding.UTF8.GetBytes(JsonSerializer.Serialize(payload)));
    }

    public Task<bool> ValidateCheckInTokenAsync(string token)
    {
        try
        {
            var json = Encoding.UTF8.GetString(Convert.FromBase64String(token));
            var payload = JsonSerializer.Deserialize<CheckInPayload>(json);
            if (payload == null || payload.ExpiresAt < DateTime.UtcNow)
                return Task.FromResult(false);
            return Task.FromResult(true);
        }
        catch
        {
            return Task.FromResult(false);
        }
    }

    private class CheckInPayload
    {
        public Guid RegistrationId { get; set; }
        public DateTime ExpiresAt { get; set; }
    }
}
