using Application.Abstractions;
using Application.Dtos;
using Application.Exceptions;
using DorpspraktijkLessonio.Domain.Enums;
using Application.Services.MembershipCards;

namespace Application.Services.Lessons;

public class LessonRegistrationService : ILessonRegistrationService
{
    private readonly ILessonRegistrationRepository _registrationRepository;
    private readonly ILessonRepository _lessonRepository;
    private readonly ICreditTransactionService _creditService;
    private readonly IMembershipCardService _membershipCardService;
    private readonly IEmailService _emailService;

    public LessonRegistrationService(
        ILessonRegistrationRepository registrationRepository,
        ILessonRepository lessonRepository,
        ICreditTransactionService creditService,
        IMembershipCardService membershipCardService,
        IEmailService emailService)
    {
        _registrationRepository = registrationRepository;
        _lessonRepository = lessonRepository;
        _creditService = creditService;
        _membershipCardService = membershipCardService;
        _emailService = emailService;
    }

    public async Task ConfirmMultipleAttendancesAsync(IEnumerable<Guid> registrationIds, Guid trainerId)
    {
        foreach (var id in registrationIds)
        {
            await ConfirmAttendanceAsync(id, trainerId);
        }
    }

    public async Task RegisterForLessonAsync(Guid clientId, Guid lessonId, Guid membershipCardId)
    {
        // 1. Validate lesson exists and is open
        var lesson = await _lessonRepository.GetByIdAsync(lessonId)
            ?? throw new NotFoundException("Lesson not found");

        if (lesson.Status != LessonStatus.Open)
            throw new BusinessRuleException("Lesson is not open for registration");

        // 2. Check if lesson is full
        var registrations = await _registrationRepository.GetByLessonIdAsync(lessonId);
        if (registrations.Count >= lesson.MaxParticipants)
            throw new BusinessRuleException("Lesson is full");

        // 3. Check if already registered
        if (registrations.Any(r => r.ClientId == clientId && r.Status == RegistrationStatus.Registered))
            throw new BusinessRuleException("Already registered for this lesson");

        // 4. Check credit balance
        var balance = await _creditService.GetClientBalanceAsync(clientId);
        if (balance < lesson.PriceInCredits)
            throw new BusinessRuleException("Insufficient credits");

        // 5. Use credit from membership card
        await _membershipCardService.UseCreditAsync(membershipCardId);

        // 6. Create registration
        var registration = new LessonRegistrationDto(
            Guid.NewGuid(),
            lessonId,
            clientId,
            membershipCardId,
            DateTime.UtcNow,
            RegistrationStatus.Registered,
            null,
            null,
            lesson.PriceInCredits
        );

        await _registrationRepository.AddAsync(registration);
        // 7. Reserve credits
        await _creditService.CreateReservationAsync(clientId, registration.Id, lesson.PriceInCredits);
        // 8. Send registration confirmation email
        await _emailService.SendRegistrationConfirmationAsync(
            email: await _lessonRepository.GetClientEmailAsync(clientId),
            lessonTitle: lesson.Title);
    }

    public async Task ConfirmAttendanceAsync(Guid registrationId, Guid trainerId)
    {
        var registration = await _registrationRepository.GetByIdAsync(registrationId)
            ?? throw new NotFoundException("Registration not found");

        if (registration.Status != RegistrationStatus.Registered)
            throw new BusinessRuleException("Registration cannot be confirmed");

        // Update registration
        var updatedRegistration = registration with
        {
            Status = RegistrationStatus.Confirmed,
            AttendanceConfirmedAt = DateTime.UtcNow,
            ConfirmedByTrainerId = trainerId
        };

        await _registrationRepository.UpdateAsync(updatedRegistration);

        // Convert reservation to deduction
        await _creditService.ConvertReservationToDeductionAsync(registrationId);
    }

    public async Task MarkNoShowAsync(Guid registrationId)
    {
        var registration = await _registrationRepository.GetByIdAsync(registrationId)
            ?? throw new NotFoundException("Registration not found");

        if (registration.Status != RegistrationStatus.Registered)
            throw new BusinessRuleException("Registration cannot be marked as no-show");

        // Release reserved credits
        await _creditService.CancelReservationAsync(registrationId);

        var updated = registration with { Status = RegistrationStatus.NoShow };
        await _registrationRepository.UpdateAsync(updated);
    }

    public async Task CancelRegistrationAsync(Guid registrationId, Guid clientId)
    {
        var registration = await _registrationRepository.GetByIdAsync(registrationId)
            ?? throw new NotFoundException("Registration not found");

        if (registration.ClientId != clientId)
            throw new BusinessRuleException("You can only cancel your own registration");

        var lesson = await _lessonRepository.GetByIdAsync(registration.LessonId)
            ?? throw new NotFoundException("Lesson not found");

        var hoursUntilLesson = (lesson.StartTime - DateTime.UtcNow).TotalHours;
        if (hoursUntilLesson < lesson.CancellationDeadlineHours)
            throw new BusinessRuleException($"Cannot cancel within {lesson.CancellationDeadlineHours} hours of the lesson");

        var updated = registration with { Status = RegistrationStatus.Cancelled };
        await _registrationRepository.UpdateAsync(updated);

        // Release reserved credits
        await _creditService.CancelReservationAsync(registrationId);
    }

    public Task<IReadOnlyCollection<LessonRegistrationDto>> GetLessonRegistrationsAsync(Guid lessonId)
        => _registrationRepository.GetByLessonIdAsync(lessonId);

    public async Task<IReadOnlyCollection<LessonRegistrationDto>> GetRegistrationsByClientAsync(Guid clientId)
    {
        // Assuming repository has GetAllAsync, filter by clientId
        var all = await _registrationRepository.GetAllAsync();
        return all.Where(r => r.ClientId == clientId).ToList();
    }
}
