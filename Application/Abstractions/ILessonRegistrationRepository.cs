using Application.Dtos;

namespace Application.Abstractions;


public interface ILessonRegistrationRepository
{
    Task<bool> ExistsAsync(Guid lessonId, Guid clientId);
    Task AddAsync(LessonRegistrationDto registration);
    Task<int> CountByLessonAsync(Guid lessonId);
    Task<IReadOnlyCollection<LessonRegistrationDto>> GetByLessonIdAsync(Guid lessonId);
    Task<IReadOnlyCollection<LessonRegistrationDto>> GetAllAsync();
    Task<LessonRegistrationDto?> GetByIdAsync(Guid registrationId);
    Task UpdateAsync(LessonRegistrationDto registration);
}
