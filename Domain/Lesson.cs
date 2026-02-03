namespace DorpspraktijkLessonio.Domain.Entities;

public class Lesson
{
    public Guid Id { get; set; }
    public string Title { get; set; } = null!;
    public DateTime StartTime { get; set; }
    public int MaxParticipants { get; set; }
    public Guid TrainerId { get; set; }
}
