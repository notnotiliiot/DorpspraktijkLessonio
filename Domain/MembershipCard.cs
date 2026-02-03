namespace DorpspraktijkLessonio.Domain.Entities;

public class MembershipCard
{
    public Guid Id { get; set; }
    public Guid ClientId { get; set; }
    public string Name { get; set; } = null!;
    public int TotalCredits { get; set; }
    public int RemainingCredits { get; set; }
    public DateTime PurchasedAt { get; set; }
    public DateTime? ExpiresAt { get; set; }
}
