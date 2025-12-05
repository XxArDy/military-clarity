using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MilitaryCharity.Domain.Entities;

namespace MilitaryCharity.Infrastructure.Persistence.Configurations;

public class CampaignReportConfiguration : IEntityTypeConfiguration<CampaignReport>
{
    public void Configure(EntityTypeBuilder<CampaignReport> builder)
    {
        builder.ToTable("campaign_reports");

        builder.Property(x => x.Title)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(x => x.Description)
            .IsRequired()
            .HasMaxLength(2000);

        builder.Property(x => x.ImageUrl)
            .HasMaxLength(1000);

        builder.HasOne(x => x.Campaign)
            .WithMany(x => x.Reports)
            .HasForeignKey(x => x.CampaignId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.Withdrawal)
            .WithMany(x => x.Reports)
            .HasForeignKey(x => x.WithdrawalId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}

