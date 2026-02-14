namespace Infrastructure.Persistence.Configurations;

using DorpspraktijkLessonio.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class LessonRegistrationConfiguration : IEntityTypeConfiguration<LessonRegistration>
{
    public void Configure(EntityTypeBuilder<LessonRegistration> builder)
    {
        builder.ToTable("LessonRegistration");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.RegisteredAt)
            .IsRequired();

        builder.Property(x => x.Status)
            .IsRequired();

        builder.Property(x => x.CreditsReserved)
            .IsRequired();

        builder.Property(x => x.MembershipCardId)
            .IsRequired();

        builder.HasIndex(x => new { x.LessonId, x.ClientId });

        // Relationships
        builder.HasOne(lr => lr.MembershipCard)
            .WithMany()
            .HasForeignKey(lr => lr.MembershipCardId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
