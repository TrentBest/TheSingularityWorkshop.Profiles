namespace TheSingularityWorkshop.Profiles;

/// <summary>Describes profile data currently marked publicly disclosable.</summary>
public sealed record ProfilePublicDataReport
{
    private ProfileId _profileId;
    private IReadOnlyList<string> _publicAttributes = Array.Empty<string>();

    /// <summary>Creates a report containing validated identity and an isolated attribute-key snapshot.</summary>
    public ProfilePublicDataReport(
        ProfileId ProfileId,
        IReadOnlyList<string> PublicAttributes,
        bool DisplayNameIsPublic,
        bool HasPublicAvatar)
    {
        this.ProfileId = ProfileId;
        this.PublicAttributes = PublicAttributes;
        this.DisplayNameIsPublic = DisplayNameIsPublic;
        this.HasPublicAvatar = HasPublicAvatar;
    }

    /// <summary>The profile being reported; must be initialized.</summary>
    public ProfileId ProfileId
    {
        get => _profileId;
        init
        {
            if (value.Value == Guid.Empty)
                throw new ArgumentException("A profile ID must be initialized.", nameof(ProfileId));
            _profileId = value;
        }
    }

    /// <summary>Public attribute keys captured as a defensive, read-only snapshot.</summary>
    public IReadOnlyList<string> PublicAttributes
    {
        get => _publicAttributes;
        init
        {
            ArgumentNullException.ThrowIfNull(value);
            var snapshot = value.ToArray();
            foreach (var key in snapshot)
                ArgumentException.ThrowIfNullOrWhiteSpace(key);
            _publicAttributes = Array.AsReadOnly(snapshot);
        }
    }

    /// <summary>Whether the profile marks its display name public.</summary>
    public bool DisplayNameIsPublic { get; init; }

    /// <summary>Whether a public/default avatar is configured.</summary>
    public bool HasPublicAvatar { get; init; }

    /// <summary>Deconstructs the report into its four public components.</summary>
    public void Deconstruct(
        out ProfileId ProfileId,
        out IReadOnlyList<string> PublicAttributes,
        out bool DisplayNameIsPublic,
        out bool HasPublicAvatar)
    {
        ProfileId = this.ProfileId;
        PublicAttributes = this.PublicAttributes;
        DisplayNameIsPublic = this.DisplayNameIsPublic;
        HasPublicAvatar = this.HasPublicAvatar;
    }
}

/// <summary>Builds an owner-facing report of public profile exposure.</summary>
public static class ProfilePublicDataReporter
{
    /// <summary>Creates a report without returning private claim values.</summary>
    public static ProfilePublicDataReport Create(Profile profile)
    {
        ArgumentNullException.ThrowIfNull(profile);
        return new ProfilePublicDataReport(
            profile.Id,
            profile.PublicAttributeKeys.ToArray(),
            profile.IsDisplayNamePublic,
            profile.HasPublicAvatar);
    }
}
