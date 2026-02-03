namespace Application.Abstractions;


using Application.Dtos;

public interface IMembershipCardRepository
{
    Task<IReadOnlyCollection<MembershipCardDto>> GetAllAsync();
    Task<MembershipCardDto?> GetByIdAsync(Guid membershipCardId);
    Task<IReadOnlyCollection<MembershipCardDto>> GetByClientIdAsync(Guid clientId);

    Task AddAsync(MembershipCardDto membershipCard);
    Task UpdateAsync(MembershipCardDto membershipCard);
}
