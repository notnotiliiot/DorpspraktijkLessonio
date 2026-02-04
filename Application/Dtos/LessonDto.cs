using DorpspraktijkLessonio.Domain.Enums;

namespace Application.Dtos;

public record LessonDto(
    Guid Id,
    string Title,
    string? Description,
    DateTime StartTime,
    DateTime EndTime,
    int PriceInCredits,
    int MaxParticipants,
    LessonStatus Status,
    Guid TrainerId,
    int CancellationDeadlineHours
);
