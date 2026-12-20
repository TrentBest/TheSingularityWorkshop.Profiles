# Consuming Profiles

This guide helps application developers add Profiles to an existing .NET 10 application and choose the right boundary for each responsibility. The primary claim/disclosure, group/avatar, assumption/licensing, and private identity-link examples are compile-checked against the package by `ConsumerGuideExamplesTests`. The guide is not a single copy-and-run application; application-specific infrastructure examples remain illustrative.

## What this package gives you

**TheSingularityWorkshop.Profiles** gives an application a small, provider-neutral abstraction for describing **entities and the information those entities choose to expose**.

> A Profile is an abstraction of an entity, not a record from a particular database.

The entity can be:

| ProfileEntityKind | Meaning |
|---|---|
| Individual | A person or individual actor |
| Company | A company or commercial entity |
| Group | A social, functional, or community group |
| Organization | An institution or other organized body |
| Experience | A world, application, service, or interactive experience |
| Agent | A machine or autonomous actor |
| Custom | An application-defined entity |

Your application decides what persistence, authentication, networking, UI, or business rules sit around these abstractions.

## Anonymous Workshop Visitor Passport is not a Profile

The Workshop Visitor Passport defined by [Experiences #87](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/issues/87) is deliberately separate from Profiles. Its first version is visitor-controlled, browser-local journey memory: stable semantic Experience IDs, visit timestamps, and a bounded visit count. It makes no network request and contains no account ID, personal profile, fingerprint, or trusted identity claim.

Do not convert a passport, its storage key, or a visit stamp into a `Profile`, `ProfileId`, external identity binding, authentication signal, authorization input, entitlement, or analytics record. A visit stamp is only a presentation hint. A first-time, paused, unavailable-storage, or cleared passport must not be interpreted as a negative identity assertion.

Experiences owns the passport vocabulary and browser contract; each Experience owns its visit stamp; the destination Experience decides whether a prior trace is presented; the host owns storage, consent, synchronization, and lifecycle. Profiles remains the owner of stable profile identity and private identity links only if a future host introduces an explicitly consented identity relationship. Such a future link would require its own authenticated, authorized, and persisted host flow; it must not be inferred from local journey history.

## Install

Add the package to a .NET 10 project:

~~~bash
dotnet add package TheSingularityWorkshop.Profiles
~~~

The current `development` source builds package candidate `1.0.0`; it has **not** been published. The NuGet feed still lists the historical `0.1.0-alpha.2` prerelease, which targets .NET 8.0. Do not confuse that immutable published artifact with the current .NET 10 source candidate. The next package release must be explicitly authorized.

## Create an entity profile

~~~csharp
using TheSingularityWorkshop.Profiles;

var company = new Profile(
    ProfileEntityKind.Company,
    "Dragonforge Industries");

var experience = new Profile(
    ProfileEntityKind.Experience,
    "Dragonforge Online");

var player = new Profile(
    ProfileEntityKind.Individual,
    "Ari");
~~~

All three use the same domain abstraction. Their surrounding application behavior can be completely different.

## Add micro-data

Claims are intentionally small and independently addressable.

~~~csharp
var language = ProfileAttributeDefinition.Create(
    "language",
    typeof(string),
    "Preferred language.");

player.SetClaim(new ProfileClaim(language, "en-US"));
~~~

The claim exists in the profile, but that does not make it public. A live attribute key also retains its declared CLR type: replacing the value under the same key with a different type is rejected before the aggregate changes. Use a new key for a different live attribute, or remove the old claim first; successful removal withdraws that key's disclosure and licensing permissions.

## Decide what an observer may see

Create or obtain an observer ID from your application's identity layer. The example uses a fresh ID only to demonstrate the API:

~~~csharp
var observerId = ProfileId.New();

player.SetDisclosureRule(
    new DisclosureRule("language", DisclosureScope.Public));

var representation = player.RepresentTo(observerId);

// The configuration calls can also be chained:
var anotherPlayer = new Profile(ProfileEntityKind.Individual, "Morgan")
    .SetClaim(new ProfileClaim(language, "en-GB"))
    .SetDisclosureRule(new DisclosureRule("language", DisclosureScope.Public));
~~~

Available scopes are Private, Public, Group, and Explicit. For an Explicit rule, pass `allowedObservers` (observer IDs); for a Group rule, pass `allowedGroups` (group IDs). These are separate named parameters on purpose: a group ID is not an observer ID, and the API should make that distinction visible in the call site.

Profile-owned groups have an explicit retirement operation. Call `RemoveGroup(name)` on the owning Profile when that audience is no longer valid; it removes the group, its group-avatar selection, and that group's ID from the Profile's group-scoped disclosure rules while preserving other allowed group IDs. Previously returned group references become detached. Trusted host-supplied group context remains independent and can satisfy a rule only when its ID remains in that rule's allow-list.

~~~text
Profile (owned domain information)
   |
   | disclosure policy + observer
   v
ProfileRepresentation
   |
   +-- observer-facing projection
~~~

Do not hand the complete Profile to an untrusted renderer, plugin, or remote application merely because it needs a representation. The representation is the intended handoff object; the consuming application remains responsible for enforcing its own trust and transport boundaries.

## Model relationships

~~~csharp
var employment = new ProfileRelationship(
    company.Id,
    player.Id,
    "employs");
company.AddRelationship(employment);

// Remove that exact relationship when the domain relationship ends.
company.RemoveRelationship(employment);
~~~

The relationship subject must be the profile receiving the relationship. The package does not prescribe every relationship vocabulary; your application can define relationship types appropriate to its domain.

## Remove a claim or withdraw disclosure

Remove a claim when the aggregate should no longer retain that value. This also removes the claim's disclosure rule, so adding a new claim with the same key later does not silently restore old audience permission:

~~~csharp
bool removed = player.RemoveClaim("language");
~~~

`RemoveClaim` returns `true` only when a claim existed and was removed. If the key is absent, it returns `false` without changing any disclosure rule or licensing eligibility that may have been configured in advance for a future claim. When a claim is present, removal also withdraws its disclosure rule and data-license eligibility. This prevents a later claim reusing the key from silently inheriting old permissions.

If the value should remain in the Profile but no observer should receive it, remove only the rule. A claim without a disclosure rule is not included in representations:

~~~csharp
bool ruleRemoved = player.RemoveDisclosureRule("language");
~~~

These operations change the in-memory aggregate. A consuming host remains responsible for persisting the change, propagating it to replicas, and enforcing deletion/retention requirements across other copies.

## Groups

Groups can participate in disclosure and avatar selection. The observer's group memberships must come from your application, not from an untrusted claim supplied by the observer.

~~~csharp
var friends = player.DefineGroup("Friends");
var friendId = ProfileId.New();
friends.Add(friendId);

player.SetGroupAvatar("Friends", "cheshire-cat");
~~~

Groups defined on the profile automatically contribute membership when that profile creates a representation. The optional `observerGroups` argument can add trusted memberships managed by the host. Group rules use group IDs as their allowed audience; do not derive those IDs from untrusted observer input.

## Assumptions

An Experience can ask whether a proposition is satisfied without making every consumer handle the underlying value directly. This example assumes the profile has an integer `age` claim and uses a guarded lookup:

~~~csharp
var adult = new AssumptionDefinition(
    "age-21-plus",
    "The profile represents someone aged 21 or older.",
    p => (int)p.Claims["age"].Value >= 21);

var result = new ProfileAssumptionResolver()
    .Resolve(player, adult);
~~~

Possible outcomes are Satisfied, NotSatisfied, and Unknown. In this example, a missing `age` key raises `KeyNotFoundException`, which the default resolver maps to Unknown. This example assumes that any present `age` claim has an integer value.

For sensitive or legally consequential propositions, put trusted verification above the Profiles domain. The core does not turn self-declared information into legal authority.

## Canonical identity and personas

One owner can maintain separate profiles for different contexts:

~~~text
Canonical Profile
       |
       +--> personal profile
       +--> publisher profile
       +--> commercial profile
       +--> experience identity
~~~

Use `ProfileIdentityLink` and `ProfileIdentityLinkStore` in trusted infrastructure that needs to know about those private relationships. The in-memory store supports adding a link and removing that exact link value when the host authorizes an unlink; removing one link kind does not remove another kind between the same profiles. Ordinary representations do not emit the link. The store is not durable, authenticated, or thread-safe infrastructure.

## Data licensing

Disclosure and licensing are deliberately separate concepts.

~~~csharp
var policy = new ProfileDataLicensePolicy
{
    Enabled = true
};

policy.Allow("language");
~~~

This says that the owner has opted into licensing that attribute. It does not create a sale, buyer, price, payment, or legal authorization. A marketplace or transaction layer must handle those concerns.

## Access records

Applications can create an access event without making Profiles responsible for persistence:

~~~csharp
var access = new ProfileAccessRecord(
    player.Id,
    observerId,
    DateTimeOffset.UtcNow);
~~~

Pass the record to your application's implementation of `IProfileAccessRecorder`, and persist it according to your application's retention and access policy. Profiles defines the boundary; it does not supply an audit database.

## Persistence

Profiles intentionally has no database dependency. You can put the domain objects behind an in-memory store, files, object storage, a service, a Warehouse adapter, or another persistence system. The choice belongs to the consuming application.

## Authentication

Profiles is not an authentication provider. It now provides a small contract for mapping a profile to a provider-qualified external identity, but the contract does not authenticate the external principal or validate ownership.

~~~csharp
var profile = new Profile(ProfileEntityKind.Individual, "Ari");
var externalIdentity = new ExternalIdentityReference(
    "https://identity.example.test",
    "provider-subject-123");

var binding = new ProfileExternalIdentityBinding(profile.Id, externalIdentity);
~~~

Create a binding only after trusted authentication integration has established the external principal and authorized the mapping. Store and protect it in infrastructure you control. Do not use an email address as a universal identity key, and do not treat a binding as permission to access a profile or perform an action.

~~~text
Authentication credentials
        |
        v
Authenticated principal
        |
        v
Profiles identity boundary
        |
        v
Profile / representation / policy
~~~

Credentials, tokens, provider SDKs, and authentication protocols belong outside this package. A Profile ID is a domain identifier, not proof that a caller owns that identity.

## Privacy boundary

Treat Profile as the owner's domain object and ProfileRepresentation as the observer-facing projection. This separation makes it possible for an application to render, transmit, or cache a representation without automatically giving that consumer the complete underlying profile. It does not replace authentication, authorization, secure transport, or application-level threat modelling.

## What Profiles does not do

Profiles is intentionally not a user database, authentication provider, identity provider, payment processor, marketplace, accounting system, renderer, communications transport, legal compliance engine, jurisdiction engine, or cloud persistence provider. Those are integration boundaries above or beside the domain package.

## Recommended integration pattern

~~~text
             Authentication
                    |
                    v
              Identity layer
                    |
                    v
             +--------------+
             |   Profiles   |
             +--------------+
              /     |      \
             /      |       \
        Storage   Policy   Verification
           |        |          |
           +--------+----------+
                    |
                    v
                Experience
                    |
          +---------+---------+
          |                   |
     Representation       Assumption
          |                   |
       Renderer         Experience logic
~~~

Keep the Profiles package small. Add application-specific adapters rather than turning the domain package into the application.

## Responsibility and consumer integration matrix

Profiles is a domain dependency, not an application-wide identity or security service. Keep each integration at the narrowest boundary that needs it.

| Component / consumer | Owns | Profiles handoff | Must not be delegated to Profiles |
|---|---|---|---|
| Profiles | Stable opaque `ProfileId`, entity/profile semantics, claims, disclosure rules, relationships, private identity-link and external-binding contracts, observer projections, assumption outcomes, exposure metadata, access-record shape, opt-in data-license eligibility | The provider-neutral domain types and explicitly requested `ProfileRepresentation` | Authentication, authorization enforcement, durable storage, trusted observer/group context, transport, rendering, legal authority, transactions |
| Application host / AnyApp | Authenticated principal, session, account-link authorization, persona selection, trusted observer and group context, operation authorization, persistence adapters, lifecycle and audit retention | Resolve a trusted provider subject to a `ProfileId`; create the selected observer projection; pass a purpose-specific DTO onward | Treating a ProfileId or binding as a credential; passing a raw Profile or private links to a consumer |
| CiAi | Licensee entitlement, ADP admission, capacity and repository-enrollment policy | Receive only the stable licensee `ProfileId` or the minimum explicitly allowlisted identity projection required by its own contract | Receiving a full Profile, unrelated claims, provider credentials, or deciding authentication |
| FSM_Execution | Workflow acceptance, scheduling, execution lifecycle, and authoritative run outcomes | Consume only host-approved workflow configuration or identity context required by the run | Becoming an identity provider, profile database, or authorization authority merely because a workflow has a user |
| StoryBuilder | Canonical authored story, scene/beat records, narrative continuity, and authored-edition provenance | Use a publisher/author attribution projection only where an explicit authored contract calls for it | Treating fictional characters as real account identities or making Profiles the story-canon store |
| Experiences / Renderer / Visualize / GUI | Experience artifacts and runtime interaction; rendering and presentation of approved semantic data | Render an approved immutable DTO or observer representation supplied by the host | Owning canonical identity, authenticating users, inferring private links, or treating disclosure as operation authorization |
| CreatorNetwork / publication services | Publication workflow, rights and serving policy, audience authorization, and platform lifecycle | Use a minimal publisher/persona attribution projection where required | Treating public disclosure as permission to publish, monetize, or serve content |

The names above describe responsibility boundaries, not automatic package integrations. Consumer repositories own their adapters and acceptance tests; Profiles remains independently usable and does not acquire dependencies on those consumers.

### Trusted host flow

A typical request should follow this order. The application host supplies the trust decisions and persistence; Profiles supplies the domain mapping and projection primitives.

1. **Authenticate first.** The host validates the credential with its chosen identity provider and establishes an authenticated principal. A caller-supplied `ExternalIdentityReference` is not authentication.
2. **Resolve the mapping.** After authorizing account-link access, the host looks up the provider-qualified issuer/subject in its durable `IProfileExternalIdentityBindingStore` implementation. The store contract requires atomic uniqueness for an external identity; the host remains responsible for canonicalization, authenticated writes, provenance, revocation history, and audit retention.
3. **Select the context.** The host chooses the applicable persona and establishes trusted observer and group IDs. Do not accept observer identity or group membership from an untrusted request body.
4. **Project deliberately.** Call `Profile.RepresentTo(observerId, trustedObserverGroups)` only after the host has loaded the intended Profile and selected the trusted context. Map only the fields needed by the receiving consumer into a purpose-specific DTO. Do not serialize the raw Profile, private identity links, external bindings, arbitrary claims, or access records.
5. **Authorize the operation independently.** The host or owning service checks whether this principal may perform the requested operation. A successful representation only describes what information the projection contains; it does not grant access to an endpoint, tool, workflow, or resource.
6. **Record and persist explicitly.** If the application requires an access event, create a `ProfileAccessRecord` and pass it to the host's `IProfileAccessRecorder` implementation. Persist profile changes, mappings, access records, and lifecycle/audit information through host-owned infrastructure.

This is an integration recipe, not a bundled authentication or authorization pipeline. The package deliberately cannot prove that the host performed these steps correctly.

### Provider-neutral host example

The following is intentionally **host pseudocode**, not a Profiles API or a required host interface. The `host.*` operations are implemented by the consuming application; their provider, database, and authorization technology are deliberately unspecified. The example shows the order and the narrow data handoff:

~~~csharp
// Host authenticates the request and resolves its trusted provider mapping.
var principal = await host.AuthenticateAsync(request);
var profileId = await host.ResolveAuthorizedProfileIdAsync(principal);
var profile = await host.LoadProfileAsync(profileId);

// Host supplies trusted observer/group context and selects the persona.
var observerId = host.GetTrustedObserverId(principal);
var trustedGroups = host.GetTrustedObserverGroups(principal);
var representation = profile.RepresentTo(observerId, trustedGroups);

// Construct an allow-listed DTO for this one consumer and purpose.
var dto = new PublisherSummary(
    profileId,
    representation.DisplayName,
    representation.Avatar);

// Disclosure does not authorize the operation. Check it independently.
await host.AuthorizeAsync(principal, "publisher-summary.read", profileId);
await host.RecordProfileAccessAsync(new ProfileAccessRecord(
    profileId, observerId, DateTimeOffset.UtcNow));

return dto;
~~~

The DTO fields above are illustrative; choose only fields actually present in the representation and required by the receiving contract. The host must also define failure handling, concurrency, persistence, and audit retention. In particular, do not treat this example as proof that the caller may access the profile merely because a mapping was found or a representation was created.

## Composing with HeadlessAi

A host may use [TheSingularityWorkshop.HeadlessAi](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi) for headless agent execution and Profiles for domain identity or observer-specific persona representation. Keep the packages independently usable: HeadlessAi core need not depend on Profiles. The host can pass only the profile representation needed for a task, then separately enforce tool access, data access, and other permissions. Profile claims are descriptive input, not authorization grants.

## Mutable objects and safe sharing

Profiles' domain objects are intentionally usable as in-process mutable models. They are not thread-safe concurrent containers:

- Configure a `Profile` and its groups under one owning context. Do not mutate them while another request or thread is calling `RepresentTo` or enumerating their collections.
- `Claims`, `Groups`, and `Relationships` are read-only views over live collections, not frozen snapshots. Some other collection properties return defensive structural copies; check the type's XML documentation rather than assuming every `IReadOnly*` property has the same snapshot behavior.
- `ProfileRepresentation` copies the claims dictionary so later dictionary edits do not alter its structure. It does not deep-clone arbitrary claim values: mutable objects stored as claim values remain shared references. Prefer immutable claim value types/objects and treat them as immutable after creating the claim.
- The package does not add locks, transaction semantics, durable persistence, or cross-process consistency. If a host shares objects between concurrent operations, it must provide synchronization or publish host-created immutable snapshots.

Read-only collection interfaces prevent callers from changing a collection through that interface; they do not imply thread safety, deep immutability, or authorization.

## Further reading

- [How-to guide](HOW_TO.md) — task-oriented recipes for common profile operations.
- [Theory](THEORY.md) — the mental model behind entity abstraction, micro-data, and observer-specific disclosure.
- [Architecture](ARCHITECTURE.md) — ownership, dependency direction, and integration seams.
- [Privacy model](PRIVACY.md) — the privacy principles represented by the domain, not a legal-compliance guarantee.
- [API map](API.md) — a conceptual map of public types; XML API documentation remains authoritative for member details.
- [Publishing checklist](PUBLISHING.md) — package metadata and the explicit release boundary.

---

**The Singularity Workshop — Tools for the curious, the bold, and the systemically inclined.**
