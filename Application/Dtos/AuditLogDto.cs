namespace Application.Dtos;

public record AuditLogDto(
    DateTime Date,
    string User,
    string Action,
    string Entity,
    string Status
);
