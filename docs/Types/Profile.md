<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" /></a></p>

# `Profile`

## 01 — What

`Profile` is a sealed reference type and the central in-memory aggregate for one ecosystem entity. It owns a stable `ProfileId`, an entity kind, an optional display name, claims, disclosure rules, groups, relationships, exclusions, avatar selections, and an independent `ProfileDataLicensePolicy`. It can produce an observer-specific `ProfileRepresentation`.

Source: [Profile.cs](../../Profile.cs).

## 02 — Why

A consuming application needs a reusable semantic object that separates an entity's information from the representation it chooses to disclose. Keeping this aggregate provider-neutral allows different hosts to choose persistence, authentication, transport, rendering, and jurisdiction policy without making those concerns dependencies of the domain model.

The aggregate is intentionally not a user account or a database abstraction.

## 03 — How

### Declaration and ownership

- **Kind:** `public sealed class`.
- **Construction:** `Profile(ProfileEntityKind kind, string? displayName = null)`; validates the enum and creates a new `ProfileId`.
- **Owned mutable state:** claim/rule/avatar/group dictionaries, relationship list, exclusion set, and a per-profile `DataLicensePolicy` instance.
- **Concurrency:** the aggregate is not thread-safe. A host must serialize mutation, `RepresentTo`, and collection enumeration; read-only views do not make concurrent access safe.
- **Licensing boundary:** `DataLicensePolicy` is not part of `RepresentTo`; it does not disclose values or authorize a transaction. The host/marketplace must separately obtain transaction-specific consent and enforce purpose, price, settlement, revocation, and expiry.
- **Read views:** `Claims`, `Groups`, and `Relationships` expose read-only wrappers over the aggregate's live collections; `ExcludedEntities` returns a new set snapshot. The wrappers prevent callers from changing collection structure through these properties, but do not make contained `ProfileClaim` or `ProfileGroup` objects deeply immutable.
- **Mutation:** fluent methods update the aggregate and generally return `this`; `DefineGroup` returns the existing or newly created group.

### Key public members

| Member | Purpose |
|---|---|
| `Id`, `Kind` | Stable identity and entity classification |
| `DataLicensePolicy` | This profile owner's independent opt-in allow-list for potential licensing of selected attributes |
| `DisplayName` | Optional mutable name; disclosure is separately controlled |
| `Claims`, `Groups`, `Relationships` | Read-only collection views |
| `ExcludedEntities` | Snapshot of excluded observer IDs |
| `PublicAttributeKeys`, `IsDisplayNamePublic`, `HasPublicAvatar` | Exposure metadata; public attribute keys include only existing claims with a matching `Public` rule |
| `SetClaim`, `SetDisclosureRule` | Add/replace a claim with the same declared CLR type for an existing key, and configure its audience rule |
| `RemoveClaim` | Remove an existing claim and withdraw its disclosure and licensing policy; a missing claim is a no-op |
| `RemoveDisclosureRule` | Withdraw disclosure policy while retaining the claim; absent rules deny representation |
| `DefineGroup`, `RemoveGroup` | Create/reuse a group or remove its owned membership, avatar, and disclosure references |
| `AddRelationship`, `RemoveRelationship` | Add a relationship or remove one exact owned relationship value |
| `Exclude`, `RemoveExclusion` | Add/remove observer exclusion |
| `SetAvatar`, `SetPublicAvatar`, `SetGroupAvatar` | Configure observer, public, or group avatar selection |
| `RemoveAvatar`, `RemovePublicAvatar`, `RemoveGroupAvatar` | Withdraw a selection and restore the next avatar fallback |
| `RepresentTo` | Produce observer-specific projection |

### Claim-removal lifecycle

`RemoveClaim(key)` returns `false` without changing state when the Profile has no claim under that key. This matters because disclosure rules and the independent licensing allow-list may be configured before a claim is added. When a claim does exist, removal returns `true` and withdraws that key's disclosure rule and licensing eligibility; a later claim reusing the key does not inherit either permission.

### Representation behavior

`RepresentTo(observer, observerGroups)` validates initialized IDs, combines host-supplied group IDs with memberships held by this Profile, then applies the following rules:

1. An excluded observer receives the same ProfileId, null display name, avatar `anonymous`, and an empty claims dictionary.
2. For a non-excluded observer, a claim is included only when it has a disclosure rule and that rule allows the observer/effective groups.
3. The display name has its own special `display-name` rule.
4. Avatar precedence is observer-specific, then a matching profile-defined group avatar, then the public/default avatar, then `anonymous`. When multiple matching profile groups have configured avatars, the first matching group encountered in the profile's group collection wins; do not treat group-avatar selection as a priority-ranking system.

For the exact audience predicates see [DisclosureRule](../API.md) and [Disclosure.cs](../../Disclosure.cs).

### Ownership, mutation, and security boundaries

- `Claims`, `Groups`, and `Relationships` are live read-only views: later mutations through the Profile API are reflected in them. `ExcludedEntities` is different: each access returns an independent snapshot.
- `DefineGroup` returns the existing group when the name is already defined; it does not replace that group's membership. Group membership is managed by the returned `ProfileGroup`. `RemoveGroup(name)` removes the named group from the live `Groups` view, removes its group-avatar selection, and removes that group's ID from this Profile's group-scoped disclosure rules while preserving other allowed group IDs. A previously returned `ProfileGroup` reference becomes detached and no longer contributes membership to this Profile; defining the same name again creates a new group ID.
- `AddRelationship` and `RemoveRelationship` accept only relationships whose `Subject` is this profile's `Id`; removal uses record equality and removes one matching occurrence. The relationship's other endpoint may refer to another profile.
- `RemoveClaim` removes the claim, its disclosure rule, and its data-license allow-list entry for that key, preventing a future claim with the same key from inheriting stale audience or licensing permission. `SetClaim` rejects a replacement that changes the existing key's declared CLR type; use a new key for a different live attribute, or remove the old claim first (which withdraws its disclosure and licensing permissions) before reusing the key with a new type. `RemoveDisclosureRule` is the separate operation for retaining a claim while withdrawing its representation permission; without a rule, the claim is not projected. It does not change licensing eligibility because the claim remains in the aggregate.
- `PublicAttributeKeys` reports existing claims whose matching rule has `DisclosureScope.Public`; a public rule without a corresponding claim is not listed. `IsDisplayNamePublic` checks the separate `display-name` rule.
- Group IDs passed through `observerGroups` are trusted host context. Profiles does not authenticate or validate their provenance.
- The original Profile remains readable to any code that already holds it. A representation does not revoke access to the source object.
- The representation copies its claims dictionary structure, but arbitrary claim values are not deep-cloned. Prefer immutable claim payloads or treat them as immutable after publication.
- A disclosure decision is not encryption, authentication, host authorization enforcement, or a network security boundary.

## 04 — See it in a minute

```csharp
var language = ProfileAttributeDefinition.Create(
    "language", typeof(string), "Preferred language.");

var profile = new Profile(ProfileEntityKind.Individual, "Ari")
    .SetClaim(new ProfileClaim(language, "en-US"))
    .SetDisclosureRule(
        new DisclosureRule("language", DisclosureScope.Public));

var observer = ProfileId.New();
ProfileRepresentation representation = profile.RepresentTo(observer);
```

This example is source-shaped and should be built against the current project before being labelled runtime-verified. The repository's consumer examples are exercised by `ConsumerGuideExamplesTests.cs`.

## 05 — Choose your next step

- [Profile target-centered UML and use cases](../UML/ProfileTypeUML.md)
- [Privacy model](../PRIVACY.md)
- [Consuming guide](../CONSUMING.md)
- [Profile implementation](../../Profile.cs)
- [Profile tests](../../tests/TheSingularityWorkshop.Profiles.Tests/ProfileTests.cs) — includes collection-view behavior, disclosure, group membership, exclusion, avatar precedence and removal/fallback behavior, and relationship ownership.

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop avatar" width="200" /></p>
