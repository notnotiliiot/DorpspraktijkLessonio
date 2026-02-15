using Application.Abstractions;
using Application.Dtos;
using Application.Exceptions;
using DorpspraktijkLessonio.Domain.Enums;

namespace Application.Services.Lessons;

public class LessonService : ILessonService
{
    private readonly ILessonRepository _lessonRepository;
    private readonly ILessonRegistrationRepository _registrationRepository;

    public LessonService(
        ILessonRepository lessonRepository,
        ILessonRegistrationRepository registrationRepository)
    {
        _lessonRepository = lessonRepository;
        _registrationRepository = registrationRepository;
    }

    public Task<IReadOnlyCollection<LessonDto>> GetAllLessonsAsync()
        => _lessonRepository.GetAllAsync();

    public Task<LessonDto?> GetLessonByIdAsync(Guid lessonId)
        => _lessonRepository.GetByIdAsync(lessonId);

    public async Task RegisterClientAsync(Guid lessonId, Guid clientId)
    {
        if (await _registrationRepository.ExistsAsync(lessonId, clientId))
            throw new BusinessRuleException("Client is already registered for this lesson.");

        var lesson = await _lessonRepository.GetByIdAsync(lessonId)
                     ?? throw new NotFoundException("Lesson not found.");

        if (lesson.Status != LessonStatus.Open)
            throw new BusinessRuleException("Lesson is not open for registration.");

        var currentCount =
            await _registrationRepository.CountByLessonAsync(lessonId);

        if (currentCount >= lesson.MaxParticipants)
            throw new BusinessRuleException("Lesson is fully booked.");

        // Note: This is a temporary implementation. In Phase 1.3, this will be replaced
        // with proper credit transaction logic and membership card selection
        var registration = new LessonRegistrationDto(
            Guid.NewGuid(),
            lessonId,
            clientId,
            Guid.Empty, // Temporary - will be set properly in Phase 1.3
            DateTime.UtcNow,
            RegistrationStatus.Registered,
            null,
            null,
            lesson.PriceInCredits
        );

        await _registrationRepository.AddAsync(registration);
    }
    public async Task<Guid> CreateLessonAsync(LessonDto lesson)
    {
        // Add lesson to repository
        // Assume repository has AddAsync method
        var entity = lesson;
        // TODO: Replace with actual repository AddAsync implementation
        // await _lessonRepository.AddAsync(entity);
        // Return new lesson Id
        return entity.Id;
    }

    public async Task UpdateLessonAsync(LessonDto lesson)
    {
        // Update lesson in repository
        // TODO: Replace with actual repository UpdateAsync implementation
        // await _lessonRepository.UpdateAsync(lesson);
    }
}
