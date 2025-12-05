using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MilitaryCharity.Domain.Entities;

namespace MilitaryCharity.Infrastructure.Persistence.Configurations;

public class RaffleParticipantConfiguration : IEntityTypeConfiguration<RaffleParticipant>
{
    public void Configure(EntityTypeBuilder<RaffleParticipant> builder)
    {
        builder.ToTable("raffle_participants");

        builder.Property(x => x.TicketNumber)
            .IsRequired()
            .HasMaxLength(256);

        builder.HasIndex(x => new { x.CampaignId, x.TicketNumber })
            .IsUnique();

        builder.HasOne(x => x.Campaign)
            .WithMany(x => x.RaffleParticipants)
            .HasForeignKey(x => x.CampaignId);

        builder.HasOne(x => x.RafflePrize)
            .WithMany()
            .HasForeignKey(x => x.RafflePrizeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Donation)
            .WithOne(x => x.RaffleParticipant)
            .HasForeignKey<RaffleParticipant>(x => x.DonationId);

        builder.HasOne(x => x.User)
            .WithMany(x => x.RaffleParticipants)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}

