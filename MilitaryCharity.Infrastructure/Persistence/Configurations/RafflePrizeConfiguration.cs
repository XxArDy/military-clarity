using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MilitaryCharity.Domain.Entities;

namespace MilitaryCharity.Infrastructure.Persistence.Configurations;

public class RafflePrizeConfiguration : IEntityTypeConfiguration<RafflePrize>
{
    public void Configure(EntityTypeBuilder<RafflePrize> builder)
    {
        builder.ToTable("raffle_prizes");

        builder.Property(x => x.PrizeName)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(x => x.MinimumDonationAmount)
            .HasPrecision(18, 2);

        builder.Property(x => x.ImageUrl)
            .HasMaxLength(1000);

        builder.HasOne(x => x.Campaign)
            .WithMany(x => x.RafflePrizes)
            .HasForeignKey(x => x.CampaignId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.WinnerParticipant)
            .WithMany()
            .HasForeignKey(x => x.WinnerParticipantId)
            .OnDelete(DeleteBehavior.SetNull)
            .IsRequired(false);
    }
}

