using System.ComponentModel.DataAnnotations;

namespace DorpspraktijkLessonio.Domain.Entities;

public class Client
{
    [Key]
    public Guid Id { get; set; }
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string? PhoneNumber { get; set; }
    public DateTime CreatedAt { get; set; }
    public List<MembershipCard> MembershipCards { get; set; } = new();
    public List<LessonRegistration> Registrations { get; set; } = new();
    public List<CreditTransaction> Transactions { get; set; } = new();
}
