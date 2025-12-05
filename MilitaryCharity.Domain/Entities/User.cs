using MilitaryCharity.Domain.Common;
using MilitaryCharity.Domain.Enums;

namespace MilitaryCharity.Domain.Entities;

public class User : AuditableEntity
{
    public string Email { get; private set; } = string.Empty;
    public string PasswordHash { get; private set; } = string.Empty;
    public string? PhoneNumber { get; private set; }
    public string? DisplayName { get; private set; }
    public UserRole Role { get; private set; } = UserRole.Donor;
    public bool IsVerified { get; private set; }

    public ICollection<Campaign> Campaigns { get; private set; } = new List<Campaign>();
    public ICollection<Donation> Donations { get; private set; } = new List<Donation>();
    public ICollection<RaffleParticipant> RaffleParticipants { get; private set; } = new List<RaffleParticipant>();
    public ICollection<Notification> Notifications { get; private set; } = new List<Notification>();

    public static User Create(string email, string passwordHash, UserRole role, string? displayName = null)
    {
        return new User
        {
            Email = email,
            PasswordHash = passwordHash,
            Role = role,
            DisplayName = displayName
        };
    }

    public void Verify() => IsVerified = true;

    public void UpdateProfile(string? displayName, string? phoneNumber)
    {
        DisplayName = displayName;
        PhoneNumber = phoneNumber;
    }

    public void UpdatePassword(string passwordHash)
    {
        PasswordHash = passwordHash;
    }

    public void PromoteToCreator()
    {
        Role = UserRole.Creator;
        IsVerified = true;
    }

    public void PromoteToAdmin()
    {
        Role = UserRole.Admin;
        IsVerified = true;
    }

    public void Block()
    {
        IsVerified = false;
    }

    public void Unblock()
    {
        IsVerified = true;
    }
}

