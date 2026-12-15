<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" /></a></p>

# IProfileExternalIdentityBindingStore

## 01 — What

`IProfileExternalIdentityBindingStore` is the provider-neutral persistence contract for mapping a provider-qualified external identity to a stable Profiles `ProfileId`.

**Declaration:** public interface. Implementations are supplied by trusted host infrastructure.

## 02 — Why

A host needs to resolve an authenticated external subject to the same domain identity across sessions and providers without making Profiles depend on an authentication SDK, database, or transport.

The interface does not authenticate callers, prove ownership, authorize account linking, grant entitlements, or establish that a provider assertion is trustworthy.

## 03 — How

- `TryAddAsync` must atomically enforce uniqueness for the issuer/subject pair across concurrent writers. It returns false rather than replacing an existing mapping, even if the requested target profile differs.
- `FindByExternalIdentityAsync` resolves one mapping or returns null.
- `FindByProfileAsync` returns all mapped external identities, or an empty list. Ordering is implementation-defined. It rejects an uninitialized/default `ProfileId` with `ArgumentException`; malformed identity input must not be silently reported as an empty result.
- `RemoveAsync` unlinks the mapping. The host owns revocation/audit history and any recovery policy.
- Reference-type inputs (`binding` and `externalIdentity`) must be non-null. The store methods throw `ArgumentNullException` for null inputs before accessing the store.
- All operations accept cancellation tokens. Implementations must honor cancellation before accessing the store and propagate cancellation and storage failures rather than treating failures as successful lookups.

Production adapters must use durable storage and protect the mapping data with appropriate access controls. The contract itself is not a durable adapter and does not provide transaction coordination with other host or CiAi operations.

**Lifecycle/provenance limitation:** the current binding and store contracts expose no verification provenance or explicit active/revoked/unverified status. `RemoveAsync` removes the active lookup mapping; it does not return a revocation record or define audit retention. A host that needs those semantics must retain them in its own durable journal and fail closed when a mapping is absent, invalidated, or ambiguous. Do not treat successful lookup as independent proof that the original authentication or account-link authorization remains valid.

Source: [IProfileExternalIdentityBindingStore.cs](../../IProfileExternalIdentityBindingStore.cs).

## 04 — See it in a minute

```csharp
ExternalIdentityReference external =
    new(validatedIssuer, validatedSubject);

// The host has authenticated the principal and authorized disclosure
// before asking its trusted store to resolve the mapping.
ProfileExternalIdentityBinding? binding =
    await bindingStore.FindByExternalIdentityAsync(external, cancellationToken);

if (binding is null)
{
    // Deny or begin an explicitly authorized account-linking flow.
    // Do not silently create a mapping during ordinary sign-in.
}
else
{
    ProfileId stableProfileId = binding.ProfileId;
    // Pass only the allowlisted licensee identity to CiAi.
}
```

The issuer and subject must come from the validated authentication result, not untrusted request fields. Profiles treats both as opaque strings and does not normalize them; host code must apply provider-appropriate canonicalization consistently before constructing references and storing them. CiAi independently owns entitlement and ADP admission decisions.

## 05 — Choose your next step

- [External identity reference](ExternalIdentityReference.md)
- [Profile external identity binding](ProfileExternalIdentityBinding.md)
- [Profiles architecture](../ARCHITECTURE.md)
- [Host integration requirement](https://github.com/TrentBest/TheSingularityWorkshop.Profiles/issues/8)

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop avatar" width="200" /></p>
