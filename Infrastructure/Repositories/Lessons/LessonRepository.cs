namespace Infrastructure.Repositories.Lessons;


using Microsoft.EntityFrameworkCore;
using Application.Abstractions;
using Application.Dtos;
using Infrastructure.Persistence;

public class LessonRepository : ILessonRepository
{
    private readonly LessonioDbContext _context;

    public LessonRepository(LessonioDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyCollection<LessonDto>> GetAllAsync()
    {
        return await _context.Lessons
            .Select(l => new LessonDto(
                l.Id,
                l.Title,
                l.Description,
                l.StartTime,
                l.EndTime,
                l.PriceInCredits,
                l.MaxParticipants,
                l.Status,
                l.TrainerId,
                l.CancellationDeadlineHours))
            .ToListAsync();
    }

    public async Task<LessonDto?> GetByIdAsync(Guid lessonId)
    {
        return await _context.Lessons
            .Where(l => l.Id == lessonId)
            .Select(l => new LessonDto(
                l.Id,
                l.Title,
                l.Description,
                l.StartTime,
                l.EndTime,
                l.PriceInCredits,
                l.MaxParticipants,
                l.Status,
                l.TrainerId,
                l.CancellationDeadlineHours))
            .SingleOrDefaultAsync();
    }
    public async Task<string?> GetClientEmailAsync(Guid clientId)
    {
        var client = await _context.Clients.FindAsync(clientId);
        return client?.Email;
    }
}
