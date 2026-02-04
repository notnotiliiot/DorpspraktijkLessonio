using DorpspraktijkLessonio.Domain.Enums;

namespace Application.Dtos;

public record CreditTransactionDto(
    Guid Id,
    Guid ClientId,
    int Amount,
    TransactionType Type,
    string Description,
    DateTime CreatedAt,
    Guid? RelatedLessonRegistrationId,
    string? PaymentReference
);
