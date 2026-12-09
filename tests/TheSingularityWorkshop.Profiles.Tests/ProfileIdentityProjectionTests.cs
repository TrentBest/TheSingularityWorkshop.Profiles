using Xunit;

namespace TheSingularityWorkshop.Profiles.Tests;

public sealed class ProfileIdentityProjectionTests
{
    [Fact]
    public void OrdinaryRepresentationsDoNotExposePrivateIdentityLinks()
    {
        var canonical = new Profile(ProfileEntityKind.Individual, "Ari");
        var publisher = new Profile(ProfileEntityKind.Organization, "Ari Press");
        var trustedLinks = new ProfileIdentityLinkStore();

        trustedLinks.Add(new ProfileIdentityLink(
            canonical.Id,
            publisher.Id,
            ProfileIdentityLinkKind.Publisher));

        var representation = canonical.RepresentTo(ProfileId.New());

        Assert.True(trustedLinks.IsLinked(canonical.Id, publisher.Id));
        Assert.Equal(canonical.Id, representation.Id);
        Assert.NotEqual(publisher.Id, representation.Id);
        Assert.DoesNotContain(
            typeof(ProfileRepresentation).GetProperties(),
            property => property.Name.Contains("IdentityLink", StringComparison.OrdinalIgnoreCase));
        Assert.DoesNotContain(
            typeof(Profile).GetProperties(),
            property => property.Name.Contains("IdentityLink", StringComparison.OrdinalIgnoreCase));
    }
}
