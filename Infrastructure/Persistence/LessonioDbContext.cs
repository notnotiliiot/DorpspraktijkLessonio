using Infrastructure.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using DorpspraktijkLessonio.Domain;
using DorpspraktijkLessonio.Domain.Entities;
namespace Infrastructure.Persistence;

public class LessonioDbContext : IdentityDbContext<ApplicationUser>
{
    public LessonioDbContext(DbContextOptions<LessonioDbContext> options)
        : base(options) { }

    public DbSet<Lesson> Lessons => Set<Lesson>();
    public DbSet<LessonRegistration> LessonRegistrations => Set<LessonRegistration>();
    public DbSet<Client> Clients => Set<Client>();
    public DbSet<MembershipCard> MembershipCards => Set<MembershipCard>();
    public DbSet<Trainer> Trainers => Set<Trainer>();
    public DbSet<CreditTransaction> CreditTransactions => Set<CreditTransaction>();
    public DbSet<Waitlist> Waitlists => Set<Waitlist>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(LessonioDbContext).Assembly);
    }
}
