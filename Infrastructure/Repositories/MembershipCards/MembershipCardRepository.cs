namespace Infrastructure.Repositories.MembershipCards;


using Microsoft.EntityFrameworkCore;
using Application.Abstractions;
using Application.Dtos;
using Infrastructure.Persistence;
using DorpspraktijkLessonio.Domain.Entities;

public class MembershipCardRepository : IMembershipCardRepository
{
    private readonly LessonioDbContext _context;

    public MembershipCardRepository(LessonioDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyCollection<MembershipCardDto>> GetAllAsync()
    {
        return await _context.MembershipCards
            .Select(m => new MembershipCardDto(
                m.Id,
                m.ClientId,
                m.Name,
                m.TotalCredits,
                m.RemainingCredits,
                m.PurchasedAt,
                m.ExpiresAt))
            .ToListAsync();
    }

    public async Task<MembershipCardDto?> GetByIdAsync(Guid membershipCardId)
    {
        return await _context.MembershipCards
            .Where(m => m.Id == membershipCardId)
            .Select(m => new MembershipCardDto(
                m.Id,
                m.ClientId,
                m.Name,
                m.TotalCredits,
                m.RemainingCredits,
                m.PurchasedAt,
                m.ExpiresAt))
            .SingleOrDefaultAsync();
    }

    public async Task<IReadOnlyCollection<MembershipCardDto>> GetByClientIdAsync(Guid clientId)
    {
        return await _context.MembershipCards
            .Where(m => m.ClientId == clientId)
            .Select(m => new MembershipCardDto(
                m.Id,
                m.ClientId,
                m.Name,
                m.TotalCredits,
                m.RemainingCredits,
                m.PurchasedAt,
                m.ExpiresAt))
            .ToListAsync();
    }

    public async Task AddAsync(MembershipCardDto membershipCard)
    {
        _context.MembershipCards.Add(new MembershipCard
        {
            Id = membershipCard.Id,
            ClientId = membershipCard.ClientId,
            Name = membershipCard.Name,
            TotalCredits = membershipCard.TotalCredits,
            RemainingCredits = membershipCard.RemainingCredits,
            PurchasedAt = membershipCard.PurchasedAt,
            ExpiresAt = membershipCard.ExpiresAt
        });

        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(MembershipCardDto membershipCard)
    {
        var entity = await _context.MembershipCards
            .SingleAsync(m => m.Id == membershipCard.Id);

        entity.RemainingCredits = membershipCard.RemainingCredits;

        await _context.SaveChangesAsync();
    }
}
