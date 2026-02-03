namespace Application.Services.MembershipCards;

using Application.Abstractions;
using Application.Dtos;
using Application.Exceptions;

public class MembershipCardService : IMembershipCardService
{
    private readonly IMembershipCardRepository _membershipCardRepository;

    public MembershipCardService(IMembershipCardRepository membershipCardRepository)
    {
        _membershipCardRepository = membershipCardRepository;
    }

    // --------------------
    // Queries
    // --------------------

    public Task<IReadOnlyCollection<MembershipCardDto>> GetAllMembershipCardsAsync()
        => _membershipCardRepository.GetAllAsync();

    public Task<IReadOnlyCollection<MembershipCardDto>> GetMembershipCardsByClientAsync(Guid clientId)
        => _membershipCardRepository.GetByClientIdAsync(clientId);

    public Task<MembershipCardDto?> GetMembershipCardByIdAsync(Guid membershipCardId)
        => _membershipCardRepository.GetByIdAsync(membershipCardId);

    // --------------------
    // Commands
    // --------------------

    public async Task PurchaseMembershipCardAsync(
        Guid clientId,
        string name,
        int totalCredits,
        DateTime? expiresAt)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new BusinessRuleException("Membership card name is required.");

        if (totalCredits <= 0)
            throw new BusinessRuleException("Total credits must be greater than zero.");

        if (expiresAt.HasValue && expiresAt.Value <= DateTime.UtcNow)
            throw new BusinessRuleException("Expiration date must be in the future.");

        var membershipCard = new MembershipCardDto(
            Guid.NewGuid(),
            clientId,
            name.Trim(),
            totalCredits,
            totalCredits,
            DateTime.UtcNow,
            expiresAt
        );

        await _membershipCardRepository.AddAsync(membershipCard);
    }

    public async Task UseCreditAsync(Guid membershipCardId)
    {
        var membershipCard =
            await _membershipCardRepository.GetByIdAsync(membershipCardId)
            ?? throw new NotFoundException("Membership card not found.");

        if (membershipCard.ExpiresAt.HasValue &&
            membershipCard.ExpiresAt.Value <= DateTime.UtcNow)
        {
            throw new BusinessRuleException("Membership card has expired.");
        }

        if (membershipCard.RemainingCredits <= 0)
            throw new BusinessRuleException("No remaining credits on this membership card.");

        var updatedMembershipCard = membershipCard with
        {
            RemainingCredits = membershipCard.RemainingCredits - 1
        };

        await _membershipCardRepository.UpdateAsync(updatedMembershipCard);
    }
}
