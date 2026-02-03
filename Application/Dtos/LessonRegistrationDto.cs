using DorpspraktijkLessonio.Domain.Enums;

namespace Application.Dtos;

public record LessonRegistrationDto(
    Guid Id,
    Guid LessonId,
    Guid ClientId,
    Guid MembershipCardId,
    DateTime RegisteredAt,
    RegistrationStatus Status,
    DateTime? AttendanceConfirmedAt,
    Guid? ConfirmedByTrainerId,
    int CreditsReserved
);
