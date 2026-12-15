# Profiles How-To Guide

This is a task-oriented recipe collection for the current Profiles source. Snippets are checked against the current source shape, but have not been compiled together as one application. Each recipe is independent unless it says otherwise.

Start with the [consuming guide](CONSUMING.md) for installation and the main identity/disclosure boundary. See [API map](API.md) for the public type vocabulary and [architecture](ARCHITECTURE.md) for responsibility ownership.

## Create common entity types

~~~csharp
using TheSingularityWorkshop.Profiles;

var person = new Profile(ProfileEntityKind.Individual, "Ari");
var company = new Profile(ProfileEntityKind.Company, "Dragonforge Industries");
var guild = new Profile(ProfileEntityKind.Group, "Dragonforge Guild");
var university = new Profile(ProfileEntityKind.Organization, "Northwind Institute");
var world = new Profile(ProfileEntityKind.Experience, "Dragonforge Online");
var bot = new Profile(ProfileEntityKind.Agent, "Forge Assistant");
~~~

All of these are Profiles. The consuming application decides what each entity means operationally.

## Make a claim private

~~~csharp
var person = new Profile(ProfileEntityKind.Individual, "Ari");
var location = ProfileAttributeDefinition.Create("location", typeof(string));

person.SetClaim(new ProfileClaim(location, "Tacoma"));
person.SetDisclosureRule(
    new DisclosureRule("location", DisclosureScope.Private));

var observerId = ProfileId.New();
var representation = person.RepresentTo(observerId);
// The location claim is not included by this Private rule.
~~~

A claim and its disclosure rule are separate: adding a value does not automatically make it public.

## Publish a claim

~~~csharp
var person = new Profile(ProfileEntityKind.Individual, "Ari");
var language = ProfileAttributeDefinition.Create("language", typeof(string));

person.SetClaim(new ProfileClaim(language, "en-US"));
person.SetDisclosureRule(
    new DisclosureRule("language", DisclosureScope.Public));

var representation = person.RepresentTo(ProfileId.New());
// The representation may include the language claim.
~~~

Only the selected claim becomes public under this rule; other claims do not become public by association.

## Give one entity explicit access

~~~csharp
var person = new Profile(ProfileEntityKind.Individual, "Ari");
var trustedObserver = ProfileId.New();
var phone = ProfileAttributeDefinition.Create("phone", typeof(string));

person.SetClaim(new ProfileClaim(phone, "+1-555-0100"));
person.SetDisclosureRule(
    new DisclosureRule(
        "phone",
        DisclosureScope.Explicit,
        allowedObservers: new HashSet<ProfileId> { trustedObserver }));

var allowed = person.RepresentTo(trustedObserver);
var other = person.RepresentTo(ProfileId.New());
// The phone claim is only intended for the trustedObserver.
~~~

Treat the example phone number as fictional sample data. In a real application, the observer ID must come from your trusted identity/authentication boundary.

## Give a group access

~~~csharp
var person = new Profile(ProfileEntityKind.Individual, "Ari");
var siblingId = ProfileId.New();
var sibling = person.DefineGroup("Family");
sibling.Add(siblingId);

var emergencyContact = ProfileAttributeDefinition.Create(
    "emergency-contact",
    typeof(string));
person.SetClaim(new ProfileClaim(emergencyContact, "Contact the family representative"));
person.SetDisclosureRule(
    new DisclosureRule(
        "emergency-contact",
        DisclosureScope.Group,
        allowedGroups: new HashSet<ProfileId> { sibling.Id }));

var representation = person.RepresentTo(
    siblingId,
    new HashSet<ProfileId> { sibling.Id });
~~~

The `allowedGroups` argument contains group IDs, never observer IDs. Membership recorded in a group defined on this profile is included automatically when `RepresentTo` runs. The optional `observerGroups` argument is for additional memberships supplied by trusted host infrastructure; it must never be derived from untrusted observer input.

## Retire a profile-owned disclosure group

~~~csharp
// Withdraw this Profile's membership, group avatar, and group-scoped
// disclosure references for the retired group.
bool removed = person.RemoveGroup("Family");
~~~

The method returns `false` when the exact group name is absent. Any other group IDs in the same disclosure rule remain allowed. A previously retained `ProfileGroup` reference is detached and no longer participates in this Profile's representations.

## Give different observers different avatars

~~~csharp
var person = new Profile(ProfileEntityKind.Individual, "Ari");
var friendId = ProfileId.New();
var vipId = ProfileId.New();

person.SetPublicAvatar("simple-avatar");

var friends = person.DefineGroup("Friends");
friends.Add(friendId);

person.SetGroupAvatar("Friends", "cheshire-cat");
person.SetAvatar(vipId, "formal-portrait");

var publicView = person.RepresentTo(ProfileId.New());
var friendView = person.RepresentTo(
    friendId,
    new HashSet<ProfileId> { friends.Id });
var vipView = person.RepresentTo(vipId);
~~~

Avatar resolution follows the current policy order:

1. observer-specific avatar
2. first matching group avatar
3. public avatar
4. anonymous avatar

The strings are avatar identifiers/values for the consuming renderer; Profiles does not render images.

Avatar choices can also be withdrawn without deleting the observer or group:

~~~csharp
person.RemoveAvatar(vipId);          // falls back to the group, then public avatar
person.RemoveGroupAvatar("Friends"); // falls back to the public avatar
person.RemovePublicAvatar();         // falls back to anonymous
~~~

RemoveAvatar rejects an uninitialized observer ID. RemoveGroupAvatar requires the named group to exist and returns false when that group has no avatar selection. All three removal methods return false when there is no selection to remove.

## Exclude an observer

~~~csharp
var person = new Profile(ProfileEntityKind.Individual, "Ari");
var blockedObserver = ProfileId.New();

person.Exclude(blockedObserver);
var representation = person.RepresentTo(blockedObserver);
~~~

The excluded representation contains the stable profile ID, no display name, the anonymous avatar, and no claims. Because the stable ID remains present, this is pseudonymous rather than anonymous or unlinkable: recipients can correlate representations carrying that ID. If unlinkability is required, the host must avoid exposing the stable ID or provide a recipient-specific pseudonym. This is a domain-level representation rule, not a replacement for network authorization or account security.

## Ask an assumption instead of requesting raw data

~~~csharp
var person = new Profile(ProfileEntityKind.Individual, "Ari");
var age = ProfileAttributeDefinition.Create("age", typeof(int));
person.SetClaim(new ProfileClaim(age, 24));

var adult = new AssumptionDefinition(
    "age-21-plus",
    "The profile represents someone aged 21 or older.",
    p => (int)p.Claims["age"].Value >= 21);

var result = new ProfileAssumptionResolver().Resolve(person, adult);
~~~

If the `age` claim is absent, the dictionary lookup raises `KeyNotFoundException` and the default resolver returns Unknown. This snippet assumes that a present `age` claim has an integer value. For production systems, place trusted verification and authorization around the assumption rather than treating self-declared values as legal proof. A claim's presence or a successful predicate is not itself independent verification.

## Create a private publisher identity

~~~csharp
var canonical = new Profile(
    ProfileEntityKind.Individual,
    "Canonical owner");

var publisher = new Profile(
    ProfileEntityKind.Company,
    "Dragonforge Publishing");

var links = new ProfileIdentityLinkStore();
var publisherLink = new ProfileIdentityLink(
    canonical.Id,
    publisher.Id,
    ProfileIdentityLinkKind.Publisher);
links.Add(publisherLink);

// When the trusted host authorizes unlinking:
links.Remove(publisherLink);
~~~

The link is available to the trusted identity layer. It is not emitted by `RepresentTo`. `Remove` deletes the exact link record and reports whether it was present. Protect the link store as sensitive identity-resolution data; this in-memory collection does not provide persistence or host authorization.

## Opt into data licensing

~~~csharp
var policy = new ProfileDataLicensePolicy
{
    Enabled = true
};

policy.Allow("language");

if (policy.CanLicense("language"))
{
    // Hand the explicit licensing decision to a marketplace/transaction layer.
}
~~~

Profiles does not create or settle the sale. A separate system must define the buyer, purpose, terms, price, consent record, revocation behavior, and transaction lifecycle.

## Produce a public exposure report

~~~csharp
var person = new Profile(ProfileEntityKind.Individual, "Ari");
var language = ProfileAttributeDefinition.Create("language", typeof(string));
person.SetClaim(new ProfileClaim(language, "en-US"));
person.SetDisclosureRule(new DisclosureRule("language", DisclosureScope.Public));

var report = ProfilePublicDataReporter.Create(person);
foreach (var key in report.PublicAttributes)
{
    Console.WriteLine(key);
}
~~~

The report contains metadata about exposure, not the private values themselves.

## Record access

~~~csharp
var person = new Profile(ProfileEntityKind.Individual, "Ari");
var observerId = ProfileId.New();
var record = new ProfileAccessRecord(
    person.Id,
    observerId,
    DateTimeOffset.UtcNow);

// Send record to your application's IProfileAccessRecorder implementation.
~~~

The consuming system owns the recorder implementation, retention policy, and persistence. Profiles does not create an audit database.

## Build a creator-defined business ecosystem

Profiles can describe entities around a creator's software without becoming that software's business model.

~~~text
Company
   |
   +-- owns --> Experience
   |
   +-- employs --> Individuals
   |
   +-- operates --> Groups
   |
   +-- publishes --> Products / services
~~~

Economy, MicroBundles, Experiences, and other Workshop packages may reference Profiles rather than invent competing identity models. Those integrations should be treated as design opportunities unless a specific adapter or working integration is documented.

## Remove a claim or withdraw its disclosure

Remove the value and its audience rule together when the Profile should no longer retain the claim:

~~~csharp
bool removed = person.RemoveClaim("location");
~~~

Removing the rule alone retains the claim in the aggregate but stops it from appearing in observer representations:

~~~csharp
bool ruleRemoved = person.RemoveDisclosureRule("location");
~~~

A missing disclosure rule is fail-closed. `RemoveClaim` returns `true` and clears the matching disclosure rule and data-license allow-list entry only when the claim exists. If the claim is absent, it returns `false` without changing preconfigured disclosure or licensing policy; this preserves deliberate policy-first setup for a claim that may be added later. `RemoveDisclosureRule` retains the claim and its separate licensing policy. `SetClaim` also rejects changing the declared CLR type of a live key, preventing the new value from inheriting permissions configured for a different kind of data. These are in-memory aggregate operations; the host owns persistence, replication, and deletion across stored copies.

## Remove an owned relationship

`RemoveRelationship` accepts the exact relationship record owned by the Profile and removes one matching occurrence:

~~~csharp
var follows = new ProfileRelationship(person.Id, anotherProfileId, "follows");
person.AddRelationship(follows);

bool removed = person.RemoveRelationship(follows);
~~~

The relationship subject must remain the owning Profile's ID. This operation does not delete or mutate the other endpoint's profile or a reciprocal relationship owned by that endpoint.

## Keep application behavior outside Profiles

Prefer:

~~~text
Profiles
  -> entity identity
  -> claims
  -> relationships
  -> disclosure
  -> representation
~~~

over:

~~~text
Profiles
  -> database
  -> login
  -> payments
  -> rendering
  -> application-specific workflow
~~~

The package stays useful because the boundary stays small.

---

**The Singularity Workshop — Tools for the curious, the bold, and the systemically inclined.**
