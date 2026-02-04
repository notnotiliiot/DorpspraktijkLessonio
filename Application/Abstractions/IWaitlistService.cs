using Application.Dtos;

namespace Application.Abstractions;

public interface IWaitlistService
{
    Task AddToWaitlistAsync(Guid clientId, Guid lessonId);
    Task RemoveFromWaitlistAsync(Guid waitlistId);
    Task NotifyWaitlistAsync(Guid lessonId);
}
