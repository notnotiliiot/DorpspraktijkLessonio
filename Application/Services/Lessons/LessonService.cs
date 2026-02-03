using Application.Abstractions;
using Application.Dtos;
using Application.Exceptions;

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

        var currentCount =
            await _registrationRepository.CountByLessonAsync(lessonId);

        if (currentCount >= lesson.MaxParticipants)
            throw new BusinessRuleException("Lesson is fully booked.");

        var registration = new LessonRegistrationDto(
            Guid.NewGuid(),
            lessonId,
            clientId,
            DateTime.UtcNow
        );

        await _registrationRepository.AddAsync(registration);
    }
}
