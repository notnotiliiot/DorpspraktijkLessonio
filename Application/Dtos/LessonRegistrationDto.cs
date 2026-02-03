namespace Application.Dtos;

public record LessonRegistrationDto(
    Guid Id,
    Guid LessonId,
    Guid ClientId,
    DateTime RegisteredAt
);
