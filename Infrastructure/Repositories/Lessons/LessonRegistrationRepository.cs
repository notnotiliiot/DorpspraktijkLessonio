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
}
