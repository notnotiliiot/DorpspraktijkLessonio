namespace DorpspraktijkLessonio.Domain.Entities;

public class Trainer
{
    public Guid TrainerId { get; set; }

    public string Email { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public DateTime DateOfBirth { get; set; }

    public ICollection<Lesson> Lessons { get; set; } = new List<Lesson>();
}