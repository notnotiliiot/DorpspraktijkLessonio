using Application.Abstractions;
using DorpspraktijkLessonio.Domain.Entities;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Services;

public class WaitlistService : IWaitlistService
{
    private readonly LessonioDbContext _context;

    public WaitlistService(LessonioDbContext context)
    {
        _context = context;
    }

    public async Task AddToWaitlistAsync(Guid clientId, Guid lessonId)
    {
        var position = await _context.Waitlists.CountAsync(w => w.LessonId == lessonId) + 1;
        var waitlist = new Waitlist
        {
            Id = Guid.NewGuid(),
            LessonId = lessonId,
            ClientId = clientId,
            AddedAt = DateTime.UtcNow,
            Position = position
        };
        _context.Waitlists.Add(waitlist);
        await _context.SaveChangesAsync();
    }

    public async Task RemoveFromWaitlistAsync(Guid waitlistId)
    {
        var entry = await _context.Waitlists.FindAsync(waitlistId);
        if (entry != null)
        {
            _context.Waitlists.Remove(entry);
            await _context.SaveChangesAsync();
        }
    }

    public async Task NotifyWaitlistAsync(Guid lessonId)
    {
        // Placeholder: implement notification logic (e.g., email first in waitlist)
        var first = await _context.Waitlists
            .Where(w => w.LessonId == lessonId)
            .OrderBy(w => w.Position)
            .FirstOrDefaultAsync();
        if (first != null)
        {
            // TODO: send email notification
        }
    }
}
