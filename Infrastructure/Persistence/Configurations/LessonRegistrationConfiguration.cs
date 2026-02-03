namespace Infrastructure.Persistence.Configurations;

using DorpspraktijkLessonio.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class LessonRegistrationConfiguration : IEntityTypeConfiguration<LessonRegistration>
{
    public void Configure(EntityTypeBuilder<LessonRegistration> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.RegisteredAt)
            .IsRequired();

        builder.HasIndex(x => new { x.LessonId, x.ClientId })
            .IsUnique();
    }
}
