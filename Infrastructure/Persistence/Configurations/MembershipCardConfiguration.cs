namespace Infrastructure.Persistence.Configurations;

using DorpspraktijkLessonio.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class MembershipCardConfiguration : IEntityTypeConfiguration<MembershipCard>
{
    public void Configure(EntityTypeBuilder<MembershipCard> builder)
    {
        builder.ToTable("MembershipCard");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(120);

        builder.Property(x => x.TotalCredits)
            .IsRequired();

        builder.Property(x => x.RemainingCredits)
            .IsRequired();

        builder.Property(x => x.PurchasedAt)
            .IsRequired();

        builder.Property(x => x.ClientId)
            .IsRequired();

        builder.HasIndex(x => x.ClientId);
    }
}
