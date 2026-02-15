namespace Infrastructure.Repositories.Lessons;


using Microsoft.EntityFrameworkCore;
using Application.Abstractions;
using Application.Dtos;
using Infrastructure.Persistence;
using DorpspraktijkLessonio.Domain.Entities;
using DorpspraktijkLessonio.Domain.Enums;

public class LessonRegistrationRepository : ILessonRegistrationRepository
{
    private readonly LessonioDbContext _context;

    public LessonRegistrationRepository(LessonioDbContext context)
    {
        _context = context;
    }

    public Task<bool> ExistsAsync(Guid lessonId, Guid clientId)
        => _context.LessonRegistrations
            .AnyAsync(r => r.LessonId == lessonId && r.ClientId == clientId);

    public Task<int> CountByLessonAsync(Guid lessonId)
        => _context.LessonRegistrations
            .CountAsync(r => r.LessonId == lessonId);

    public async Task AddAsync(LessonRegistrationDto registration)
    {
        var entity = new LessonRegistration
        {
            Id = registration.Id,
            LessonId = registration.LessonId,
            ClientId = registration.ClientId,
            MembershipCardId = registration.MembershipCardId,
            RegisteredAt = registration.RegisteredAt,
            Status = registration.Status,
            AttendanceConfirmedAt = registration.AttendanceConfirmedAt,
            ConfirmedByTrainerId = registration.ConfirmedByTrainerId,
            CreditsReserved = registration.CreditsReserved
        };

        _context.LessonRegistrations.Add(entity);
        await _context.SaveChangesAsync();
    }

    public async Task<IReadOnlyCollection<LessonRegistrationDto>> GetByLessonIdAsync(Guid lessonId)
    {
        return await _context.LessonRegistrations
            .Where(r => r.LessonId == lessonId)
            .Select(r => new LessonRegistrationDto(
                r.Id,
                r.LessonId,
                r.ClientId,
                r.MembershipCardId,
                r.RegisteredAt,
                r.Status,
                r.AttendanceConfirmedAt,
                r.ConfirmedByTrainerId,
                r.CreditsReserved
            ))
            .ToListAsync();
    }

    public async Task<LessonRegistrationDto?> GetByIdAsync(Guid registrationId)
    {
        var r = await _context.LessonRegistrations.FirstOrDefaultAsync(x => x.Id == registrationId);
        if (r == null) return null;
        return new LessonRegistrationDto(
            r.Id,
            r.LessonId,
            r.ClientId,
            r.MembershipCardId,
            r.RegisteredAt,
            r.Status,
            r.AttendanceConfirmedAt,
            r.ConfirmedByTrainerId,
            r.CreditsReserved
        );
    }

    public async Task UpdateAsync(LessonRegistrationDto registration)
    {
        var entity = await _context.LessonRegistrations.FirstOrDefaultAsync(x => x.Id == registration.Id);
        if (entity == null) return;
        entity.Status = registration.Status;
        entity.AttendanceConfirmedAt = registration.AttendanceConfirmedAt;
        entity.ConfirmedByTrainerId = registration.ConfirmedByTrainerId;
        entity.CreditsReserved = registration.CreditsReserved;
        // update other fields if needed
        await _context.SaveChangesAsync();
    }
    public async Task<IReadOnlyCollection<LessonRegistrationDto>> GetAllAsync()
    {
        return await _context.LessonRegistrations
            .Select(r => new LessonRegistrationDto(
                r.Id,
                r.LessonId,
                r.ClientId,
                r.MembershipCardId,
                r.RegisteredAt,
                r.Status,
                r.AttendanceConfirmedAt,
                r.ConfirmedByTrainerId,
                r.CreditsReserved
            ))
            .ToListAsync();
    }
}
