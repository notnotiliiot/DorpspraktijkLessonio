using DorpspraktijkLessonio.Domain.Enums;

namespace DorpspraktijkLessonio.Domain.Entities;

public class LessonRegistration
{
    public Guid Id { get; set; }
    public Guid LessonId { get; set; }
    public Guid ClientId { get; set; }
    public DateTime RegisteredAt { get; set; }
}
