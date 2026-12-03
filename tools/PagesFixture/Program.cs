using System.Text.Json;
using TheSingularityWorkshop.Profiles;

var outputPath = GetOutputPath(args);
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
        "ari@example.test"));

profile.SetDisclosureRule(new DisclosureRule("display-name", DisclosureScope.Public));
profile.SetDisclosureRule(new DisclosureRule("interests", DisclosureScope.Public));
profile.SetPublicAvatar("profile-placeholder");

var partners = profile.DefineGroup("Preferred partners");
var groupMemberId = ProfileId.New();
partners.Add(groupMemberId);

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

var fixture = new
{
    schema = "profiles.package-observer-fixture.v2",
    sourceSha,
    generatedBy = ".NET 10 · TheSingularityWorkshop.Profiles public API",
    fictionalData = true,
    profile = new { kind = profile.Kind.ToString(), displayName = profile.DisplayName },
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

static string GetOutputPath(string[] arguments)
{
    for (var index = 0; index < arguments.Length; index++)
    {
        if (arguments[index] == "--output" && index + 1 < arguments.Length)
            return arguments[index + 1];
    }

    return "package-fixture.json";
}
