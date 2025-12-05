using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MilitaryCharity.Domain.Entities;

namespace MilitaryCharity.Infrastructure.Persistence.Configurations;

public class WithdrawalConfiguration : IEntityTypeConfiguration<Withdrawal>
{
    public void Configure(EntityTypeBuilder<Withdrawal> builder)
    {
        builder.ToTable("withdrawals");

        builder.Property(x => x.Amount)
            .HasPrecision(18, 2);

        builder.Property(x => x.Currency)
            .HasMaxLength(8)
            .HasDefaultValue("UAH");

        builder.Property(x => x.CardNumber)
            .IsRequired()
            .HasMaxLength(20);

        builder.HasOne(x => x.Campaign)
            .WithMany(x => x.Withdrawals)
            .HasForeignKey(x => x.CampaignId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

