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
        ProfileAttributeDefinition.Create("preferredGenres", typeof(string), "A preference shared with one named shop."),
        "Science fiction and strategy"))
    .SetClaim(new ProfileClaim(
        ProfileAttributeDefinition.Create("contactEmail", typeof(string), "Private contact detail; never included in this fixture's observer views."),
        "ari@example.test"))
    .SetPublicAvatar("profile-placeholder");

profile.SetDisclosureRule(new DisclosureRule("display-name", DisclosureScope.Public));
profile.SetDisclosureRule(new DisclosureRule("interests", DisclosureScope.Public));

var namedShopId = ProfileId.New();
profile.SetDisclosureRule(new DisclosureRule(
    "preferredGenres",
    DisclosureScope.Explicit,
    allowedObservers: new HashSet<ProfileId> { namedShopId }));

var observers = new[]
{
    CreateObserver("Public visitor", "Public discovery preview", ProfileId.New(), profile),
    CreateObserver("Example shop", "Preference-based discovery, only with explicit permission", namedShopId, profile)
};

var fixture = new
{
    schema = "profiles.package-observer-fixture.v1",
    sourceSha,
    generatedBy = ".NET 10 · TheSingularityWorkshop.Profiles public API",
    fictionalData = true,
    profile = new { kind = profile.Kind.ToString(), displayName = profile.DisplayName },
    observers
};

Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(outputPath))!);
await File.WriteAllTextAsync(
    outputPath,
    JsonSerializer.Serialize(fixture, new JsonSerializerOptions { WriteIndented = true }) + Environment.NewLine);

Console.WriteLine($"PASS: generated {observers.Length} package-backed observer projections at {outputPath}");
return 0;

static object CreateObserver(string name, string purpose, ProfileId observerId, Profile profile)
{
    var representation = profile.RepresentTo(observerId);
    return new
    {
        name,
        purpose,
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
