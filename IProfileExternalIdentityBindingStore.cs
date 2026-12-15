namespace TheSingularityWorkshop.Profiles;

/// <summary>
/// Persistence boundary for provider-qualified external identity mappings.
/// </summary>
/// <remarks>
/// Implementations are supplied by trusted host infrastructure. <see cref="TryAddAsync"/>
/// must enforce uniqueness of an external identity atomically across concurrent callers:
/// one exact issuer/subject pair may resolve to at most one profile. The reference values are opaque strings; host code must apply provider-appropriate canonicalization before constructing the reference because Profiles does not normalize them. A failed insert must not
/// overwrite an existing mapping. The store does not authenticate callers or authorize
/// mapping changes; the host must do both before calling it.
///
/// Production implementations must use durable storage. Removal unlinks a mapping; hosts
/// that require revocation history, provenance, or recovery must retain that audit information
/// in their own persistence boundary.
/// </remarks>
public interface IProfileExternalIdentityBindingStore
{
    /// <summary>
    /// Atomically adds a mapping if the external identity is not already bound.
    /// </summary>
    /// <param name="binding">Mapping previously authorized by trusted host code.</param>
    /// <param name="cancellationToken">Cancellation request.</param>
    /// <returns>
    /// <see langword="true"/> when the mapping was added; otherwise <see langword="false"/>
    /// when the external identity already has a mapping, regardless of its target profile.
    /// </returns>
    /// <exception cref="ArgumentNullException"><paramref name="binding"/> is null.</exception>
    ValueTask<bool> TryAddAsync(
        ProfileExternalIdentityBinding binding,
        CancellationToken cancellationToken = default);

    /// <summary>Finds the profile mapped to an external identity, or null when absent.</summary>
    /// <param name="externalIdentity">Non-null provider-qualified external identity.</param>
    /// <param name="cancellationToken">Cancellation request.</param>
    /// <exception cref="ArgumentNullException"><paramref name="externalIdentity"/> is null.</exception>
    ValueTask<ProfileExternalIdentityBinding?> FindByExternalIdentityAsync(
        ExternalIdentityReference externalIdentity,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Finds all external identities mapped to a profile. Returns an empty list when none exist.
    /// Ordering is implementation-defined.
    /// </summary>
    /// <param name="profileId">Initialized profile identity to look up.</param>
    /// <param name="cancellationToken">Cancellation request.</param>
    /// <exception cref="ArgumentException">The profile ID is uninitialized.</exception>
    ValueTask<IReadOnlyList<ProfileExternalIdentityBinding>> FindByProfileAsync(
        ProfileId profileId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Removes the mapping for an external identity. Audit and revocation history remain
    /// the responsibility of the host persistence layer.
    /// </summary>
    /// <returns><see langword="true"/> when a mapping was removed; otherwise false.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="externalIdentity"/> is null.</exception>
    ValueTask<bool> RemoveAsync(
        ExternalIdentityReference externalIdentity,
        CancellationToken cancellationToken = default);
}
