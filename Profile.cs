using System.Collections.ObjectModel;

namespace TheSingularityWorkshop.Profiles;

/// <summary>Runtime profile sovereignty boundary for one ecosystem entity.</summary>
/// <remarks>Persistence, transport, rendering, and jurisdiction policy remain outside this type. This mutable aggregate is not thread-safe; callers must serialize concurrent mutation, representation, and collection access.</remarks>
public sealed class Profile
{
    private readonly Dictionary<string, ProfileClaim> _claims = new(StringComparer.Ordinal);
    private readonly Dictionary<string, DisclosureRule> _rules = new(StringComparer.Ordinal);
    private readonly Dictionary<string, string> _avatars = new(StringComparer.Ordinal);
    private readonly Dictionary<string, ProfileGroup> _groups = new(StringComparer.Ordinal);
    private readonly List<ProfileRelationship> _relationships = [];
    private readonly HashSet<ProfileId> _excluded = [];
    private readonly ReadOnlyDictionary<string, ProfileClaim> _claimsView;
    private readonly ReadOnlyDictionary<string, ProfileGroup> _groupsView;
    private readonly ReadOnlyCollection<ProfileRelationship> _relationshipsView;

    /// <summary>Creates a profile.</summary>
    public Profile(ProfileEntityKind kind, string? displayName = null)
    {
        if (!Enum.IsDefined(kind))
            throw new ArgumentOutOfRangeException(nameof(kind), kind, "Unknown profile entity kind.");

        Id = ProfileId.New();
        Kind = kind;
        DisplayName = displayName;
        _claimsView = new ReadOnlyDictionary<string, ProfileClaim>(_claims);
        _groupsView = new ReadOnlyDictionary<string, ProfileGroup>(_groups);
        _relationshipsView = _relationships.AsReadOnly();
    }

    /// <summary>Stable identity.</summary>
    public ProfileId Id { get; }

    /// <summary>Owner-controlled opt-in policy for potential licensing of selected profile attributes.</summary>
    /// <remarks>This policy does not authorize a transaction or expose values in observer representations.</remarks>
    public ProfileDataLicensePolicy DataLicensePolicy { get; } = new();

    /// <summary>Entity kind.</summary>
    public ProfileEntityKind Kind { get; }

    /// <summary>Optional display name.</summary>
    public string? DisplayName { get; set; }

    /// <summary>Micro-data claims held by this profile.</summary>
    public IReadOnlyDictionary<string, ProfileClaim> Claims => _claimsView;

    /// <summary>User-defined disclosure groups.</summary>
    public IReadOnlyDictionary<string, ProfileGroup> Groups => _groupsView;

    /// <summary>Relationships owned by this profile.</summary>
    public IReadOnlyList<ProfileRelationship> Relationships => _relationshipsView;

    /// <summary>Profiles excluded by this profile.</summary>
    public IReadOnlySet<ProfileId> ExcludedEntities => new HashSet<ProfileId>(_excluded);

    /// <summary>Attribute keys currently marked public.</summary>
    public IEnumerable<string> PublicAttributeKeys => _claims.Keys
        .Where(key => _rules.TryGetValue(key, out var rule) && rule.Scope == DisclosureScope.Public);

    /// <summary>Whether the display name is public.</summary>
    public bool IsDisplayNamePublic =>
        _rules.TryGetValue("display-name", out var rule) && rule.Scope == DisclosureScope.Public;

    /// <summary>Whether a default public avatar has been selected.</summary>
    public bool HasPublicAvatar => _avatars.ContainsKey(ProfileAvatarKey);

    /// <summary>Defines or replaces a micro-data claim without changing the declared type of an existing key.</summary>
    /// <remarks>A key identifies a stable attribute contract. Use a new key for a different value type so existing disclosure and licensing permissions cannot silently transfer to a different kind of data.</remarks>
    public Profile SetClaim(ProfileClaim claim)
    {
        ArgumentNullException.ThrowIfNull(claim);

        var key = claim.Definition.Key;
        if (_claims.TryGetValue(key, out var existing)
            && existing.Definition.ValueType != claim.Definition.ValueType)
        {
            throw new ArgumentException(
                $"Attribute '{key}' is already defined with value type '{existing.Definition.ValueType}'. Remove the existing claim first to withdraw its permissions, or use a new attribute key.",
                nameof(claim));
        }

        _claims[key] = claim;
        return this;
    }

    /// <summary>Removes an existing claim and withdraws its associated disclosure and licensing policy.</summary>
    /// <param name="attributeKey">The exact attribute key to remove.</param>
    /// <returns><see langword="true"/> when a claim was removed; otherwise <see langword="false"/>.</returns>
    /// <remarks>If no claim exists for the key, this operation returns <see langword="false"/> without changing any preconfigured disclosure or licensing policy. Removing an existing claim withdraws its rule and licensing eligibility before the key can be reused.</remarks>
    public bool RemoveClaim(string attributeKey)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(attributeKey);
        if (!_claims.Remove(attributeKey))
            return false;

        _rules.Remove(attributeKey);
        DataLicensePolicy.Disallow(attributeKey);
        return true;
    }

    /// <summary>Defines or replaces disclosure for one micro-data attribute.</summary>
    public Profile SetDisclosureRule(DisclosureRule rule)
    {
        ArgumentNullException.ThrowIfNull(rule);
        _rules[rule.AttributeKey] = new DisclosureRule(
            rule.AttributeKey,
            rule.Scope,
            rule.AllowedObservers,
            rule.AllowedGroups,
            rule.RepresentationOverride);
        return this;
    }

    /// <summary>Removes the disclosure rule for an attribute without removing its claim.</summary>
    /// <param name="attributeKey">The exact attribute key whose rule should be removed.</param>
    /// <returns><see langword="true"/> when a rule was removed; otherwise <see langword="false"/>.</returns>
    /// <remarks>A claim without a disclosure rule is not included in observer representations.</remarks>
    public bool RemoveDisclosureRule(string attributeKey)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(attributeKey);
        return _rules.Remove(attributeKey);
    }

    /// <summary>Creates a user-controlled group.</summary>
    public ProfileGroup DefineGroup(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        if (_groups.TryGetValue(name, out var existing))
            return existing;

        var group = new ProfileGroup(name);
        _groups.Add(name, group);
        return group;
    }

    /// <summary>Removes a group owned by this profile and withdraws its group-specific configuration.</summary>
    /// <param name="name">The exact group name to remove.</param>
    /// <returns><see langword="true"/> when the group existed and was removed; otherwise <see langword="false"/>.</returns>
    /// <remarks>
    /// Removing a group also removes its avatar selection and removes its ID from this profile's
    /// group-scoped disclosure rules. Other allowed group IDs remain intact. Previously returned
    /// references to the removed group become detached objects and no longer affect this profile.
    /// </remarks>
    public bool RemoveGroup(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        if (!_groups.Remove(name, out var group))
            return false;

        _avatars.Remove(GroupAvatarKey(name));

        foreach (var (attributeKey, rule) in _rules.ToArray())
        {
            if (rule.Scope != DisclosureScope.Group || !rule.AllowedGroups.Contains(group.Id))
                continue;

            var remainingGroups = new HashSet<ProfileId>(rule.AllowedGroups);
            remainingGroups.Remove(group.Id);
            _rules[attributeKey] = new DisclosureRule(
                rule.AttributeKey,
                rule.Scope,
                allowedGroups: remainingGroups,
                representationOverride: rule.RepresentationOverride);
        }

        return true;
    }

    /// <summary>Adds a relationship owned by this profile.</summary>
    public Profile AddRelationship(ProfileRelationship relationship)
    {
        ArgumentNullException.ThrowIfNull(relationship);
        if (relationship.Subject != Id)
            throw new ArgumentException("The relationship subject must be this profile.", nameof(relationship));

        _relationships.Add(relationship);
        return this;
    }

    /// <summary>Removes an exact relationship owned by this profile.</summary>
    /// <param name="relationship">The relationship value to remove.</param>
    /// <returns><see langword="true"/> when one matching relationship was removed; otherwise <see langword="false"/>.</returns>
    public bool RemoveRelationship(ProfileRelationship relationship)
    {
        ArgumentNullException.ThrowIfNull(relationship);
        if (relationship.Subject != Id)
            throw new ArgumentException("The relationship subject must be this profile.", nameof(relationship));

        return _relationships.Remove(relationship);
    }

    /// <summary>Excludes an observer from detailed representations.</summary>
    public Profile Exclude(ProfileId observer)
    {
        EnsureInitialized(observer, nameof(observer));
        _excluded.Add(observer);
        return this;
    }

    /// <summary>Removes an observer from the exclusion list.</summary>
    public bool RemoveExclusion(ProfileId observer)
    {
        EnsureInitialized(observer, nameof(observer));
        return _excluded.Remove(observer);
    }

    /// <summary>Selects an avatar for one observer.</summary>
    public Profile SetAvatar(ProfileId observer, string avatar)
    {
        EnsureInitialized(observer, nameof(observer));
        ArgumentException.ThrowIfNullOrWhiteSpace(avatar);
        _avatars[ObserverAvatarKey(observer)] = avatar;
        return this;
    }

    /// <summary>Selects the public/default avatar.</summary>
    public Profile SetPublicAvatar(string avatar)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(avatar);
        _avatars[ProfileAvatarKey] = avatar;
        return this;
    }

    /// <summary>Selects an avatar for members of a group.</summary>
    public Profile SetGroupAvatar(string groupName, string avatar)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(groupName);
        ArgumentException.ThrowIfNullOrWhiteSpace(avatar);
        if (!_groups.ContainsKey(groupName))
            throw new KeyNotFoundException($"Group '{groupName}' does not exist.");

        _avatars[GroupAvatarKey(groupName)] = avatar;
        return this;
    }

    /// <summary>Removes an observer-specific avatar selection and restores the next fallback.</summary>
    /// <param name="observer">The initialized observer whose avatar selection should be removed.</param>
    /// <returns><see langword="true"/> when a selection was removed; otherwise <see langword="false"/>.</returns>
    public bool RemoveAvatar(ProfileId observer)
    {
        EnsureInitialized(observer, nameof(observer));
        return _avatars.Remove(ObserverAvatarKey(observer));
    }

    /// <summary>Removes the public/default avatar selection.</summary>
    /// <returns><see langword="true"/> when a selection was removed; otherwise <see langword="false"/>.</returns>
    public bool RemovePublicAvatar() => _avatars.Remove(ProfileAvatarKey);

    /// <summary>Removes the avatar selection for an existing group.</summary>
    /// <param name="groupName">The exact name of an existing group.</param>
    /// <returns><see langword="true"/> when a selection was removed; otherwise <see langword="false"/>.</returns>
    /// <exception cref="KeyNotFoundException">The named group does not exist.</exception>
    public bool RemoveGroupAvatar(string groupName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(groupName);
        if (!_groups.ContainsKey(groupName))
            throw new KeyNotFoundException($"Group '{groupName}' does not exist.");

        return _avatars.Remove(GroupAvatarKey(groupName));
    }

    /// <summary>Creates the observer-specific representation.</summary>
    public ProfileRepresentation RepresentTo(ProfileId observer, IReadOnlySet<ProfileId>? observerGroups = null)
    {
        EnsureInitialized(observer, nameof(observer));
        if (observerGroups is not null)
        {
            foreach (var groupId in observerGroups)
                EnsureInitialized(groupId, nameof(observerGroups));
        }

        var effectiveGroups = observerGroups is null
            ? new HashSet<ProfileId>()
            : new HashSet<ProfileId>(observerGroups);

        // Membership recorded on this profile is authoritative for its own groups.
        // Hosts may add trusted external group memberships through observerGroups.
        foreach (var group in _groups.Values)
        {
            if (group.Contains(observer))
                effectiveGroups.Add(group.Id);
        }

        if (_excluded.Contains(observer))
            return new ProfileRepresentation(Id, null, "anonymous", new Dictionary<string, object?>());

        var claims = new Dictionary<string, object?>(StringComparer.Ordinal);
        foreach (var (key, claim) in _claims)
        {
            if (_rules.TryGetValue(key, out var rule) && rule.Allows(observer, effectiveGroups))
                claims[key] = rule.RepresentationOverride ?? claim.Value;
        }

        return new ProfileRepresentation(
            Id,
            ResolveDisplayName(observer, effectiveGroups),
            ResolveAvatar(observer, effectiveGroups),
            claims);
    }

    private string ResolveAvatar(ProfileId observer, HashSet<ProfileId> observerGroups)
    {
        if (_avatars.TryGetValue(ObserverAvatarKey(observer), out var direct)) return direct;

        foreach (var group in _groups.Values)
        {
            if (observerGroups.Contains(group.Id) && _avatars.TryGetValue(GroupAvatarKey(group.Name), out var groupAvatar))
                return groupAvatar;
        }

        return _avatars.TryGetValue(ProfileAvatarKey, out var fallback) ? fallback : "anonymous";
    }

    private string? ResolveDisplayName(ProfileId observer, IReadOnlySet<ProfileId> observerGroups)
    {
        if (!_rules.TryGetValue("display-name", out var rule) || !rule.Allows(observer, observerGroups))
            return null;

        return rule.RepresentationOverride ?? DisplayName;
    }

    private static void EnsureInitialized(ProfileId id, string parameterName)
    {
        if (id.Value == Guid.Empty)
            throw new ArgumentException("Profile IDs must be initialized.", parameterName);
    }

    private static string ObserverAvatarKey(ProfileId observer) => $"observer:{observer.Value:D}";
    private static string GroupAvatarKey(string groupName) => $"group:{groupName}";
    private const string ProfileAvatarKey = "profile";
}
