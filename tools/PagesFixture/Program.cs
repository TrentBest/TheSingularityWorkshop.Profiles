using System.Text.Json;
using TheSingularityWorkshop.Profiles;

var outputPath = GetOutputPath(args);

// ProfileId.New() intentionally remains random in the domain API. The fixture maps runtime
// IDs to stable, fixture-local labels so the generated artifact is repeatable for one source SHA.
const string canonicalProfileKey = "profile:canonical";
const string personaProfileKey = "profile:persona";
const string accessObserverKey = "observer:access-audit";
var sourceSha = Environment.GetEnvironmentVariable("SOURCE_SHA");
if (string.IsNullOrWhiteSpace(sourceSha))
{
    Console.Error.WriteLine("SOURCE_SHA is required so the fixture can identify its source revision.");
    return 2;
}

var profile = new Profile(ProfileEntityKind.Individual, "Ari Example")
    .SetClaim(new ProfileClaim(
        ProfileAttributeDefinition.Create("interests", typeof(string), "Broad interests the owner chose to share publicly."),
        "Science fiction"))
    .SetClaim(new ProfileClaim(
        ProfileAttributeDefinition.Create("preferredGenres", typeof(string), "A preference shared with selected audiences."),
        "Science fiction and strategy"))
    .SetClaim(new ProfileClaim(
        ProfileAttributeDefinition.Create("contactEmail", typeof(string), "Private contact detail; never included in this fixture's observer views."),
        "ari@example.test"))
    .SetClaim(new ProfileClaim(
        ProfileAttributeDefinition.Create("age", typeof(int), "Fictional age used only for assumption outcomes."),
        19));

profile.SetDisclosureRule(new DisclosureRule("display-name", DisclosureScope.Public));
profile.SetDisclosureRule(new DisclosureRule("interests", DisclosureScope.Public));
profile.SetPublicAvatar("profile-placeholder");

// The profile-owned policy marks eligible keys only; it is not disclosure or transaction consent.
profile.DataLicensePolicy.Allow("preferredGenres");
profile.DataLicensePolicy.Enabled = true;

var partners = profile.DefineGroup("Preferred partners");
var groupMemberId = ProfileId.New();
partners.Add(groupMemberId);

var assumptionResolver = new ProfileAssumptionResolver();
var ageAtLeast18 = new AssumptionDefinition(
    "age-at-least-18",
    "The fictional profile has an age of at least 18.",
    candidate => (int)candidate.Claims["age"].Value! >= 18);
var ageAtLeast21 = new AssumptionDefinition(
    "age-at-least-21",
    "The fictional profile has an age of at least 21.",
    candidate => (int)candidate.Claims["age"].Value! >= 21);
var missingAgeProfile = new Profile(ProfileEntityKind.Individual, "Missing Age Example");
var assumptionOutcomes = new[]
{
    CreateAssumptionOutcome("Age 19 is at least 18", assumptionResolver.Resolve(profile, ageAtLeast18)),
    CreateAssumptionOutcome("Age 19 is at least 21", assumptionResolver.Resolve(profile, ageAtLeast21)),
    CreateAssumptionOutcome("Age is not recorded", assumptionResolver.Resolve(missingAgeProfile, ageAtLeast18))
};

var scenarios = new[]
{
    CreateScenario(profile, "Explicit grant", "A named shop is explicitly allowed to receive the preference.", DisclosureScope.Explicit,
        ProfileId.New(), allowedObservers: null, allowedGroups: null, explicitGrant: true),
    CreateScenario(profile, "Explicit denial", "A different named shop is not on the explicit allow-list.", DisclosureScope.Explicit,
        ProfileId.New(), allowedObservers: null, allowedGroups: null),
    CreateScenario(profile, "Public", "Anyone may receive the preference.", DisclosureScope.Public,
        ProfileId.New(), allowedObservers: null, allowedGroups: null),
    CreateScenario(profile, "Group member", "A member of the profile-owned Preferred partners group receives the preference.", DisclosureScope.Group,
        groupMemberId, allowedObservers: null, allowedGroups: new HashSet<ProfileId> { partners.Id }),
    CreateScenario(profile, "Group non-member", "An observer outside Preferred partners does not receive the preference.", DisclosureScope.Group,
        ProfileId.New(), allowedObservers: null, allowedGroups: new HashSet<ProfileId> { partners.Id }),
    CreateScenario(profile, "Private", "No observer receives the preference.", DisclosureScope.Private,
        ProfileId.New(), allowedObservers: null, allowedGroups: null)
};

// The package exposes a record and recorder contract; the host decides when to emit it.
var accessObserverId = ProfileId.New();
_ = profile.RepresentTo(accessObserverId);
var accessTimestamp = new DateTimeOffset(2026, 12, 3, 0, 0, 0, TimeSpan.Zero);
var accessRecorder = new InMemoryFixtureAccessRecorder();
accessRecorder.Record(new ProfileAccessRecord(profile.Id, accessObserverId, accessTimestamp));
var recordedAccess = accessRecorder.Records.Single();

// Persona identity is represented by a separate Profile and a private trusted-infrastructure link.
var personaProfile = new Profile(ProfileEntityKind.Individual, "Ari Studio");
var identityLinkStore = new ProfileIdentityLinkStore();
identityLinkStore.Add(new ProfileIdentityLink(profile.Id, personaProfile.Id, ProfileIdentityLinkKind.Persona));
var ordinaryRepresentation = profile.RepresentTo(ProfileId.New());
var ordinaryProjectionExposesIdentityLinks = typeof(ProfileRepresentation).GetProperties()
    .Any(property => property.Name.Contains("IdentityLink", StringComparison.OrdinalIgnoreCase));
if (!identityLinkStore.IsLinked(profile.Id, personaProfile.Id)
    || !identityLinkStore.IsLinked(personaProfile.Id, profile.Id)
    || ordinaryProjectionExposesIdentityLinks)
{
    Console.Error.WriteLine("FAIL: private persona link escaped its trusted-infrastructure boundary.");
    return 3;
}

var fixture = new
{
    schema = "profiles.package-observer-fixture",
    sourceSha,
    generatedBy = ".NET 10 · TheSingularityWorkshop.Profiles public API",
    fictionalData = true,
    profile = new { kind = profile.Kind.ToString(), displayName = profile.DisplayName },
    dataLicensing = new
    {
        contract = "Profile.DataLicensePolicy",
        ownerProfileId = canonicalProfileKey,
        enabled = profile.DataLicensePolicy.Enabled,
        allowedAttributeKeys = profile.DataLicensePolicy.AttributeKeys.OrderBy(key => key, StringComparer.Ordinal).ToArray(),
        preferredGenresEligible = profile.DataLicensePolicy.CanLicense("preferredGenres"),
        contactEmailEligible = profile.DataLicensePolicy.CanLicense("contactEmail"),
        transactionAuthorized = false,
        transactionWorkflow = "not provided by Profiles",
        disclosureIndependent = true
    },
    identityLinks = new
    {
        contract = "ProfileIdentityLink + ProfileIdentityLinkStore",
        kind = ProfileIdentityLinkKind.Persona.ToString(),
        canonicalProfileId = canonicalProfileKey,
        personaProfileId = personaProfileKey,
        identityEncoding = "stable fixture-local labels; runtime ProfileId values are not exported",
        trustedStoreLinkCount = identityLinkStore.Links.Count,
        resolvesCanonicalToPersona = identityLinkStore.IsLinked(profile.Id, personaProfile.Id),
        resolvesPersonaToCanonical = identityLinkStore.IsLinked(personaProfile.Id, profile.Id),
        ordinaryRepresentationIncludesLinkMetadata = ordinaryProjectionExposesIdentityLinks,
        ordinaryRepresentationProfileId = canonicalProfileKey,
        storage = "in-memory fixture only; no durable storage",
        ownershipVerification = "not established by link kind or store"
    },
    accessRecording = new
    {
        contract = "ProfileAccessRecord + IProfileAccessRecorder",
        emittedBy = "Fixture host adapter after an explicit RepresentTo call",
        record = new
        {
            profileId = canonicalProfileKey,
            observerId = accessObserverKey,
            accessedAt = recordedAccess.AccessedAt
        },
        recorderReceivedCount = accessRecorder.Records.Count,
        persistence = "in-memory fixture only; no durable storage",
        automaticFromRepresentTo = false
    },
    assumptionOutcomes,
    scenarios
};

Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(outputPath))!);
await File.WriteAllTextAsync(
    outputPath,
    JsonSerializer.Serialize(fixture, new JsonSerializerOptions { WriteIndented = true }) + Environment.NewLine);

Console.WriteLine($"PASS: generated {scenarios.Length} package-backed disclosure scenarios at {outputPath}");
return 0;

static object CreateScenario(
    Profile profile,
    string name,
    string purpose,
    DisclosureScope scope,
    ProfileId observerId,
    IReadOnlySet<ProfileId>? allowedObservers,
    IReadOnlySet<ProfileId>? allowedGroups,
    bool explicitGrant = false)
{
    var effectiveObservers = explicitGrant ? new HashSet<ProfileId> { observerId } : allowedObservers;
    profile.SetDisclosureRule(new DisclosureRule(
        "preferredGenres",
        scope,
        allowedObservers: effectiveObservers,
        allowedGroups: allowedGroups));

    var representation = profile.RepresentTo(observerId);
    return new
    {
        name,
        purpose,
        scope = scope.ToString(),
        displayName = representation.DisplayName,
        avatar = representation.Avatar,
        claims = representation.Claims
    };
}

static object CreateAssumptionOutcome(string name, AssumptionResult result)
    => new
    {
        name,
        key = result.AssumptionKey,
        outcome = result.Kind.ToString(),
        proof = result.Proof
    };

static string GetOutputPath(string[] arguments)
{
    for (var index = 0; index < arguments.Length; index++)
    {
        if (arguments[index] == "--output" && index + 1 < arguments.Length)
            return arguments[index + 1];
    }

    return "package-fixture.json";
}


/// <summary>Fixture-only host adapter; this is not a library persistence implementation.</summary>
sealed class InMemoryFixtureAccessRecorder : IProfileAccessRecorder
{
    private readonly List<ProfileAccessRecord> _records = [];

    public IReadOnlyList<ProfileAccessRecord> Records => _records;

    public void Record(ProfileAccessRecord access)
    {
        ArgumentNullException.ThrowIfNull(access);
        _records.Add(access);
    }
}
