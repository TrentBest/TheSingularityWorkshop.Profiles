<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" /></a></p>

# Profiles test traceability

## 01 — What

This page maps the checked-in test suite to the public contracts it exercises. It is a source-to-test inventory, not a claim that the tests were executed during this documentation pass.

## 02 — Why

A public type having a focused reference page does not mean every behavior has an automated assertion. This matrix separates direct behavioral assertions from compile-checked consumer examples and makes the remaining test gaps explicit.

## 03 — How: contract-to-test matrix

**Scope inspected:** `tests/TheSingularityWorkshop.Profiles.Tests/ProfileTests.cs`, `ProfileIdentityProjectionTests.cs`, `ConsumerGuideExamplesTests.cs`, and `ProfileDataLicensePolicyTests.cs` on `development`, 2026-12-14. Test names below are present in source. This is a source inventory; execution status is reported separately by the exact-commit CI runs.

| Contract / behavior | Direct test evidence | Coverage assessment |
|---|---|---|
| Entity kinds and profile identity | `AllSupportedEntityKindsCanBeRepresented`, `ProfileIdsAreOpaqueAndUnique` | Direct assertions for supported kinds, initialized IDs, uniqueness, and nonblank formatting |
| Collection encapsulation and representation copying | `PublicCollectionViewsCannotMutateProfileInternals`, `RepresentationCopiesAndProtectsItsClaimsCollection`, `RepresentationRejectsUninitializedProfileIdentity` | Direct assertions for selected read-only/snapshot collection contracts, representation ID validation, and shallow claims copying |
| Attribute definitions and claims | `AttributeDefinitionsValidateEveryPublicConstructionPath`, `ClaimsEnforceDeclaredValueType`, `ClaimsRetainVerificationAndProvenance` | Constructor validation, CLR value-type enforcement, and metadata retention covered; semantic validity and trustworthiness of provenance are not established |
| Disclosure-rule audience contracts | `DisclosureRuleAudienceTypesCannotBeConfused`, `DisclosureRulesRejectUninitializedAudienceIds`, `DisclosureRuleRejectsUninitializedRequesterGroupIds` | Scope-specific audience separation, defensive audience copying, and invalid-ID rejection covered |
| Claim disclosure and projection | `ProfileConfigurationCanBeFluent`, `PublicClaimIsIncluded`, `PrivateClaimDoesNotLeak`, `ExplicitClaimIsVisibleOnlyToAllowedObserver`, `GroupDisclosureRevealsOnlyToGroupMembers`, `RepresentationOverrideCanReplaceSensitiveValue`, `RemovingClaimAlsoRemovesItsDisclosureRule` (including data-license eligibility withdrawal), `RemovingDisclosureRuleRetainsClaimButHidesItFromRepresentations`, `ReplacingClaimWithDifferentValueTypeIsRejectedWithoutChangingPermissions`, `RemovedClaimKeyCanBeReintroducedWithDifferentTypeWithoutOldPermissions` | Main public/private/explicit/group paths, group membership integration, value override, claim removal, stale-rule cleanup, rule withdrawal, and fail-closed rejection of same-key CLR type changes covered |
| Display-name and exclusion behavior | `DisplayNameRequiresItsOwnDisclosureRule`, `DisplayNameDisclosureOverrideReplacesCanonicalDisplayName`, `ExcludedObserverReceivesOnlyMinimalPseudonymousRepresentation`, `RemovingExclusionRestoresNormalRepresentation` | Dedicated assertions for display-name rule/override and exclusion/restore paths; exclusion retains a stable ID across observer projections and is pseudonymous, not unlinkable |
| Avatar selection | `GroupAvatarOverridesPublicAvatar`, `DirectAvatarOverridesGroupAndPublicAvatars`, `RemovingAvatarSelectionsRestoresTheNextFallback`, `AvatarRemovalValidatesObserverAndGroupInputs`, plus `ProfileConfigurationCanBeFluent` | Group/direct precedence, public baseline, observer/group/public selection withdrawal, fallback restoration, missing-selection results, and invalid observer/group inputs are directly asserted |
| Observer/group input validation and composition | `UninitializedObserverIdsAreRejectedAtDisclosureBoundaries`, `RepresentationRejectsUninitializedObserverGroupIds`, `HostSuppliedGroupsAreCombinedWithProfileMembershipWithoutMutatingHostContext` | Rejects default IDs; verifies host-supplied group context combines with Profile-owned membership without mutating the caller's set. Trustworthiness of host-supplied membership remains a host responsibility |
| Group lifecycle and membership | `DefiningAnExistingGroupPreservesItsMembership`, `GroupsManageMembership` | Existing-group reuse and add/contains/remove behavior covered |
| Relationships | `RelationshipsRejectUninitializedEndpointsAndBlankTypes`, `RelationshipsMustBelongToTheirSubject`, `RemovingRelationshipRemovesOnlyTheExactOwnedRelationship` | Endpoint/type validation, subject ownership, exact relationship removal, and independent relationship types covered |
| Public exposure metadata | `PublicDataReportContainsExposureMetadataOnly`, `PublicDataReportIgnoresRulesWithoutMatchingClaims`, `PublicDataReportValidatesIdentityAndDefensivelyCopiesAttributeKeys` | Metadata projection, unmatched-rule filtering, initialized identity, constructor/`with` validation, read-only snapshot, and deconstruction covered; no assertion that metadata proves actual external visibility |
| Assumption definitions and outcomes | `AssumptionDefinitionsRejectInvalidContractsAndRemainDeconstructable`, `AssumptionResultsRejectInvalidKeysAndKindsAndRemainDeconstructable`, `AssumptionCanBeSatisfied`, `AssumptionCanBeNotSatisfied`, `UnknownAssumptionIsNotNotSatisfied`, `InvalidOperationInAssumptionPredicateProducesUnknown`, `UnexpectedAssumptionPredicateExceptionsPropagate`, `SatisfiedAssumptionProofDoesNotClaimAnUnverifiedEvidenceSource` | Definition validation, all three outcomes, both documented Unknown exception mappings, propagation of an unrelated exception, and the evidence-neutral success label for a predicate that reads no claims are directly asserted |
| Identity-link contracts/store | `IdentityLinksRemainPrivateToTrustedInfrastructure`, `IdentityLinkStoreRejectsSelfLink`, `IdentityLinkStoreDoesNotDuplicateLinks`, `IdentityLinkStoreResolvesPairsSymmetricallyWithoutKindFiltering`, `IdentityLinkStoreLinksViewIsReadOnlyAndLive`, `IdentityLinkStoreCanRemoveExactLinkKindWithoutRemovingOtherAssociations`, `IdentityLinksRejectUninitializedIdsAndUnknownKinds`, `OrdinaryRepresentationsDoNotExposePrivateIdentityLinks` | Construction validation, self-link rejection, duplicate suppression, symmetric pair lookup, no kind filtering, read-only live view, exact-link unlink semantics without removing other link kinds, and the absence of identity-link properties from ordinary Profile/ProfileRepresentation projections are directly asserted |
| External identity mapping and store contract | `ExternalIdentityRequiresIssuerAndSubject`, `ExternalIdentityBindingRequiresInitializedProfileId`, `ExternalIdentityCanBeBoundToOnlyOneProfile`, `OneProfileCanHaveMultipleExternalIdentities`, `SameSubjectFromDifferentIssuersAreDistinctExternalIdentities`, `ConcurrentAddsCannotOverwriteTheWinningBinding`, `RemovingBindingUnlinksItWithoutImplyingAuditRetention`, `FindByProfileRejectsUninitializedProfileId`, `OperationsHonorCancellationBeforeAccessingTheStore` | Data construction, atomic uniqueness semantics in the in-memory contract test double, multiple identities per profile, duplicate preservation, unlink behavior, rejection of an uninitialized lookup ID, and cancellation across all four operations are covered. These tests do not prove a production durable adapter, cross-process uniqueness, issuer verification, caller authentication, ownership proof, authorization, or revocation history |
| Licensing policy | `LicensingRequiresExplicitEnablementAndAttributeAllowList`, `EachProfileOwnsAnIndependentDataLicensePolicyOutsideObserverProjection`, and all three tests in `ProfileDataLicensePolicyTests.cs` | Per-profile policy ownership/isolation, separation from observer projection, enablement, allow-list, disallow, key validation, and defensive snapshot covered; transaction authorization and marketplace execution remain host responsibilities |
| Access record | `AccessRecordCapturesOnlyProfileObserverAndTime`, `AccessRecordRejectsUninitializedProfileAndObserverIds`, `AccessRecorderReceivesOnlyEventsExplicitlySubmittedByTheHost` | Record data shape, rejection of default IDs on construction and `with` updates, deconstruction, and explicit recorder handoff are covered with a test double; no production persistence, durability, retention, or tamper-resistance implementation is supplied |
| Consumer onboarding examples | Four tests in `ConsumerGuideExamplesTests.cs` | Claim disclosure, group/avatar, assumption/licensing, and private identity-link examples compile and run as tests; these are examples, not exhaustive contract suites |

### Explicit gaps and limits

- **Assumption resolver exception matrix:** missing claims exercise `KeyNotFoundException` → `Unknown`; a predicate that throws `InvalidOperationException` also maps to `Unknown`; an unrelated `FormatException` propagates rather than being silently reclassified.
- **Access recording:** the repository defines the record and recorder interface. A test double and the Pages fixture demonstrate that the host must explicitly submit an event; neither supplies nor proves production persistence, durability, retention, ordering, or tamper resistance.
- **External identity trust and persistence:** tests validate data construction and the provider-neutral store method contract using a test-only in-memory adapter. They do not prove issuer authenticity, subject ownership, caller authentication, authorization, cross-process atomicity, durable persistence, revocation history, or host/CiAi transaction coordination.
- **Identity-link store:** symmetric lookup and read-only/live collection-view semantics are directly tested. Concurrent access, persistence, and authorization remain outside this in-memory store contract.
- **Persona semantics:** separate profiles and private link categories are represented; there is no first-class persona aggregate, activation workflow, or trusted identity-resolution service in this package.
- **Public data report:** tests cover configured metadata. They do not establish what a particular observer can actually retrieve from a host.
- **Security and integration:** this matrix is not a penetration test, privacy audit, integration test inventory, or proof of deployment configuration.
- **Execution status:** inspecting test source is not running tests. CI/build status must be checked separately for the relevant commit.

## 04 — See it in a minute

Start with [ProfileTests.cs](../../tests/TheSingularityWorkshop.Profiles.Tests/ProfileTests.cs), [ProfileIdentityProjectionTests.cs](../../tests/TheSingularityWorkshop.Profiles.Tests/ProfileIdentityProjectionTests.cs), [ProfileDataLicensePolicyTests.cs](../../tests/TheSingularityWorkshop.Profiles.Tests/ProfileDataLicensePolicyTests.cs), [ProfileExternalIdentityBindingStoreContractTests.cs](../../tests/TheSingularityWorkshop.Profiles.Tests/ProfileExternalIdentityBindingStoreContractTests.cs), and [ConsumerGuideExamplesTests.cs](../../tests/TheSingularityWorkshop.Profiles.Tests/ConsumerGuideExamplesTests.cs).

## 05 — Choose your next step

- [UML inventory](README.md) for structural, sequence, and documentation coverage.
- [Interaction sequences](InteractionSequences.md) for source-backed representation and assumption flows.
- [Type reference index](../Types/README.md) for all 26 inventoried public declarations.
- [Architecture](../ARCHITECTURE.md) and [privacy model](../PRIVACY.md) for ownership and trust boundaries.

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop" width="200" /></p>
