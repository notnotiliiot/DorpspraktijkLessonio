using Application.Dtos;

namespace Application.Services.Lessons;

public interface ILessonRegistrationService
{
    Task RegisterForLessonAsync(Guid clientId, Guid lessonId, Guid membershipCardId);
    Task ConfirmAttendanceAsync(Guid registrationId, Guid trainerId);
    Task ConfirmMultipleAttendancesAsync(IEnumerable<Guid> registrationIds, Guid trainerId);
    Task MarkNoShowAsync(Guid registrationId);
    Task CancelRegistrationAsync(Guid registrationId, Guid clientId);
    Task<IReadOnlyCollection<LessonRegistrationDto>> GetLessonRegistrationsAsync(Guid lessonId);
    Task<IReadOnlyCollection<LessonRegistrationDto>> GetRegistrationsByClientAsync(Guid clientId);
}
