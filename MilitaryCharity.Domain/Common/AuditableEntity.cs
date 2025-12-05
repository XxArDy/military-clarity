namespace MilitaryCharity.Domain.Common;

public abstract class AuditableEntity : BaseEntity
{
    public DateTimeOffset CreatedAt { get; private set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? UpdatedAt { get; private set; }

    public Guid? CreatedByUserId { get; private set; }
    public Guid? LastModifiedByUserId { get; private set; }

    public void Touch(Guid? userId = null)
    {
        UpdatedAt = DateTimeOffset.UtcNow;
        LastModifiedByUserId = userId;
    }
}

