using DorpspraktijkLessonio.Domain.Entities;
namespace Infrastructure.Persistence;




using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using DorpspraktijkLessonio.Domain.Entities;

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

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(LessonioDbContext).Assembly);
    }
}
