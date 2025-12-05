using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MilitaryCharity.Domain.Entities;

namespace MilitaryCharity.Infrastructure.Persistence.Configurations;

public class CampaignConfiguration : IEntityTypeConfiguration<Campaign>
{
    public void Configure(EntityTypeBuilder<Campaign> builder)
    {
        builder.ToTable("campaigns");

        builder.Property(x => x.Title)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(x => x.Description)
            .IsRequired()
            .HasMaxLength(4000);

        builder.Property(x => x.TargetAmount)
            .HasPrecision(18, 2);

        builder.Property(x => x.CurrentAmount)
            .HasPrecision(18, 2);

        builder.Property(x => x.Currency)
            .HasMaxLength(8)
            .HasDefaultValue("UAH");

        builder.Property(x => x.CoverImageUrl)
            .HasMaxLength(1000);

        builder.Property(x => x.MinimumRaffleAmount)
            .HasPrecision(18, 2);

        builder.Property(x => x.CardNumber)
            .HasMaxLength(20);

        builder.HasIndex(x => x.CreatorId);

        builder.HasMany(x => x.Donations)
            .WithOne(x => x.Campaign)
            .HasForeignKey(x => x.CampaignId);
    }
}

