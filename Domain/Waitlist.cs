using System.ComponentModel.DataAnnotations;

namespace DorpspraktijkLessonio.Domain.Entities;

public class Waitlist
{
    [Key]
    public Guid Id { get; set; }
    public Guid LessonId { get; set; }
    public Lesson Lesson { get; set; } = null!;
    public Guid ClientId { get; set; }
    public Client Client { get; set; } = null!;
    public DateTime AddedAt { get; set; }
    public int Position { get; set; }
}
