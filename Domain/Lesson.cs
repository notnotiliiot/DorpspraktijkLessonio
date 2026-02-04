using DorpspraktijkLessonio.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace DorpspraktijkLessonio.Domain.Entities;

public class Lesson
{
    [Key]
    public Guid Id { get; set; }
    public string Title { get; set; } = null!;
    public string? Description { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public int PriceInCredits { get; set; }
    public int MaxParticipants { get; set; }
    public LessonStatus Status { get; set; }
    public Guid TrainerId { get; set; }
    public Trainer Trainer { get; set; } = null!;
    public List<LessonRegistration> Registrations { get; set; } = new();
    public int CancellationDeadlineHours { get; set; } = 24;
}
