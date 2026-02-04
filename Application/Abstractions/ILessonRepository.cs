using Application.Dtos;

namespace Application.Abstractions;


public interface ILessonRepository
{
    Task<IReadOnlyCollection<LessonDto>> GetAllAsync();
    Task<LessonDto?> GetByIdAsync(Guid lessonId);
    Task<string?> GetClientEmailAsync(Guid clientId);
}