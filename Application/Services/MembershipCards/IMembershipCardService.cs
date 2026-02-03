namespace Application.Services.MembershipCards;


using Application.Dtos;

public interface IMembershipCardService
{
    // Queries
    Task<IReadOnlyCollection<MembershipCardDto>> GetAllMembershipCardsAsync();
    Task<IReadOnlyCollection<MembershipCardDto>> GetMembershipCardsByClientAsync(Guid clientId);
    Task<MembershipCardDto?> GetMembershipCardByIdAsync(Guid membershipCardId);

    // Commands
    Task PurchaseMembershipCardAsync(
        Guid clientId,
        string name,
        int totalCredits,
        DateTime? expiresAt);

    Task UseCreditAsync(Guid membershipCardId);
}
