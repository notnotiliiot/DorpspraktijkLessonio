namespace Application.Dtos;

public record MembershipCardDto(
    Guid Id,
    Guid ClientId,
    string Name,
    int TotalCredits,
    int RemainingCredits,
    DateTime PurchasedAt,
    DateTime? ExpiresAt
);
