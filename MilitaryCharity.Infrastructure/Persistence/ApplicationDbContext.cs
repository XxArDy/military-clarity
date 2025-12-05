using Microsoft.EntityFrameworkCore;
using MilitaryCharity.Application.Common.Interfaces;
using MilitaryCharity.Domain.Common;
using MilitaryCharity.Domain.Entities;

namespace MilitaryCharity.Infrastructure.Persistence;

public class ApplicationDbContext : DbContext, IApplicationDbContext
{
    private readonly IDomainEventsDispatcher _domainEventsDispatcher;

    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options,
        IDomainEventsDispatcher domainEventsDispatcher)
        : base(options)
    {
        _domainEventsDispatcher = domainEventsDispatcher;
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Campaign> Campaigns => Set<Campaign>();
    public DbSet<Donation> Donations => Set<Donation>();
    public DbSet<RafflePrize> RafflePrizes => Set<RafflePrize>();
    public DbSet<RaffleParticipant> RaffleParticipants => Set<RaffleParticipant>();
    public DbSet<Notification> Notifications => Set<Notification>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<Withdrawal> Withdrawals => Set<Withdrawal>();
    public DbSet<CampaignReport> CampaignReports => Set<CampaignReport>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }

    IQueryable<User> IApplicationDbContext.Users => Users.AsQueryable();
    IQueryable<Campaign> IApplicationDbContext.Campaigns => Campaigns.AsQueryable();
    IQueryable<Donation> IApplicationDbContext.Donations => Donations.AsQueryable();
    IQueryable<RefreshToken> IApplicationDbContext.RefreshTokens => RefreshTokens.AsQueryable();
    IQueryable<Notification> IApplicationDbContext.Notifications => Notifications.AsQueryable();
    IQueryable<Withdrawal> IApplicationDbContext.Withdrawals => Withdrawals.AsQueryable();
    IQueryable<CampaignReport> IApplicationDbContext.CampaignReports => CampaignReports.AsQueryable();
    IQueryable<RaffleParticipant> IApplicationDbContext.RaffleParticipants => RaffleParticipants.AsQueryable();


    async Task IApplicationDbContext.AddAsync<TEntity>(TEntity entity, CancellationToken cancellationToken) =>
        await Set<TEntity>().AddAsync(entity, cancellationToken);

    void IApplicationDbContext.Update<TEntity>(TEntity entity) =>
        Set<TEntity>().Update(entity);

    void IApplicationDbContext.Remove<TEntity>(TEntity entity) =>
        Set<TEntity>().Remove(entity);

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var domainEvents = ChangeTracker
            .Entries<BaseEntity>()
            .Where(entry => entry.Entity.DomainEvents.Any())
            .SelectMany(entry => entry.Entity.DomainEvents)
            .ToList();

        var result = await base.SaveChangesAsync(cancellationToken);

        if (domainEvents.Count != 0)
        {
            await _domainEventsDispatcher.DispatchAsync(domainEvents, cancellationToken);

            foreach (var entityEntry in ChangeTracker.Entries<BaseEntity>()
                         .Where(entry => entry.Entity.DomainEvents.Any()))
            {
                entityEntry.Entity.ClearDomainEvents();
            }
        }

        return result;
    }
}

