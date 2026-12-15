using TheSingularityWorkshop.Profiles;
using Xunit;

namespace TheSingularityWorkshop.Profiles.Tests;

public sealed class ProfileTests
{
    private static readonly string[] ExpectedPublicAttributes = ["age", "language"];
    private static readonly string[] BlankAttributeKeys = [" "];
    private static readonly string[] ExpectedPublisherAttribute = ["publisher"];

    [Fact]
    public void AllSupportedEntityKindsCanBeRepresented()
    {
        foreach (var kind in Enum.GetValues<ProfileEntityKind>())
        {
            var profile = new Profile(kind, kind.ToString());

            Assert.Equal(kind, profile.Kind);
            Assert.NotEqual(default, profile.Id);
        }
    }

    [Fact]
    public void ProfileIdsAreOpaqueAndUnique()
    {
        var first = ProfileId.New();
        var second = ProfileId.New();

        Assert.NotEqual(first, second);
        Assert.False(string.IsNullOrWhiteSpace(first.ToString()));
    }

    [Fact]
    public void PublicCollectionViewsCannotMutateProfileInternals()
    {
        var profile = CreateProfile();
        var other = ProfileId.New();
        profile.SetClaim(new ProfileClaim(
            ProfileAttributeDefinition.Create("language", typeof(string)),
            "en-US"));
        profile.Exclude(other);

        Assert.Throws<NotSupportedException>(
            () => ((IDictionary<string, ProfileClaim>)profile.Claims).Clear());

        var exclusionSnapshot = Assert.IsType<HashSet<ProfileId>>(profile.ExcludedEntities);
        exclusionSnapshot.Clear();
        Assert.Contains(other, profile.ExcludedEntities);

        var group = profile.DefineGroup("Friends");
        var member = ProfileId.New();
        group.Add(member);
        var membershipSnapshot = Assert.IsType<HashSet<ProfileId>>(group.Members);
        membershipSnapshot.Clear();
        Assert.Contains(member, group.Members);
    }

    [Fact]
    public void RepresentationCopiesAndProtectsItsClaimsCollection()
    {
        var source = new Dictionary<string, object?> { ["language"] = "en-US" };
        var representation = new ProfileRepresentation(ProfileId.New(), "Ari", null, source);

        source["language"] = "fr-FR";
        source["email"] = "ari@example.test";

        Assert.Equal("en-US", representation.Claims["language"]);
        Assert.DoesNotContain("email", representation.Claims.Keys);
        Assert.Throws<NotSupportedException>(
            () => ((IDictionary<string, object?>)representation.Claims)["language"] = "de-DE");
    }

    [Fact]
    public void RepresentationRejectsUninitializedProfileIdentity()
    {
        Assert.Throws<ArgumentException>(() =>
            new ProfileRepresentation(default, "Ari", null, new Dictionary<string, object?>()));
    }

    [Fact]
    public void AttributeDefinitionsValidateEveryPublicConstructionPath()
    {
        Assert.Throws<ArgumentException>(
            () => new ProfileAttributeDefinition(" ", typeof(string)));
        Assert.Throws<ArgumentNullException>(
            () => new ProfileAttributeDefinition("name", null!));

        var definition = new ProfileAttributeDefinition("name", typeof(string), "Display name");
        var (key, valueType, description) = definition;

        Assert.Equal("name", key);
        Assert.Equal(typeof(string), valueType);
        Assert.Equal("Display name", description);
    }

    [Fact]
    public void ClaimsEnforceDeclaredValueType()
    {
        var definition = ProfileAttributeDefinition.Create("age", typeof(int));

        Assert.Throws<ArgumentException>(
            () => new ProfileClaim(definition, "thirty-seven"));
    }

    [Fact]
    public void ClaimsRetainVerificationAndProvenance()
    {
        var verifiedAt = DateTimeOffset.UtcNow;
        var definition = ProfileAttributeDefinition.Create("role", typeof(string));
        var claim = new ProfileClaim(definition, "architect", verifiedAt, "trusted-provider");

        Assert.True(claim.IsVerified);
        Assert.Equal(verifiedAt, claim.VerifiedAt);
        Assert.Equal("trusted-provider", claim.Provenance);
    }

    [Fact]
    public void ProvenanceAloneDoesNotMarkClaimVerified()
    {
        var definition = ProfileAttributeDefinition.Create("source", typeof(string));
        var claim = new ProfileClaim(
            definition,
            "imported-value",
            provenance: "unverified-import");

        Assert.False(claim.IsVerified);
        Assert.Null(claim.VerifiedAt);
        Assert.Equal("unverified-import", claim.Provenance);
    }

    [Fact]
    public void ProfileConfigurationCanBeFluent()
    {
        var language = ProfileAttributeDefinition.Create("language", typeof(string));
        var profile = new Profile(ProfileEntityKind.Individual, "Ari")
            .SetClaim(new ProfileClaim(language, "en-US"))
            .SetDisclosureRule(new DisclosureRule("language", DisclosureScope.Public))
            .SetPublicAvatar("ari-avatar");

        var representation = profile.RepresentTo(ProfileId.New());

        Assert.Equal("en-US", representation.Claims["language"]);
        Assert.Equal("ari-avatar", representation.Avatar);
    }

    [Fact]
    public void DisclosureRuleAudienceTypesCannotBeConfused()
    {
        var observer = ProfileId.New();
        var group = ProfileId.New();
        var observers = new HashSet<ProfileId> { observer };
        var groups = new HashSet<ProfileId> { group };
        var explicitRule = new DisclosureRule(
            "email",
            DisclosureScope.Explicit,
            allowedObservers: observers);
        var groupRule = new DisclosureRule(
            "email",
            DisclosureScope.Group,
            allowedGroups: groups);

        observers.Clear();
        groups.Clear();

        Assert.True(explicitRule.Allows(observer, new HashSet<ProfileId>()));
        Assert.True(groupRule.Allows(ProfileId.New(), new HashSet<ProfileId> { group }));
        Assert.Empty(explicitRule.AllowedObservers.Except(new[] { observer }).ToArray());
        Assert.Empty(groupRule.AllowedGroups.Except(new[] { group }).ToArray());
        Assert.Throws<ArgumentException>(() => new DisclosureRule(
            "email",
            DisclosureScope.Group,
            allowedObservers: new HashSet<ProfileId> { observer }));
        Assert.Throws<ArgumentException>(() => new DisclosureRule(
            "email",
            DisclosureScope.Explicit,
            allowedGroups: new HashSet<ProfileId> { group }));
    }

    [Fact]
    public void DisclosureRulesRejectUninitializedAudienceIds()
    {
        var defaultId = default(ProfileId);

        Assert.Throws<ArgumentException>(() => new DisclosureRule(
            "email",
            DisclosureScope.Explicit,
            allowedObservers: new HashSet<ProfileId> { defaultId }));
        Assert.Throws<ArgumentException>(() => new DisclosureRule(
            "email",
            DisclosureScope.Group,
            allowedGroups: new HashSet<ProfileId> { defaultId }));
    }

    [Fact]
    public void PublicClaimIsIncluded()
    {
        var profile = CreateProfile();
        var language = ProfileAttributeDefinition.Create("language", typeof(string));
        profile.SetClaim(new ProfileClaim(language, "en-US"));
        profile.SetDisclosureRule(new DisclosureRule("language", DisclosureScope.Public));

        var representation = profile.RepresentTo(ProfileId.New());

        Assert.Equal("en-US", representation.Claims["language"]);
    }

    [Fact]
    public void PrivateClaimDoesNotLeak()
    {
        var profile = CreateProfile();
        var age = ProfileAttributeDefinition.Create("age", typeof(int));
        profile.SetClaim(new ProfileClaim(age, 37));
        profile.SetDisclosureRule(new DisclosureRule("age", DisclosureScope.Private));

        Assert.DoesNotContain("age", profile.RepresentTo(ProfileId.New()).Claims.Keys);
    }

    [Fact]
    public void ExplicitClaimIsVisibleOnlyToAllowedObserver()
    {
        var profile = CreateProfile();
        var allowed = ProfileId.New();
        var denied = ProfileId.New();
        var email = ProfileAttributeDefinition.Create("email", typeof(string));

        profile.SetClaim(new ProfileClaim(email, "owner@example.test"));
        var allowedObservers = new HashSet<ProfileId> { allowed };
        profile.SetDisclosureRule(new DisclosureRule(
            "email",
            DisclosureScope.Explicit,
            allowedObservers: allowedObservers));
        allowedObservers.Clear();

        Assert.Equal("owner@example.test", profile.RepresentTo(allowed).Claims["email"]);
        Assert.DoesNotContain("email", profile.RepresentTo(denied).Claims.Keys);
    }

    [Fact]
    public void GroupDisclosureRevealsOnlyToGroupMembers()
    {
        var profile = CreateProfile();
        var friend = ProfileId.New();
        var stranger = ProfileId.New();
        var friends = profile.DefineGroup("Friends");
        friends.Add(friend);

        var language = ProfileAttributeDefinition.Create("language", typeof(string));
        profile.SetClaim(new ProfileClaim(language, "en-US"));
        profile.SetDisclosureRule(new DisclosureRule(
            "language",
            DisclosureScope.Group,
            allowedGroups: new HashSet<ProfileId> { friends.Id }));

        Assert.Equal(
            "en-US",
            profile.RepresentTo(
                friend,
                new HashSet<ProfileId> { friends.Id }).Claims["language"]);

        Assert.DoesNotContain(
            "language",
            profile.RepresentTo(stranger).Claims.Keys);

        // Membership defined by this profile is sufficient; callers need not
        // redundantly pass the same group ID into RepresentTo.
        Assert.Equal("en-US", profile.RepresentTo(friend).Claims["language"]);
    }

    [Fact]
    public void HostSuppliedGroupsAreCombinedWithProfileMembershipWithoutMutatingHostContext()
    {
        var profile = CreateProfile();
        var observer = ProfileId.New();
        var ownerGroup = profile.DefineGroup("Owner-managed group");
        ownerGroup.Add(observer);
        var hostGroupId = ProfileId.New();

        profile.SetClaim(new ProfileClaim(
            ProfileAttributeDefinition.Create("owner-context", typeof(string)),
            "owner-membership"));
        profile.SetDisclosureRule(new DisclosureRule(
            "owner-context",
            DisclosureScope.Group,
            allowedGroups: new HashSet<ProfileId> { ownerGroup.Id }));

        profile.SetClaim(new ProfileClaim(
            ProfileAttributeDefinition.Create("host-context", typeof(string)),
            "host-membership"));
        profile.SetDisclosureRule(new DisclosureRule(
            "host-context",
            DisclosureScope.Group,
            allowedGroups: new HashSet<ProfileId> { hostGroupId }));

        var hostSuppliedGroups = new HashSet<ProfileId> { hostGroupId };

        var ownerOnly = profile.RepresentTo(observer);
        Assert.Contains("owner-context", ownerOnly.Claims.Keys);
        Assert.DoesNotContain("host-context", ownerOnly.Claims.Keys);

        var combined = profile.RepresentTo(observer, hostSuppliedGroups);
        Assert.Contains("owner-context", combined.Claims.Keys);
        Assert.Equal("host-membership", combined.Claims["host-context"]);
        Assert.Equal(new[] { hostGroupId }, hostSuppliedGroups);
    }

    [Fact]
    public void RepresentationOverrideCanReplaceSensitiveValue()
    {
        var profile = CreateProfile();
        var location = ProfileAttributeDefinition.Create("location", typeof(string));
        profile.SetClaim(new ProfileClaim(location, "private-address"));
        profile.SetDisclosureRule(new DisclosureRule(
            "location",
            DisclosureScope.Public,
            representationOverride: "region-only"));

        Assert.Equal("region-only", profile.RepresentTo(ProfileId.New()).Claims["location"]);
    }

    [Fact]
    public void DisplayNameRequiresItsOwnDisclosureRule()
    {
        var profile = new Profile(ProfileEntityKind.Individual, "Ari");

        Assert.Null(profile.RepresentTo(ProfileId.New()).DisplayName);

        profile.SetDisclosureRule(new DisclosureRule(
            "display-name", DisclosureScope.Public));

        Assert.Equal("Ari", profile.RepresentTo(ProfileId.New()).DisplayName);
    }

    [Fact]
    public void DisplayNameDisclosureOverrideReplacesCanonicalDisplayName()
    {
        var profile = new Profile(ProfileEntityKind.Individual, "Ari");
        profile.SetDisclosureRule(new DisclosureRule(
            "display-name",
            DisclosureScope.Public,
            representationOverride: "A."));

        Assert.Equal("A.", profile.RepresentTo(ProfileId.New()).DisplayName);
    }

    [Fact]
    public void UninitializedObserverIdsAreRejectedAtDisclosureBoundaries()
    {
        var profile = CreateProfile();
        var defaultId = default(ProfileId);

        Assert.Throws<ArgumentException>(() => profile.RepresentTo(defaultId));
        Assert.Throws<ArgumentException>(() => profile.Exclude(defaultId));
        Assert.Throws<ArgumentException>(() => profile.RemoveExclusion(defaultId));
        Assert.Throws<ArgumentException>(() => profile.SetAvatar(defaultId, "avatar"));
        Assert.Throws<ArgumentException>(() => profile.DefineGroup("Friends").Add(defaultId));
        Assert.Throws<ArgumentException>(() => profile.DefineGroup("Friends").Contains(defaultId));
        Assert.Throws<ArgumentException>(() => profile.DefineGroup("Friends").Remove(defaultId));
        Assert.Throws<ArgumentException>(() => new DisclosureRule("name", DisclosureScope.Public)
            .Allows(defaultId, new HashSet<ProfileId>()));
    }

    [Fact]
    public void RepresentationRejectsUninitializedObserverGroupIds()
    {
        var profile = CreateProfile();

        Assert.Throws<ArgumentException>(() => profile.RepresentTo(
            ProfileId.New(),
            new HashSet<ProfileId> { default }));
    }

    [Fact]
    public void DisclosureRuleRejectsUninitializedRequesterGroupIds()
    {
        var rule = new DisclosureRule(
            "language",
            DisclosureScope.Group,
            allowedGroups: new HashSet<ProfileId> { ProfileId.New() });

        Assert.Throws<ArgumentException>(() => rule.Allows(
            ProfileId.New(),
            new HashSet<ProfileId> { default }));
    }

    [Fact]
    public void ExcludedObserverReceivesOnlyMinimalPseudonymousRepresentation()
    {
        var profile = CreateProfile();
        var observer = ProfileId.New();
        profile.Exclude(observer);

        var representation = profile.RepresentTo(observer);

        Assert.Equal(profile.Id, representation.Id);
        Assert.Null(representation.DisplayName);
        Assert.Equal("anonymous", representation.Avatar);
        Assert.Empty(representation.Claims);

        // The stable ID is retained across observers, so this is pseudonymous rather than unlinkable.
        var anotherObserverRepresentation = profile.RepresentTo(ProfileId.New());
        Assert.Equal(representation.Id, anotherObserverRepresentation.Id);
    }

    [Fact]
    public void GroupAvatarOverridesPublicAvatar()
    {
        var profile = CreateProfile();
        var friend = ProfileId.New();
        var friends = profile.DefineGroup("Friends");
        friends.Add(friend);

        profile.SetPublicAvatar("public");
        profile.SetGroupAvatar("Friends", "friend-avatar");

        Assert.Equal(
            "friend-avatar",
            profile.RepresentTo(
                friend,
                new HashSet<ProfileId> { friends.Id }).Avatar);
    }

    [Fact]
    public void DirectAvatarOverridesGroupAndPublicAvatars()
    {
        var profile = CreateProfile();
        var friend = ProfileId.New();
        var friends = profile.DefineGroup("Friends");
        friends.Add(friend);

        profile.SetPublicAvatar("public");
        profile.SetGroupAvatar("Friends", "group");
        profile.SetAvatar(friend, "direct");

        Assert.Equal(
            "direct",
            profile.RepresentTo(
                friend,
                new HashSet<ProfileId> { friends.Id }).Avatar);
    }

    [Fact]
    public void RemovingExclusionRestoresNormalRepresentation()
    {
        var profile = CreateProfile();
        var observer = ProfileId.New();
        profile.Exclude(observer);

        Assert.Equal("anonymous", profile.RepresentTo(observer).Avatar);

        Assert.True(profile.RemoveExclusion(observer));
        Assert.Equal("default", profile.RepresentTo(observer).Avatar);
    }

    [Fact]
    public void RemovingAvatarSelectionsRestoresTheNextFallback()
    {
        var profile = CreateProfile();
        var observer = ProfileId.New();
        var friends = profile.DefineGroup("Friends");
        friends.Add(observer);

        profile.SetPublicAvatar("public");
        profile.SetGroupAvatar("Friends", "group");
        profile.SetAvatar(observer, "direct");

        Assert.Equal("direct", profile.RepresentTo(observer).Avatar);

        Assert.True(profile.RemoveAvatar(observer));
        Assert.Equal("group", profile.RepresentTo(observer).Avatar);

        Assert.True(profile.RemoveGroupAvatar("Friends"));
        Assert.Equal("public", profile.RepresentTo(observer).Avatar);

        Assert.True(profile.RemovePublicAvatar());
        Assert.False(profile.HasPublicAvatar);
        Assert.Equal("anonymous", profile.RepresentTo(observer).Avatar);
        Assert.False(profile.RemovePublicAvatar());
    }

    [Fact]
    public void AvatarRemovalValidatesObserverAndGroupInputs()
    {
        var profile = CreateProfile();

        Assert.Throws<ArgumentException>(() => profile.RemoveAvatar(default));
        Assert.Throws<ArgumentException>(() => profile.RemoveGroupAvatar(" "));
        Assert.Throws<KeyNotFoundException>(() => profile.RemoveGroupAvatar("Missing"));

        var friends = profile.DefineGroup("Friends");
        Assert.False(profile.RemoveGroupAvatar(friends.Name));
        Assert.False(profile.RemoveAvatar(ProfileId.New()));
    }

    [Fact]
    public void DefiningAnExistingGroupPreservesItsMembership()
    {
        var profile = CreateProfile();
        var member = ProfileId.New();
        var first = profile.DefineGroup("Friends");
        first.Add(member);

        var second = profile.DefineGroup("Friends");

        Assert.Same(first, second);
        Assert.Contains(member, second.Members);
    }

    [Fact]
    public void GroupsManageMembership()
    {
        var profile = CreateProfile();
        var member = ProfileId.New();
        var group = profile.DefineGroup("Customers");

        Assert.True(group.Add(member));
        Assert.False(group.Add(member));
        Assert.True(group.Contains(member));
        Assert.True(group.Remove(member));
        Assert.False(group.Contains(member));
    }

    [Fact]
    public void RemovingGroupWithdrawsItsDisclosureAndAvatarConfiguration()
    {
        var profile = CreateProfile();
        var observer = ProfileId.New();
        var group = profile.DefineGroup("Friends");
        var externalGroupId = ProfileId.New();
        group.Add(observer);

        profile.SetPublicAvatar("public-avatar");
        profile.SetGroupAvatar("Friends", "friends-avatar");
        profile.SetClaim(new ProfileClaim(
            ProfileAttributeDefinition.Create("shared", typeof(string)),
            "shared-value"));
        profile.SetDisclosureRule(new DisclosureRule(
            "shared",
            DisclosureScope.Group,
            allowedGroups: new HashSet<ProfileId> { group.Id, externalGroupId }));

        var groupsView = profile.Groups;
        var beforeRemoval = profile.RepresentTo(observer);
        Assert.Equal("friends-avatar", beforeRemoval.Avatar);
        Assert.Equal("shared-value", beforeRemoval.Claims["shared"]);

        Assert.True(profile.RemoveGroup("Friends"));
        Assert.False(profile.RemoveGroup("Friends"));
        Assert.DoesNotContain("Friends", groupsView.Keys);

        // A detached reference remains a mutable object, but no longer contributes
        // membership to the owning Profile.
        group.Add(observer);
        var ownerGroupOnly = profile.RepresentTo(observer, new HashSet<ProfileId> { group.Id });
        Assert.Equal("public-avatar", ownerGroupOnly.Avatar);
        Assert.DoesNotContain("shared", ownerGroupOnly.Claims.Keys);

        // Independently supplied host membership remains valid when the rule allowed it.
        var hostGroupRepresentation = profile.RepresentTo(
            observer,
            new HashSet<ProfileId> { externalGroupId });
        Assert.Equal("shared-value", hostGroupRepresentation.Claims["shared"]);

        var replacement = profile.DefineGroup("Friends");
        Assert.NotEqual(group.Id, replacement.Id);
        Assert.Empty(replacement.Members);
    }

    [Fact]
    public void RelationshipsRejectUninitializedEndpointsAndBlankTypes()
    {
        var valid = ProfileId.New();

        Assert.Throws<ArgumentException>(() => new ProfileRelationship(default, valid, "owns"));
        Assert.Throws<ArgumentException>(() => new ProfileRelationship(valid, default, "owns"));
        Assert.Throws<ArgumentException>(() => new ProfileRelationship(valid, ProfileId.New(), " "));
        Assert.Throws<ArgumentOutOfRangeException>(() => new Profile((ProfileEntityKind)int.MaxValue));
    }

    [Fact]
    public void ReplacingClaimWithDifferentValueTypeIsRejectedWithoutChangingPermissions()
    {
        var profile = CreateProfile();
        var observer = ProfileId.New();
        var originalDefinition = ProfileAttributeDefinition.Create("status", typeof(int));
        profile.SetClaim(new ProfileClaim(originalDefinition, 42));
        profile.SetDisclosureRule(new DisclosureRule("status", DisclosureScope.Public));
        profile.DataLicensePolicy.Enabled = true;
        profile.DataLicensePolicy.Allow("status");

        var replacement = new ProfileClaim(
            ProfileAttributeDefinition.Create("status", typeof(string)),
            "different semantic value");

        Assert.Throws<ArgumentException>(() => profile.SetClaim(replacement));
        Assert.Equal(42, profile.Claims["status"].Value);
        Assert.Equal(42, profile.RepresentTo(observer).Claims["status"]);
        Assert.True(profile.DataLicensePolicy.CanLicense("status"));
    }

    [Fact]
    public void RemovingClaimAlsoRemovesItsDisclosureRule()
    {
        var profile = CreateProfile();
        var definition = ProfileAttributeDefinition.Create("language", typeof(string));
        var observer = ProfileId.New();

        profile.SetClaim(new ProfileClaim(definition, "en-US"));
        profile.SetDisclosureRule(new DisclosureRule("language", DisclosureScope.Public));
        profile.DataLicensePolicy.Allow("language");
        profile.DataLicensePolicy.Enabled = true;
        Assert.Equal("en-US", profile.RepresentTo(observer).Claims["language"]);
        Assert.True(profile.DataLicensePolicy.CanLicense("language"));

        Assert.True(profile.RemoveClaim("language"));
        Assert.False(profile.Claims.ContainsKey("language"));
        Assert.DoesNotContain("language", profile.RepresentTo(observer).Claims.Keys);
        Assert.False(profile.DataLicensePolicy.CanLicense("language"));

        // Re-adding the same key must not inherit old disclosure or licensing permission.
        profile.SetClaim(new ProfileClaim(definition, "fr-FR"));
        Assert.DoesNotContain("language", profile.RepresentTo(observer).Claims.Keys);
        Assert.False(profile.DataLicensePolicy.CanLicense("language"));
        Assert.True(profile.RemoveClaim("language"));
        Assert.False(profile.RemoveClaim("language"));
        Assert.Throws<ArgumentException>(() => profile.RemoveClaim(" "));
    }

    [Fact]
    public void RemovingMissingClaimDoesNotWithdrawConfiguredFuturePermissions()
    {
        var profile = CreateProfile();
        var observer = ProfileId.New();
        profile.SetDisclosureRule(new DisclosureRule("future-claim", DisclosureScope.Public));
        profile.DataLicensePolicy.Enabled = true;
        profile.DataLicensePolicy.Allow("future-claim");

        Assert.False(profile.RemoveClaim("future-claim"));

        Assert.Contains("future-claim", profile.DataLicensePolicy.AttributeKeys);
        Assert.True(profile.DataLicensePolicy.CanLicense("future-claim"));
        profile.SetClaim(new ProfileClaim(
            ProfileAttributeDefinition.Create("future-claim", typeof(string)),
            "configured after policy"));
        Assert.Equal(
            "configured after policy",
            profile.RepresentTo(observer).Claims["future-claim"]);
    }

    [Fact]
    public void RemovedClaimKeyCanBeReintroducedWithDifferentTypeWithoutOldPermissions()
    {
        var profile = CreateProfile();
        var observer = ProfileId.New();
        profile.SetClaim(new ProfileClaim(
            ProfileAttributeDefinition.Create("contact", typeof(int)),
            42));
        profile.SetDisclosureRule(new DisclosureRule("contact", DisclosureScope.Public));
        profile.DataLicensePolicy.Enabled = true;
        profile.DataLicensePolicy.Allow("contact");

        Assert.True(profile.RemoveClaim("contact"));
        profile.SetClaim(new ProfileClaim(
            ProfileAttributeDefinition.Create("contact", typeof(string)),
            "new semantic attribute"));

        Assert.Equal("new semantic attribute", profile.Claims["contact"].Value);
        Assert.DoesNotContain("contact", profile.RepresentTo(observer).Claims.Keys);
        Assert.False(profile.DataLicensePolicy.CanLicense("contact"));
    }

    [Fact]
    public void RemovingDisclosureRuleRetainsClaimButHidesItFromRepresentations()
    {
        var profile = CreateProfile();
        var observer = ProfileId.New();
        profile.SetClaim(new ProfileClaim(
            ProfileAttributeDefinition.Create("language", typeof(string)),
            "en-US"));
        profile.SetDisclosureRule(new DisclosureRule("language", DisclosureScope.Public));

        Assert.True(profile.RemoveDisclosureRule("language"));
        Assert.False(profile.RemoveDisclosureRule("language"));
        Assert.True(profile.Claims.ContainsKey("language"));
        Assert.DoesNotContain("language", profile.RepresentTo(observer).Claims.Keys);
        Assert.Throws<ArgumentException>(() => profile.RemoveDisclosureRule(""));
    }

    [Fact]
    public void RemovingRelationshipRemovesOnlyTheExactOwnedRelationship()
    {
        var profile = CreateProfile();
        var other = ProfileId.New();
        var owns = new ProfileRelationship(profile.Id, other, "owns");
        var follows = new ProfileRelationship(profile.Id, other, "follows");
        profile.AddRelationship(owns).AddRelationship(follows);

        Assert.True(profile.RemoveRelationship(owns));
        Assert.False(profile.RemoveRelationship(owns));
        Assert.Equal(new[] { follows }, profile.Relationships);
        Assert.Throws<ArgumentException>(() => profile.RemoveRelationship(
            new ProfileRelationship(other, profile.Id, "owns")));
        Assert.Throws<ArgumentNullException>(() => profile.RemoveRelationship(null!));
    }

    [Fact]
    public void RelationshipsMustBelongToTheirSubject()
    {
        var profile = CreateProfile();
        var other = ProfileId.New();

        Assert.Throws<ArgumentException>(
            () => profile.AddRelationship(
                new ProfileRelationship(other, profile.Id, "owns")));

        profile.AddRelationship(
            new ProfileRelationship(profile.Id, other, "owns"));

        Assert.Single(profile.Relationships);
    }

    [Fact]
    public void PublicDataReportContainsExposureMetadataOnly()
    {
        var profile = CreateProfile();
        var age = ProfileAttributeDefinition.Create("age", typeof(int));
        profile.SetClaim(new ProfileClaim(age, 37));
        profile.SetDisclosureRule(new DisclosureRule("age", DisclosureScope.Public));
        profile.SetPublicAvatar("fluffy-ape");

        var report = ProfilePublicDataReporter.Create(profile);

        Assert.Equal(profile.Id, report.ProfileId);
        Assert.Contains("age", report.PublicAttributes);
        Assert.True(report.DisplayNameIsPublic);
        Assert.True(report.HasPublicAvatar);
    }

    [Fact]
    public void PublicDataReportValidatesIdentityAndDefensivelyCopiesAttributeKeys()
    {
        var profileId = ProfileId.New();
        var keys = new List<string> { "age", "language" };
        var report = new ProfilePublicDataReport(profileId, keys, true, false);

        keys[0] = "email";
        keys.Add("address");

        Assert.Equal(ExpectedPublicAttributes, report.PublicAttributes);
        Assert.Throws<NotSupportedException>(() =>
            ((IList<string>)report.PublicAttributes)[0] = "email");
        Assert.Throws<ArgumentException>(() =>
            new ProfilePublicDataReport(default, Array.Empty<string>(), false, false));
        Assert.Throws<ArgumentNullException>(() =>
            new ProfilePublicDataReport(profileId, null!, false, false));
        Assert.Throws<ArgumentException>(() =>
            new ProfilePublicDataReport(profileId, BlankAttributeKeys, false, false));

        Assert.Throws<ArgumentException>(() =>
            _ = report with { ProfileId = default });

        var replacementKeys = new List<string> { "publisher" };
        var updated = report with { PublicAttributes = replacementKeys };
        replacementKeys.Clear();
        Assert.Equal(ExpectedPublisherAttribute, updated.PublicAttributes);

        var (deconstructedId, deconstructedKeys, displayNamePublic, avatarPublic) = report;
        Assert.Equal(profileId, deconstructedId);
        Assert.Equal(ExpectedPublicAttributes, deconstructedKeys);
        Assert.True(displayNamePublic);
        Assert.False(avatarPublic);
    }

    [Fact]
    public void PublicDataReportIgnoresRulesWithoutMatchingClaims()
    {
        var profile = CreateProfile();
        profile.SetDisclosureRule(new DisclosureRule("future-attribute", DisclosureScope.Public));

        var report = ProfilePublicDataReporter.Create(profile);

        Assert.DoesNotContain("future-attribute", report.PublicAttributes);
        Assert.DoesNotContain("display-name", report.PublicAttributes);
        Assert.True(report.DisplayNameIsPublic);
    }

    [Fact]
    public void AssumptionCanBeSatisfied()
    {
        var profile = CreateProfile();
        var age = ProfileAttributeDefinition.Create("age", typeof(int));
        profile.SetClaim(new ProfileClaim(age, 37));

        var assumption = new AssumptionDefinition(
            "age-21-plus",
            "The profile represents someone aged 21 or older.",
            p => (int)p.Claims["age"].Value >= 21);

        var result = new ProfileAssumptionResolver().Resolve(profile, assumption);

        Assert.Equal(AssumptionResultKind.Satisfied, result.Kind);
        Assert.True(result.IsSatisfied);
        Assert.Equal("predicate-returned-true", result.Proof);
    }

    [Fact]
    public void SatisfiedAssumptionProofDoesNotClaimAnUnverifiedEvidenceSource()
    {
        var profile = CreateProfile();
        var assumption = new AssumptionDefinition(
            "host-policy",
            "The supplied host policy predicate returns true.",
            _ => true);

        var result = new ProfileAssumptionResolver().Resolve(profile, assumption);

        Assert.Equal(AssumptionResultKind.Satisfied, result.Kind);
        Assert.Equal("predicate-returned-true", result.Proof);
        Assert.Empty(profile.Claims);
    }

    [Fact]
    public void AssumptionCanBeNotSatisfied()
    {
        var profile = CreateProfile();
        var age = ProfileAttributeDefinition.Create("age", typeof(int));
        profile.SetClaim(new ProfileClaim(age, 18));

        var assumption = new AssumptionDefinition(
            "age-21-plus",
            "The profile represents someone aged 21 or older.",
            p => (int)p.Claims["age"].Value >= 21);

        var result = new ProfileAssumptionResolver().Resolve(profile, assumption);

        Assert.Equal(AssumptionResultKind.NotSatisfied, result.Kind);
        Assert.False(result.IsSatisfied);
    }

    [Fact]
    public void UnknownAssumptionIsNotNotSatisfied()
    {
        var profile = CreateProfile();
        var assumption = new AssumptionDefinition(
            "age-21-plus",
            "The profile represents someone aged 21 or older.",
            p => (int)p.Claims["age"].Value >= 21);

        var result = new ProfileAssumptionResolver().Resolve(profile, assumption);

        Assert.Equal(AssumptionResultKind.Unknown, result.Kind);
    }

    [Fact]
    public void InvalidOperationInAssumptionPredicateProducesUnknown()
    {
        var profile = CreateProfile();
        var assumption = new AssumptionDefinition(
            "host-context",
            "The host context is available for evaluation.",
            _ => throw new InvalidOperationException("Context is unavailable."));

        var result = new ProfileAssumptionResolver().Resolve(profile, assumption);

        Assert.Equal(AssumptionResultKind.Unknown, result.Kind);
    }

    [Fact]
    public void UnexpectedAssumptionPredicateExceptionsPropagate()
    {
        var profile = CreateProfile();
        var assumption = new AssumptionDefinition(
            "malformed-input",
            "Unexpected failures are not silently converted to Unknown.",
            _ => throw new FormatException("Malformed input."));

        Assert.Throws<FormatException>(
            () => new ProfileAssumptionResolver().Resolve(profile, assumption));
    }

    [Fact]
    public void IdentityLinksRemainPrivateToTrustedInfrastructure()
    {
        var canonical = ProfileId.New();
        var publisher = ProfileId.New();
        var store = new ProfileIdentityLinkStore();

        store.Add(new ProfileIdentityLink(
            canonical,
            publisher,
            ProfileIdentityLinkKind.Publisher));

        Assert.True(store.IsLinked(canonical, publisher));
        Assert.Single(store.Links);
    }

    [Fact]
    public void IdentityLinkStoreRejectsSelfLink()
    {
        var id = ProfileId.New();
        var store = new ProfileIdentityLinkStore();

        Assert.Throws<ArgumentException>(
            () => store.Add(new ProfileIdentityLink(
                id,
                id,
                ProfileIdentityLinkKind.Custom)));
    }

    [Fact]
    public void IdentityLinkStoreDoesNotDuplicateLinks()
    {
        var canonical = ProfileId.New();
        var publisher = ProfileId.New();
        var link = new ProfileIdentityLink(
            canonical,
            publisher,
            ProfileIdentityLinkKind.Publisher);
        var store = new ProfileIdentityLinkStore();

        store.Add(link);
        store.Add(link);

        Assert.Single(store.Links);
    }

    [Fact]
    public void IdentityLinkStoreResolvesPairsSymmetricallyWithoutKindFiltering()
    {
        var canonical = ProfileId.New();
        var publisher = ProfileId.New();
        var unrelated = ProfileId.New();
        var store = new ProfileIdentityLinkStore();

        store.Add(new ProfileIdentityLink(
            canonical,
            publisher,
            ProfileIdentityLinkKind.Publisher));

        Assert.True(store.IsLinked(canonical, publisher));
        Assert.True(store.IsLinked(publisher, canonical));
        Assert.False(store.IsLinked(canonical, unrelated));
    }

    [Fact]
    public void IdentityLinkStoreCanRemoveExactLinkKindWithoutRemovingOtherAssociations()
    {
        var canonical = new Profile(ProfileEntityKind.Individual, "Ari");
        var linkedProfile = new Profile(ProfileEntityKind.Individual, "Ari Persona");
        var store = new ProfileIdentityLinkStore();
        var personaLink = new ProfileIdentityLink(
            canonical.Id, linkedProfile.Id, ProfileIdentityLinkKind.Persona);
        var publisherLink = new ProfileIdentityLink(
            canonical.Id, linkedProfile.Id, ProfileIdentityLinkKind.Publisher);
        store.Add(personaLink);
        store.Add(publisherLink);
        var liveView = store.Links;

        Assert.True(store.Remove(personaLink));
        Assert.False(store.Remove(personaLink));
        Assert.DoesNotContain(personaLink, liveView);
        Assert.Contains(publisherLink, liveView);
        Assert.True(store.IsLinked(canonical.Id, linkedProfile.Id));

        Assert.True(store.Remove(publisherLink));
        Assert.False(store.IsLinked(canonical.Id, linkedProfile.Id));
        Assert.Empty(liveView);
        Assert.Throws<ArgumentNullException>(() => store.Remove(null!));
    }

    [Fact]
    public void IdentityLinkStoreRejectsUninitializedLookupIds()
    {
        var store = new ProfileIdentityLinkStore();
        var valid = ProfileId.New();

        Assert.Throws<ArgumentException>(() => store.IsLinked(default, valid));
        Assert.Throws<ArgumentException>(() => store.IsLinked(valid, default));
    }

    [Fact]
    public void IdentityLinkStoreLinksViewIsReadOnlyAndLive()
    {
        var canonical = ProfileId.New();
        var publisher = ProfileId.New();
        var commercial = ProfileId.New();
        var store = new ProfileIdentityLinkStore();
        var view = store.Links;

        store.Add(new ProfileIdentityLink(
            canonical,
            publisher,
            ProfileIdentityLinkKind.Publisher));

        Assert.Single(view);
        Assert.Throws<NotSupportedException>(
            () => ((IList<ProfileIdentityLink>)view).Clear());

        store.Add(new ProfileIdentityLink(
            canonical,
            commercial,
            ProfileIdentityLinkKind.Commercial));

        Assert.Equal(2, view.Count);
    }

    [Fact]
    public void EachProfileOwnsAnIndependentDataLicensePolicyOutsideObserverProjection()
    {
        var owner = CreateProfile();
        var other = CreateProfile();
        var observer = ProfileId.New();

        Assert.NotSame(owner.DataLicensePolicy, other.DataLicensePolicy);
        owner.DataLicensePolicy.Allow("language");
        Assert.False(owner.DataLicensePolicy.CanLicense("language"));

        owner.DataLicensePolicy.Enabled = true;
        Assert.True(owner.DataLicensePolicy.CanLicense("language"));
        Assert.False(other.DataLicensePolicy.CanLicense("language"));

        owner.SetClaim(new ProfileClaim(
            ProfileAttributeDefinition.Create("language", typeof(string)),
            "en-US"));
        owner.SetDisclosureRule(new DisclosureRule("language", DisclosureScope.Public));

        var representation = owner.RepresentTo(observer);
        Assert.Equal("en-US", representation.Claims["language"]);
        Assert.DoesNotContain("DataLicensePolicy", representation.Claims.Keys);
        Assert.DoesNotContain("language-license-policy", representation.Claims.Keys);
    }

    [Fact]
    public void LicensingRequiresExplicitEnablementAndAttributeAllowList()
    {
        var policy = new ProfileDataLicensePolicy();

        policy.Allow("language");
        Assert.False(policy.CanLicense("language"));

        policy.Enabled = true;
        Assert.True(policy.CanLicense("language"));

        Assert.True(policy.Disallow("language"));
        Assert.False(policy.CanLicense("language"));
    }

    [Fact]
    public void AccessRecordCapturesOnlyProfileObserverAndTime()
    {
        var profile = CreateProfile();
        var observer = ProfileId.New();
        var time = DateTimeOffset.UtcNow;

        var record = new ProfileAccessRecord(profile.Id, observer, time);

        Assert.Equal(profile.Id, record.ProfileId);
        Assert.Equal(observer, record.Observer);
        Assert.Equal(time, record.AccessedAt);
    }

    [Fact]
    public void AccessRecordRejectsUninitializedProfileAndObserverIds()
    {
        var profileId = ProfileId.New();
        var observerId = ProfileId.New();
        var time = DateTimeOffset.UtcNow;

        Assert.Throws<ArgumentException>(() => new ProfileAccessRecord(default, observerId, time));
        Assert.Throws<ArgumentException>(() => new ProfileAccessRecord(profileId, default, time));

        var record = new ProfileAccessRecord(profileId, observerId, time);
        Assert.Throws<ArgumentException>(() => { _ = record with { ProfileId = default }; });
        Assert.Throws<ArgumentException>(() => { _ = record with { Observer = default }; });

        var (deconstructedProfile, deconstructedObserver, deconstructedTime) = record;
        Assert.Equal(profileId, deconstructedProfile);
        Assert.Equal(observerId, deconstructedObserver);
        Assert.Equal(time, deconstructedTime);
    }

    [Fact]
    public void AccessRecorderReceivesOnlyEventsExplicitlySubmittedByTheHost()
    {
        var profile = CreateProfile();
        var observer = ProfileId.New();
        var recorder = new CapturingAccessRecorder();

        _ = profile.RepresentTo(observer);
        Assert.Empty(recorder.Records);

        var access = new ProfileAccessRecord(profile.Id, observer, DateTimeOffset.UtcNow);
        recorder.Record(access);

        Assert.Same(access, Assert.Single(recorder.Records));
    }

    private sealed class CapturingAccessRecorder : IProfileAccessRecorder
    {
        public List<ProfileAccessRecord> Records { get; } = [];

        public void Record(ProfileAccessRecord access) => Records.Add(access);
    }

    [Fact]
    public void ExternalIdentityRequiresIssuerAndSubject()
    {
        Assert.Throws<ArgumentException>(() => new ExternalIdentityReference(" ", "subject"));
        Assert.Throws<ArgumentException>(() => new ExternalIdentityReference("issuer", " "));

        var reference = new ExternalIdentityReference("https://identity.example.test", "subject-123");

        Assert.Equal("https://identity.example.test", reference.Issuer);
        Assert.Equal("subject-123", reference.Subject);
    }

    [Fact]
    public void ExternalIdentityBindingRequiresInitializedProfileId()
    {
        var reference = new ExternalIdentityReference("issuer", "subject");

        Assert.Throws<ArgumentException>(
            () => new ProfileExternalIdentityBinding(default, reference));

        var profileId = ProfileId.New();
        var binding = new ProfileExternalIdentityBinding(profileId, reference);

        Assert.Equal(profileId, binding.ProfileId);
        Assert.Equal(reference, binding.ExternalIdentity);
    }

    private static Profile CreateProfile()
    {
        var profile = new Profile(ProfileEntityKind.Individual, "Example");
        profile.SetDisclosureRule(new DisclosureRule("display-name", DisclosureScope.Public));
        profile.SetPublicAvatar("default");
        return profile;
    }

    [Fact]
    public void AssumptionDefinitionsRejectInvalidContractsAndRemainDeconstructable()
    {
        Assert.Throws<ArgumentException>(() =>
            new AssumptionDefinition(" ", "Description", _ => true));
        Assert.Throws<ArgumentException>(() =>
            new AssumptionDefinition("key", " ", _ => true));
        Assert.Throws<ArgumentNullException>(() =>
            new AssumptionDefinition("key", "Description", null!));

        var definition = new AssumptionDefinition("key", "Description", _ => true);
        var (key, description, resolver) = definition;

        Assert.Equal("key", key);
        Assert.Equal("Description", description);
        Assert.Same(definition.Resolver, resolver);
    }

    [Fact]
    public void AssumptionResultsRejectInvalidKeysAndKindsAndRemainDeconstructable()
    {
        Assert.Throws<ArgumentException>(() =>
            new AssumptionResult(" ", AssumptionResultKind.Satisfied));
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new AssumptionResult("age-21-plus", (AssumptionResultKind)int.MaxValue));

        var result = new AssumptionResult("age-21-plus", AssumptionResultKind.Unknown, "insufficient-data");
        Assert.Throws<ArgumentException>(() =>
            _ = result with { AssumptionKey = " " });
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            _ = result with { Kind = (AssumptionResultKind)int.MaxValue });

        var (key, kind, proof) = result;
        Assert.Equal("age-21-plus", key);
        Assert.Equal(AssumptionResultKind.Unknown, kind);
        Assert.Equal("insufficient-data", proof);
        Assert.False(result.IsSatisfied);
    }

    [Fact]
    public void IdentityLinksRejectUninitializedIdsAndUnknownKinds()
    {
        var canonical = ProfileId.New();
        var linked = ProfileId.New();

        Assert.Throws<ArgumentException>(() =>
            new ProfileIdentityLink(default, linked, ProfileIdentityLinkKind.Persona));
        Assert.Throws<ArgumentException>(() =>
            new ProfileIdentityLink(canonical, default, ProfileIdentityLinkKind.Persona));
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new ProfileIdentityLink(canonical, linked, (ProfileIdentityLinkKind)int.MaxValue));

        var link = new ProfileIdentityLink(canonical, linked, ProfileIdentityLinkKind.Persona);
        var (actualCanonical, actualLinked, kind) = link;
        Assert.Equal(canonical, actualCanonical);
        Assert.Equal(linked, actualLinked);
        Assert.Equal(ProfileIdentityLinkKind.Persona, kind);
    }

}
