using DorpspraktijkLessonio.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace DorpspraktijkLessonio.Domain.Entities;

public class LessonRegistration
{
    [Key]
    public Guid Id { get; set; }
    public Guid LessonId { get; set; }
    public Lesson Lesson { get; set; } = null!;
    public Guid ClientId { get; set; }
    public Client Client { get; set; } = null!;
    public Guid MembershipCardId { get; set; }
    public MembershipCard MembershipCard { get; set; } = null!;
    public DateTime RegisteredAt { get; set; }
    public RegistrationStatus Status { get; set; }
    public DateTime? AttendanceConfirmedAt { get; set; }
    public Guid? ConfirmedByTrainerId { get; set; }
    public int CreditsReserved { get; set; }
}
