using DorpspraktijkLessonio.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace DorpspraktijkLessonio.Domain.Entities;

public class CreditTransaction
{
    [Key]
    public Guid Id { get; set; }
    public Guid ClientId { get; set; }
    public Client Client { get; set; } = null!;
    public int Amount { get; set; } // Positive = add, Negative = deduct
    public TransactionType Type { get; set; }
    public string Description { get; set; } = null!;
    public DateTime CreatedAt { get; set; }
    public Guid? RelatedLessonRegistrationId { get; set; }
    public LessonRegistration? RelatedLessonRegistration { get; set; }
    public string? PaymentReference { get; set; }
}
