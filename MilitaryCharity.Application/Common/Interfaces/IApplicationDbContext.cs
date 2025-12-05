using MilitaryCharity.Domain.Common;
using MilitaryCharity.Domain.Entities;

namespace MilitaryCharity.Application.Common.Interfaces;

public interface IApplicationDbContext
{
    IQueryable<User> Users { get; }
    IQueryable<Campaign> Campaigns { get; }
    IQueryable<Donation> Donations { get; }
    IQueryable<RefreshToken> RefreshTokens { get; }
    IQueryable<Notification> Notifications { get; }
    IQueryable<Withdrawal> Withdrawals { get; }
    IQueryable<CampaignReport> CampaignReports { get; }
    IQueryable<RaffleParticipant> RaffleParticipants { get; }


    Task AddAsync<TEntity>(TEntity entity, CancellationToken cancellationToken)
        where TEntity : BaseEntity;

    void Update<TEntity>(TEntity entity)
        where TEntity : BaseEntity;

    void Remove<TEntity>(TEntity entity)
        where TEntity : BaseEntity;

    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}

