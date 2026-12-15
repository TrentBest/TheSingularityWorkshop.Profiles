<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" /></a></p>

# Profiles — source-backed interaction sequences

## 01 — What

This page describes three workflows that cross public Profiles contracts: observer-specific representation, assumption resolution, and explicit access-record handoff. The diagrams are hand-authored from the current `development` source; they are not runtime traces or generated call graphs.

## 02 — Why

Class diagrams show ownership and type relationships, but they do not show the order in which a host supplies context, the domain evaluates policy, and a result is returned. These sequences make the boundaries and failure semantics visible.

## 03 — How

### SEQ-PROFILE-01 — Build an observer-specific representation

**Entry point:** `Profile.RepresentTo(ProfileId observer, IReadOnlySet<ProfileId>? observerGroups)` in [Profile.cs](../../Profile.cs).

```mermaid
sequenceDiagram
    autonumber
    participant Host as Host / caller
    participant Profile as Profile
    participant Group as ProfileGroup
    participant Rule as DisclosureRule
    participant Projection as ProfileRepresentation

    Host->>Profile: RepresentTo(observer, observerGroups)
    Profile->>Profile: Validate observer and supplied group IDs
    Profile->>Profile: Copy supplied groups into effectiveGroups
    loop Each profile-owned group
        Profile->>Group: Contains(observer)
        Group-->>Profile: membership
        opt observer is a member
            Profile->>Profile: Add group.Id to effectiveGroups
        end
    end
    alt observer is excluded
        Profile->>Projection: new ProfileRepresentation(Id, null, "anonymous", empty claims)
        Projection-->>Host: anonymous projection
    else observer is not excluded
        loop Each stored claim
            Profile->>Rule: Allows(observer, effectiveGroups)
            alt matching rule allows
                Rule-->>Profile: true
                Profile->>Profile: Select RepresentationOverride or claim.Value
            else no rule or denied
                Rule-->>Profile: false / no matching rule
                Profile->>Profile: Omit claim
            end
        end
        Profile->>Profile: Resolve display name and avatar
        Profile->>Projection: new ProfileRepresentation(...)
        Projection->>Projection: Copy claims into read-only dictionary
        Projection-->>Host: observer-specific projection
    end
```

**Source-grounded behavior and alternatives**

- Uninitialized observer or supplied group IDs are rejected before projection.
- Group memberships recorded on the profile are added to the effective group set; supplied groups are trusted host context and are not authenticated by Profiles.
- Exclusion short-circuits normal disclosure and returns the stable profile ID, null display name, `anonymous` avatar, and no claims.
- A claim without a matching rule is omitted. A matching rule may deny it or substitute `RepresentationOverride` for the stored value.
- Display name is resolved separately through the `display-name` rule. Avatar resolution follows observer-specific, matching-group, public/default, then anonymous precedence.
- The returned representation copies the claims dictionary structure, but does not deep-clone arbitrary claim payload objects.

**Failure boundary:** exceptions from ID validation or underlying collection operations are not converted into an anonymous result. This sequence describes the method's ordinary successful and excluded paths, not every possible exception.

### SEQ-ASSUMPTION-01 — Resolve a proposition against a profile

**Entry point:** `ProfileAssumptionResolver.Resolve(Profile, AssumptionDefinition)` in [Assumptions.cs](../../Assumptions.cs).

```mermaid
sequenceDiagram
    autonumber
    participant Experience as Host / experience
    participant Resolver as ProfileAssumptionResolver
    participant Definition as AssumptionDefinition
    participant Profile as Profile

    Experience->>Resolver: Resolve(profile, assumption)
    Resolver->>Resolver: Validate non-null arguments
    Resolver->>Definition: Resolver(profile)
    Definition->>Profile: Evaluate application predicate
    alt predicate returns true
        Profile-->>Definition: true
        Definition-->>Resolver: true
        Resolver-->>Experience: Satisfied, label "predicate-returned-true"
    else predicate returns false
        Profile-->>Definition: false
        Definition-->>Resolver: false
        Resolver-->>Experience: NotSatisfied
    else predicate throws KeyNotFoundException or InvalidOperationException
        Profile--xDefinition: exception
        Definition--xResolver: exception
        Resolver-->>Experience: Unknown
    end
```

**Source-grounded behavior and alternatives**

- The supplied predicate receives the original `Profile`, not a filtered `ProfileRepresentation`; it may inspect raw claims.
- `KeyNotFoundException` and `InvalidOperationException` map to `Unknown`.
- Other exception types propagate; the resolver does not catch every failure.
- The `predicate-returned-true` label records only the predicate result. The resolver cannot infer whether the predicate used profile claims, external evidence, or host policy; the label is not evidence provenance or independent verification.
- Consumers needing a strict distinction must inspect `AssumptionResult.Kind`; `IsSatisfied` is true only for `Satisfied`.

### SEQ-ACCESS-01 — Submit an explicit access record

**Entry point:** the host composes `Profile.RepresentTo` with `IProfileAccessRecorder.Record(ProfileAccessRecord)`; the package does not automatically connect these operations. See [Profile.cs](../../Profile.cs) and [ProfileAccessLog.cs](../../ProfileAccessLog.cs).

```mermaid
sequenceDiagram
    autonumber
    participant Host as Trusted host / caller
    participant Profile as Profile
    participant Projection as ProfileRepresentation
    participant Recorder as IProfileAccessRecorder
    participant Store as Host-owned recorder implementation

    Host->>Profile: RepresentTo(observer, trustedGroups)
    Profile->>Profile: Evaluate disclosure and exclusion
    Profile->>Projection: Construct copied projection
    Projection-->>Host: ProfileRepresentation
    Note over Host: Host decides whether this event meets its access-recording policy
    Host->>Host: Create ProfileAccessRecord(profile.Id, observer, trustedTimestamp)
    Host->>Recorder: Record(accessRecord)
    Recorder->>Store: Host-defined handling / persistence
    Note over Store: Durability, retention, ordering and tamper resistance are not provided by Profiles
```

**Source-grounded behavior and alternatives**

- `Profile.RepresentTo` has no recorder dependency and emits no access event by itself.
- The host explicitly constructs a record containing only the initialized profile ID, observer ID, and caller-supplied timestamp, then submits it to the recorder contract.
- The recorder interface does not prescribe persistence, ordering, retention, retry, tamper resistance, or failure handling. Those are host-owned policies and implementation guarantees.
- A successful projection and a successfully recorded access event are separate outcomes; the host must define what happens if recording fails after a representation has already been produced.
- The fixture's in-memory recorder demonstrates the handoff only. It is not a durable audit service.

### SEQ-CLAIM-01 — Remove a claim without leaking stale policy

**Entry point:** `Profile.RemoveClaim(string attributeKey)` in [Profile.cs](../../Profile.cs), with owner policy withdrawal through [ProfileDataLicensePolicy.Disallow](../../ProfileDataLicensePolicy.cs).

```mermaid
sequenceDiagram
    autonumber
    participant Consumer as Host / domain consumer
    participant Profile as Profile
    participant Claims as Profile claim collection
    participant Rules as Disclosure rules
    participant Licensing as DataLicensePolicy

    Consumer->>Profile: RemoveClaim(attributeKey)
    Profile->>Profile: Validate non-empty key
    Profile->>Claims: Remove(attributeKey)
    alt no claim existed
        Claims-->>Profile: false
        Note over Profile,Licensing: No disclosure or licensing state is changed
        Profile-->>Consumer: false
    else existing claim removed
        Claims-->>Profile: true
        Profile->>Rules: Remove(attributeKey)
        Profile->>Licensing: Disallow(attributeKey)
        Profile-->>Consumer: true
    end
```

**Source-grounded behavior and alternatives**

- The key is validated before the aggregate is touched.
- A missing claim is a strict no-op: the method returns `false` and preserves any disclosure or licensing policy deliberately configured before the claim exists.
- Successful removal withdraws the matching disclosure rule and licensing allow-list entry before the key can be reused.
- `RemoveDisclosureRule` is a separate operation: it retains the claim and does not withdraw licensing eligibility.
- `SetClaim` rejects a replacement that changes the declared CLR type while the original key is live. Removing the old claim first permits deliberate reintroduction with a different type and no inherited policy.

**Regression evidence:** `RemovingClaimAlsoRemovesItsDisclosureRule`, `RemovingMissingClaimDoesNotWithdrawConfiguredFuturePermissions`, `ReplacingClaimWithDifferentValueTypeIsRejectedWithoutChangingPermissions`, and `RemovedClaimKeyCanBeReintroducedWithDifferentTypeWithoutOldPermissions` in [ProfileTests.cs](../../tests/TheSingularityWorkshop.Profiles.Tests/ProfileTests.cs).

### SEQ-GROUP-01 — Retire a profile-owned disclosure group

**Entry point:** `Profile.RemoveGroup(string name)` in [Profile.cs](../../Profile.cs).

```mermaid
sequenceDiagram
    autonumber
    participant Consumer as Host / domain consumer
    participant Profile as Profile
    participant Groups as Profile-owned groups
    participant Avatars as Avatar selections
    participant Rules as Disclosure rules

    Consumer->>Profile: RemoveGroup(name)
    Profile->>Profile: Validate non-empty name
    Profile->>Groups: Remove(name, out group)
    alt group did not exist
        Groups-->>Profile: false
        Profile-->>Consumer: false
    else group existed
        Groups-->>Profile: removed group and stable ID
        Profile->>Avatars: Remove group avatar selection
        loop Each current disclosure rule
            opt Group rule allows removed group ID
                Profile->>Rules: Replace rule without removed group ID
                Note over Profile,Rules: Other allowed group IDs and rule override are retained
            end
        end
        Profile-->>Consumer: true
    end
```

**Source-grounded behavior and alternatives**

- Removing a missing group returns `false` without changing avatar or disclosure state.
- Removing an existing group also removes its group-avatar selection and withdraws that group's ID from each group-scoped rule owned by this Profile.
- Other allowed group IDs and the rule's representation override are retained. If no allowed group remains, the rule remains a group rule that allows no observer.
- A previously returned `ProfileGroup` reference becomes detached; mutating it no longer changes this Profile. Defining the same name later creates a new group identity.
- Separately supplied host group context is not owned by this Profile and is not modified. It can satisfy a rule only if its ID remains in that rule's allow-list.

**Regression evidence:** `RemovingGroupWithdrawsItsDisclosureAndAvatarConfiguration` and `DefiningAnExistingGroupPreservesItsMembership` in [ProfileTests.cs](../../tests/TheSingularityWorkshop.Profiles.Tests/ProfileTests.cs). The former asserts removal of the owned group ID and avatar while retaining unrelated allowed group IDs.

## 04 — See it in a minute

| Workflow | Implementation | Test evidence |
|---|---|---|
| Observer-specific projection | [Profile.RepresentTo](../../Profile.cs), [DisclosureRule.Allows](../../Disclosure.cs), [ProfileRepresentation](../../ProfileRepresentation.cs) | [ProfileTests.cs](../../tests/TheSingularityWorkshop.Profiles.Tests/ProfileTests.cs) — disclosure, exclusion, overrides, display name, group membership |
| Assumption resolution | [ProfileAssumptionResolver.Resolve](../../Assumptions.cs) | [ConsumerGuideExamplesTests.cs](../../tests/TheSingularityWorkshop.Profiles.Tests/ConsumerGuideExamplesTests.cs) — satisfied path; no dedicated resolver exception matrix was found in the inspected test project |
| Explicit access-record handoff | [ProfileAccessRecord](../../ProfileAccessLog.cs), [IProfileAccessRecorder](../../ProfileAccessLog.cs); host composes this with [Profile.RepresentTo](../../Profile.cs) | [ProfileTests.cs](../../tests/TheSingularityWorkshop.Profiles.Tests/ProfileTests.cs) — record identity invariants and explicit host submission; no production recorder is supplied |

Test links identify existing assertions, not a claim that every branch in the sequence is tested. The access-record sequence is source-backed and its explicit-submission behavior is covered by the named test; no production recorder is supplied. No tests were run while authoring this page.

## 05 — Choose your next step

- [Profile target-centered UML](ProfileTypeUML.md) for the aggregate's structural neighborhood and use cases.
- [ProfileClaim target-centered UML](ProfileClaimUML.md) for claim storage, metadata, and disclosure.
- [Architecture](../ARCHITECTURE.md) for domain and host responsibility boundaries.
- [Privacy model](../PRIVACY.md) for the limits of disclosure, assumptions, and enforcement.

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop" width="200" /></p>
