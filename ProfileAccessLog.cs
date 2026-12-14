namespace TheSingularityWorkshop.Profiles;

/// <summary>Records that an entity accessed a profile.</summary>
/// <remarks>The core records who and when, not the observer's private reason.</remarks>
public sealed record ProfileAccessRecord
{
    private ProfileId _profileId;
    private ProfileId _observer;

    /// <summary>Creates a profile access event with initialized profile identities.</summary>
    public ProfileAccessRecord(ProfileId ProfileId, ProfileId Observer, DateTimeOffset AccessedAt)
    {
        this.ProfileId = ProfileId;
        this.Observer = Observer;
        this.AccessedAt = AccessedAt;
    }

    /// <summary>The profile that was accessed.</summary>
    public ProfileId ProfileId
    {
        get => _profileId;
        init
        {
            EnsureInitialized(value, nameof(ProfileId));
            _profileId = value;
        }
    }

    /// <summary>The observer recorded for the event.</summary>
    public ProfileId Observer
    {
        get => _observer;
        init
        {
            EnsureInitialized(value, nameof(Observer));
            _observer = value;
        }
    }

    /// <summary>The event timestamp.</summary>
    public DateTimeOffset AccessedAt { get; init; }

    /// <summary>Deconstructs the event into its profile, observer, and timestamp values.</summary>
    public void Deconstruct(out ProfileId ProfileId, out ProfileId Observer, out DateTimeOffset AccessedAt)
    {
        ProfileId = this.ProfileId;
        Observer = this.Observer;
        AccessedAt = this.AccessedAt;
    }

    private static void EnsureInitialized(ProfileId id, string parameterName)
    {
        if (id.Value == Guid.Empty)
            throw new ArgumentException("Profile IDs must be initialized.", parameterName);
    }
}

/// <summary>Receives access events for an owning system to persist or process.</summary>
public interface IProfileAccessRecorder
{
    /// <summary>Records an access event.</summary>
    void Record(ProfileAccessRecord access);
}
