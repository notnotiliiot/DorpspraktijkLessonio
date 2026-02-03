using Application.Dtos;

namespace Application.Abstractions;

public interface ILessonRegistrationRepository
{
    Task<bool> ExistsAsync(Guid lessonId, Guid clientId);
    Task AddAsync(LessonRegistrationDto registration);
    Task<int> CountByLessonAsync(Guid lessonId);
}
