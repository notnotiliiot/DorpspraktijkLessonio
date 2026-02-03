namespace Application.Dtos;

public record LessonDto(
    Guid Id,
    string Title,
    DateTime StartTime,
    int MaxParticipants,
    Guid TrainerId
);
