
using DorpspraktijkLessonio.Domain;
using DorpspraktijkLessonio.Domain.Entities;

namespace Infrastructure.Persistence;


using Microsoft.EntityFrameworkCore;

public class LessonioDbContext : DbContext
{
    public LessonioDbContext(DbContextOptions<LessonioDbContext> options)
        : base(options)
    {
    }

    public DbSet<Lesson> Lessons => Set<Lesson>();
    public DbSet<LessonRegistration> LessonRegistrations => Set<LessonRegistration>();
    public DbSet<Client> Clients => Set<Client>();
    public DbSet<MembershipCard> MembershipCards => Set<MembershipCard>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(LessonioDbContext).Assembly);
    }
}
