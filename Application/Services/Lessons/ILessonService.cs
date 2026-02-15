using Application.Dtos;

namespace Application.Services.Lessons;

public interface ILessonService
{
    // Queries
    Task<IReadOnlyCollection<LessonDto>> GetAllLessonsAsync();
    Task<LessonDto?> GetLessonByIdAsync(Guid lessonId);

    // Commands
    Task RegisterClientAsync(Guid lessonId, Guid clientId);
    Task<Guid> CreateLessonAsync(LessonDto lesson);
    Task UpdateLessonAsync(LessonDto lesson);
}
