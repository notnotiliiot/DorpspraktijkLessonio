namespace Infrastructure.Persistence.Configurations;

using DorpspraktijkLessonio.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class LessonConfiguration : IEntityTypeConfiguration<Lesson>
{
    public void Configure(EntityTypeBuilder<Lesson> builder)
    {
        builder.ToTable("Lesson");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Title)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(x => x.Description)
            .HasMaxLength(2000);

        builder.Property(x => x.StartTime)
            .IsRequired();

        builder.Property(x => x.EndTime)
            .IsRequired();

        builder.Property(x => x.PriceInCredits)
            .IsRequired();

        builder.Property(x => x.MaxParticipants)
            .IsRequired();

        builder.Property(x => x.Status)
            .IsRequired();

        builder.Property(x => x.TrainerId)
            .IsRequired();

        // Relationships
        builder.HasOne(l => l.Trainer)
            .WithMany(t => t.Lessons)
            .HasForeignKey(l => l.TrainerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(l => l.Registrations)
            .WithOne(r => r.Lesson)
            .HasForeignKey(r => r.LessonId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
