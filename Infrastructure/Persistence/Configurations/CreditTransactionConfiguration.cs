namespace Infrastructure.Persistence.Configurations;

using DorpspraktijkLessonio.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class CreditTransactionConfiguration : IEntityTypeConfiguration<CreditTransaction>
{
    public void Configure(EntityTypeBuilder<CreditTransaction> builder)
    {
        builder.ToTable("CreditTransaction");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Amount)
            .IsRequired();

        builder.Property(x => x.Type)
            .IsRequired();

        builder.Property(x => x.Description)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(x => x.CreatedAt)
            .IsRequired();

        builder.Property(x => x.PaymentReference)
            .HasMaxLength(100);

        builder.HasIndex(x => x.ClientId);
        builder.HasIndex(x => x.CreatedAt);

        // Relationships
        builder.HasOne(ct => ct.RelatedLessonRegistration)
            .WithMany()
            .HasForeignKey(ct => ct.RelatedLessonRegistrationId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
