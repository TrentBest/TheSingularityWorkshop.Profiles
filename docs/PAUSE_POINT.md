<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" /></a></p>

# Profiles development pause point

## 2026-12-13 pseudonymous exclusion contract and Pages clarification

- Active branch remains `development`; the required permanent branch set remains exactly `development` + `master`. The current owner-controlled third branch is still `feature/ci-ai-profile-binding-store-contract`; do not delete it or close draft PR #9 automatically.
- Source checkpoint before this pause-point refresh: [`87a946ba0c0855b159d6b28d9fddf1becf0eb2e2`](https://github.com/TrentBest/TheSingularityWorkshop.Profiles/commit/87a946ba0c0855b159d6b28d9fddf1becf0eb2e2). This contains the Pages experience clarification; the preceding focused test assertion is [`b55571b66f8b8840b18013a791935a27137e9c27`](https://github.com/TrentBest/TheSingularityWorkshop.Profiles/commit/b55571b66f8b8840b18013a791935a27137e9c27).
- Clarified a material privacy semantic without changing the public API or runtime behavior: excluded observers receive no display name or claims, but the stable `ProfileId` remains in the representation. This is pseudonymous, not anonymous or unlinkable; representations with the same ID can be correlated.
- Aligned `docs/PRIVACY.md`, `docs/DOMAIN_DEFINITION.md`, `docs/HOW_TO.md`, `docs/PAGES_EXPERIENCE.md`, `site/index.html`, and `docs/UML/TEST_TRACEABILITY.md`. Renamed the regression test to `ExcludedObserverReceivesOnlyMinimalPseudonymousRepresentation` and added an assertion that the stable ID is shared across different observer projections. The host must provide recipient-specific pseudonyms or avoid exposing the stable ID when unlinkability is required; Profiles does not currently implement that facility.
- Exact-head [Build, Test, Coverage, and Pack #49078855368](https://github.com/TrentBest/TheSingularityWorkshop.Profiles/actions/runs/49078855368) passed on source SHA `87a946ba0c0855b159d6b28d9fddf1becf0eb2e2`. Documentation/provenance audit, public-type documentation audit, restore, build, tests with coverage, package pack, and package audit passed. Package artifact ID `16661800563` (136,876 bytes; SHA-256 `595e8f6a83ebc1cdde79431887d28d695d699ccc11327ba540907e69a76fdc69`); test-results artifact ID `16660474500`. NuGet publication was skipped.
- The earlier Pages run associated with the rapid source updates was cancelled by workflow concurrency; a new exact-head Pages artifact validation is expected from the pause-point commit. No Pages deployment is authorized or claimed.
- StoryBuilder coordination: [issue #20 comment 7667735658](https://github.com/TrentBest/StoryBuilder/issues/20#issuecomment-7667735658) records the corrected pseudonymous-exclusion semantics and renews the request for StoryBuilder-authored Profiles destination/room/scene/beat IDs plus an immutable authored-edition digest. No canonical IDs/digest have been supplied; the Hall remains browser-native wayfinding, not a walkable spatial runtime or StoryBuilder runtime integration.
- No Pages deployment, NuGet publication, merge, release, master-branch write, or branch deletion was performed.


## 2026-12-13 deterministic package-fixture checkpoint

- Implementation/documentation checkpoint: [`b7cf8c2d5ae8c90efe57ab1e24524d4d4acda6f3`](https://github.com/TrentBest/TheSingularityWorkshop.Profiles/commit/b7cf8c2d5ae8c90efe57ab1e24524d4d4acda6f3). Work remains on `development`; the intended permanent branch set remains exactly `development` + `master`.
- The Pages fixture now maps random runtime `ProfileId` values to stable fixture-local labels (`profile:canonical`, `profile:persona`, and `observer:access-audit`). The package domain API remains unchanged; opaque runtime GUIDs are not exported in this fictional evidence artifact.
- The Pages workflow generates the .NET 10 fixture twice and byte-compares the JSON before packaging. It also validates the stable labels, schema v4, exact source SHA, six disclosure scenarios, Satisfied/NotSatisfied/Unknown assumptions, private persona-link boundary, explicit in-memory access-recorder handoff, and pinned CiAi contracts.
- [Build/Test/Coverage/Pack #49078458705](https://github.com/TrentBest/TheSingularityWorkshop.Profiles/actions/runs/49078458705) succeeded on this checkpoint. Documentation/provenance audit, public-type documentation audit, restore, build, tests with coverage, package packing, and package audit passed. NuGet publication was skipped.
- [Profiles Pages #49078459061](https://github.com/TrentBest/TheSingularityWorkshop.Profiles/actions/runs/49078459061) succeeded on this checkpoint. Static experience assembly, repeated-fixture byte comparison, package fixture assertions, artifact upload, and pinned CiAi manifest/progress/AgentOnboarding admission checks passed. Artifact ID `16661770576`, 25,848 bytes, SHA-256 `b996dcc8c0d15e4be2ce631870fdfbee7b23031185d8b156868ad9002ba6d67f`. Deployment was skipped.
- [Sith Policy #49078458717](https://github.com/TrentBest/TheSingularityWorkshop.Profiles/actions/runs/49078458717) remains failed because the owner-controlled branch `feature/ci-ai-profile-binding-store-contract` still exists alongside `development` and `master`. Do not delete the branch or close draft PR #9 automatically.
- StoryBuilder #20 remains the canon handoff. Profiles still lacks StoryBuilder-authored stable destination/room/scene/beat IDs and an immutable authored-edition digest; the Hall remains browser-native wayfinding, not a walkable spatial runtime or StoryBuilder runtime integration.
- No Pages deployment, NuGet publication, merge, release, or branch deletion occurred.


## 2026-12-12 ADP and Pages coordination refresh

- Repository: `TrentBest/TheSingularityWorkshop.Profiles`; active work remains on `development`; permanent branch policy remains exactly `development` + `master`.
- Current development head at this inspection: [`1f7526cd3c6599c0276804e14d7e5d833d8a00a1`](https://github.com/TrentBest/TheSingularityWorkshop.Profiles/commit/1f7526cd3c6599c0276804e14d7e5d833d8a00a1). The immediately preceding verified documentation checkpoint is [`5537a7592375790c8816c1d33524e0d5c6097514`](https://github.com/TrentBest/TheSingularityWorkshop.Profiles/commit/5537a7592375790c8816c1d33524e0d5c6097514); the current head is the automated Sith evidence refresh after that checkpoint.
- Exact-checkpoint [Build/Test/Coverage/Pack #49029207328](https://github.com/TrentBest/TheSingularityWorkshop.Profiles/actions/runs/49029207328) succeeded. Restore, build, tests, coverage, package pack and package audit passed; NuGet publication was skipped.
- Exact-checkpoint [Profiles Pages #49029207769](https://github.com/TrentBest/TheSingularityWorkshop.Profiles/actions/runs/49029207769) succeeded. Static experience and package-backed fixture validation passed. Artifact ID `16639919353`, 25,893 bytes, SHA-256 `73121119373152e0ab3cdd5f1466696c67893ca4dae4be0706643bd7f27680dd`; deployment was skipped. This is an artifact validation, not a live Pages deployment.
- [Sith Policy #49029207336](https://github.com/TrentBest/TheSingularityWorkshop.Profiles/actions/runs/49029207336) remains failed because the repository has the owner-controlled extra branch `feature/ci-ai-profile-binding-store-contract` in addition to `development` and `master`. Do not delete the branch or close its draft PR automatically.
- ADP identity integration remains tracked by [Profiles #8](https://github.com/TrentBest/TheSingularityWorkshop.Profiles/issues/8). Profiles supplies provider-neutral identity mapping; the authenticated host owns principal validation and account-link authorization; CiAi owns entitlement and ADP admission; FSM_Execution owns accepted-work lifecycle and execution. A full Profile must never be projected to CiAi as a licensee record.
- Draft [PR #9](https://github.com/TrentBest/TheSingularityWorkshop.Profiles/pull/9) proposes `IProfileExternalIdentityBindingStore`, but its feature branch is divergent and 244 commits behind current `development` (7 commits ahead). Its old contract tests passed on its historical head; that is not current-development validation. Do not merge or port blindly. Reconcile the interface against the current development API, rebase/recreate on the approved branch, and validate atomic uniqueness, multi-issuer binding, unlink/revocation semantics, and host trust boundaries before treating the seam as accepted.
- [StoryBuilder #20](https://github.com/TrentBest/StoryBuilder/issues/20) still lacks canonical Profiles destination/room/scene/beat IDs and an immutable authored-edition digest. StoryBuilder owns canon and spatial/runtime handoff; Profiles owns domain truth and package-backed fictional evidence. The Hall of Many Selves remains browser-native corridor wayfinding, not walkable rooms or a StoryBuilder runtime integration.
- No Pages deployment, NuGet publication, merge, release, or branch deletion was performed or authorized.


## 2026-12-12 observer-group contract continuation

- Added `HostSuppliedGroupsAreCombinedWithProfileMembershipWithoutMutatingHostContext` to `ProfileTests.cs`. It verifies that Profile-owned membership and trusted host-supplied group IDs contribute independently to group-scoped disclosure, and that `RepresentTo` does not mutate the caller's group set.
- Updated [test traceability](UML/TEST_TRACEABILITY.md) to distinguish validation/composition coverage from the host's responsibility to establish trustworthy membership context.
- Exact test commit: [`9e65a0ce12d605f91865a4de1454b5bc287b0603`](https://github.com/TrentBest/TheSingularityWorkshop.Profiles/commit/9e65a0ce12d605f91865a4de1454b5bc287b0603). Exact traceability checkpoint: [`e2cd46c2fcfd690952d72550566eba6e28a0fee9`](https://github.com/TrentBest/TheSingularityWorkshop.Profiles/commit/e2cd46c2fcfd690952d72550566eba6e28a0fee9).
- [Build, Test, Coverage, and Pack #49029003788](https://github.com/TrentBest/TheSingularityWorkshop.Profiles/actions/runs/49029003788) passed on the exact traceability checkpoint: 59 tests passed, zero failed/skipped; package pack and package audit succeeded; NuGet publication skipped.
- [Profiles Pages #49029003998](https://github.com/TrentBest/TheSingularityWorkshop.Profiles/actions/runs/49029003998) passed on the exact checkpoint. Artifact-only static site, package fixture, Mirror Gallery, exact-build provenance, and pinned CiAi checks passed. Artifact ID `16639897267`, 25,884 bytes, SHA-256 `ad7c292df7fd242e3f43306f33dda6e086e43008933a7c98ae0b508062e0890a`. Deploy job skipped.
- [Sith Policy #49029003707](https://github.com/TrentBest/TheSingularityWorkshop.Profiles/actions/runs/49029003707) failed because the branch inventory remains `development`, `feature/ci-ai-profile-binding-store-contract`, and `master`. The feature branch and draft PR #9 remain untouched and owner-controlled.
- The current `development` head [`ef8e643755868e43fb222a6de9c348fbfe233767`](https://github.com/TrentBest/TheSingularityWorkshop.Profiles/commit/ef8e643755868e43fb222a6de9c348fbfe233767) is an automated `assets/sith-policy.json` evidence refresh only; comparing it with `e2cd46c` shows no source or documentation changes.
- StoryBuilder #20 remains the canonical narrative handoff. The latest comments still contain no StoryBuilder-authored Profiles room/scene/beat IDs or immutable authored-edition digest. The Hall of Many Selves remains a proposal; no spatial runtime or StoryBuilder runtime integration is claimed.

## 2026-12-12 continuation checkpoint

- Latest implementation/documentation checkpoint: [2ebf6f005fe63aa7fffcabed773c0976ad960b5d](https://github.com/TrentBest/TheSingularityWorkshop.Profiles/commit/2ebf6f005fe63aa7fffcabed773c0976ad960b5d). The current `development` head may advance through automated Sith-policy evidence refreshes that modify `assets/sith-policy.json` only; compare before treating such metadata commits as source changes.
- [Build, Test, Coverage, and Pack — run 48950192038](https://github.com/TrentBest/TheSingularityWorkshop.Profiles/actions/runs/48950192038) passed on exact revision `2ebf6f005fe63aa7fffcabed773c0976ad960b5d`. Documentation/provenance audit, public-type documentation coverage audit, restore/build, tests with coverage, package packing, and package audit passed. NuGet publication was skipped.
- [Profiles Pages — run 48950192615](https://github.com/TrentBest/TheSingularityWorkshop.Profiles/actions/runs/48950192615) passed on exact revision `2ebf6f005fe63aa7fffcabed773c0976ad960b5d`. Static experience assembly, schema-v4 package fixture, Mirror Gallery assertions, exact-build provenance, and pinned CiAi repository/progress/admission contracts passed. Artifact SHA-256: `404efa09badc30955dfa80189e991d6b86d6ce256afa49edb194c394353e1b51`. Deployment was skipped.
- [Sith Policy — run 48950192040](https://github.com/TrentBest/TheSingularityWorkshop.Profiles/actions/runs/48950192040) failed because the repository still has three branches: `development`, `master`, and `feature/ci-ai-profile-binding-store-contract`. The feature branch and draft PR #9 remain untouched; branch cleanup is owner-controlled.
- The package-backed fixture is now schema `profiles.package-observer-fixture.v4`. It creates two separate fictional Profiles, adds a private `ProfileIdentityLinkKind.Persona` through the real `ProfileIdentityLinkStore`, verifies symmetric lookup, and checks that ordinary `ProfileRepresentation` objects expose no identity-link metadata. The Mirror Gallery presents the trusted-infrastructure view separately from ordinary observer projection.
- StoryBuilder coordination updates: [#20 comment 7647793052](https://github.com/TrentBest/StoryBuilder/issues/20#issuecomment-7647793052) and [#21 comment 7647793605](https://github.com/TrentBest/StoryBuilder/issues/21#issuecomment-7647793605). Profiles tracking updates: [#10 comment 7647815777](https://github.com/TrentBest/TheSingularityWorkshop.Profiles/issues/10#issuecomment-7647815777) and [#11 comment 7647815249](https://github.com/TrentBest/TheSingularityWorkshop.Profiles/issues/11#issuecomment-7647815249). Canonical Profiles destination/room/scene/beat IDs and an immutable authored-edition digest are still outstanding. No StoryBuilder canon or spatial runtime integration is claimed.

## Current verified snapshot

- Repository: `TrentBest/TheSingularityWorkshop.Profiles`
- Working branch: `development`
- Intended permanent branches: `master` and `development` only
- Target framework: `.NET 10`
- Package version in project metadata: `0.1.0-alpha.1`
- NuGet publication: not authorized; owner authorization is required for every release.

This page is a hand-maintained checkpoint, not a live status feed. Refresh commit IDs, workflow runs, package-feed status, and test evidence before using it for a release decision.

## Product boundary

Profiles owns reusable entity/profile semantics, typed claims, disclosure rules, groups, relationships, observer representations, assumption outcomes, identity-link contracts, exposure metadata, access-record contracts, and opt-in data-license policy.

The consuming host owns persistence, authentication, transport, rendering, verification authority, transaction execution, jurisdiction decisions, and enforcement. CiAi owns licensee entitlements and ADP admission policy.

## Latest verified engineering evidence

- Latest implementation/documentation revision: [2415486399937c18b2f8d0c63692ae45a2db9958](https://github.com/TrentBest/TheSingularityWorkshop.Profiles/commit/2415486399937c18b2f8d0c63692ae45a2db9958). The current development head may be ahead only by automated Sith-policy evidence refreshes in assets/sith-policy.json; compare before treating those metadata commits as source changes.
- [Build, Test, Coverage, and Pack — run 48471199418](https://github.com/TrentBest/TheSingularityWorkshop.Profiles/actions/runs/48471199418): success on exact source revision 1a0b3264. Documentation/provenance audit, public-type documentation coverage audit, restore, build, tests with coverage, package audit, and artifact uploads passed. NuGet publication was skipped.
- [Profiles Pages — run 48471199967](https://github.com/TrentBest/TheSingularityWorkshop.Profiles/actions/runs/48471199967): success on exact source revision 1a0b3264. The arrival replay/accessibility assertions, static experience assembly, package-backed fixture checks, Pages artifact upload, and pinned CiAi manifest/progress/admission checks passed. Artifact SHA-256: 11dc4fd6298f3c455c1fdce4e657d882b69c8221991a8bddef24a33a741f0f28. Deploy job was skipped; this is not a live Pages deployment.
- [Sith Policy — run 48471199453](https://github.com/TrentBest/TheSingularityWorkshop.Profiles/actions/runs/48471199453): failed only because the third branch feature/ci-ai-profile-binding-store-contract remains alongside development and master. Branch cleanup is owner-controlled.
- Pause-point revision: [d4e1f1d11e8736f2f4b8bcaf726a213129817c64](https://github.com/TrentBest/TheSingularityWorkshop.Profiles/commit/d4e1f1d11e8736f2f4b8bcaf726a213129817c64) records the preceding exact source/artifact evidence. [Build/Test/Coverage/Pack #48471448998](https://github.com/TrentBest/TheSingularityWorkshop.Profiles/actions/runs/48471448998) and [Profiles Pages #48471449453](https://github.com/TrentBest/TheSingularityWorkshop.Profiles/actions/runs/48471449453) both passed on that pause-point revision; the Pages artifact SHA-256 is d9606b6d0040dde43a89088a976660eaf65d089cb2b4bfc7e0ec208b2b5fd3bb. Pages deploy and NuGet publish were skipped. [Sith Policy #48471449008](https://github.com/TrentBest/TheSingularityWorkshop.Profiles/actions/runs/48471449008) remains failed for the known third branch.

- Pages cinematic follow-through: site/index.html now has a persistent Replay arrival control, explicit overlay visibility semantics, focus restoration, and the existing opt-in audio/reduced-motion behavior. The Pages workflow checks the replay wiring. Profiles follows StoryBuilder's [Repository Cinematic and Navigation Contract](https://github.com/TrentBest/StoryBuilder/blob/development/docs/REPOSITORY_CINEMATIC_AND_NAVIGATION_CONTRACT.md); current navigation remains browser-native wayfinding, not FPS/RPG movement.
- StoryBuilder #20 remains the canonical narrative handoff. Its proposed Hall of Many Selves and mystery direction are recorded, but no StoryBuilder-authored canonical Profiles room/scene/beat IDs and immutable authored revision digest have been supplied. Do not invent canon or claim runtime integration.
- Latest identity-projection privacy test: [b7643dde95fc0d91034d79d1e721fe2fe9dffb4b](https://github.com/TrentBest/TheSingularityWorkshop.Profiles/commit/b7643dde95fc0d91034d79d1e721fe2fe9dffb4b) adds `OrdinaryRepresentationsDoNotExposePrivateIdentityLinks`, asserting that a trusted in-memory identity link does not appear as a property on ordinary `Profile` or `ProfileRepresentation` objects. [Build/Test/Coverage/Pack run 48238762917](https://github.com/TrentBest/TheSingularityWorkshop.Profiles/actions/runs/48238762917) passed the documentation/provenance audit, restore, build, tests with coverage, package audit, and artifact uploads on that exact test commit. NuGet publication was skipped.
- Follow-up documentation commits: [d171a1ab](https://github.com/TrentBest/TheSingularityWorkshop.Profiles/commit/d171a1ab7f6de4745109fd05e425e30c35f39d13) clarifies that a persona is a separate Profile plus a private link category—not a first-class persona aggregate or activation API; [c0e7705e](https://github.com/TrentBest/TheSingularityWorkshop.Profiles/commit/c0e7705e485c922799c91cd58c1ce4774e6bdbd0) updates source-to-test traceability; [eea6e329](https://github.com/TrentBest/TheSingularityWorkshop.Profiles/commit/eea6e3294b510488538782752b63f9fae7b02466) documents the proposed mystery direction and cross-repository ownership. At that earlier checkpoint the final documentation commit had not yet been validated. Subsequent exact-head build and Pages validations are recorded in the 2026-12-10 continuation entries above.
- [Sith Policy — run 48238762882](https://github.com/TrentBest/TheSingularityWorkshop.Profiles/actions/runs/48238762882): failed because the third branch remains. Current branch inventory: `development`, `master`, and `feature/ci-ai-profile-binding-store-contract`. No branch was deleted.
 This adds direct tests for symmetric identity-link lookup and the read-only/live `Links` view. The earlier assumption-resolver exception tests remain in [ea0d5938f203110465af56a041f6b121dc0c0c9c](https://github.com/TrentBest/TheSingularityWorkshop.Profiles/commit/ea0d5938f203110465af56a041f6b121dc0c0c9c). Traceability updates: [0fee7e0c](https://github.com/TrentBest/TheSingularityWorkshop.Profiles/commit/0fee7e0c7a269ce0407a24ccbecaf9ed8c4b6e1e) and [0e5e326f](https://github.com/TrentBest/TheSingularityWorkshop.Profiles/commit/0e5e326f951d25ce5728f0f8c14bfee5ff5b502b); focused identity-store type-page update: [d4bf8ede](https://github.com/TrentBest/TheSingularityWorkshop.Profiles/commit/d4bf8ede1ba879407e951c46de15ba9ca934cc8d). The Pages corridor/wayfinding shell remains as described below; no spatial runtime or StoryBuilder runtime integration is claimed.
- [Build, Test, Coverage, and Pack — run 48202327222](https://github.com/TrentBest/TheSingularityWorkshop.Profiles/actions/runs/48202327222): success on test commit `fa2f1a8f1af394b4feef3617dcd5979bdbfb2b37`. Build, tests with coverage, package audit, and artifact uploads all passed. NuGet publication was skipped.
- [Profiles Pages — run 48010982129](https://github.com/TrentBest/TheSingularityWorkshop.Profiles/actions/runs/48010982129): success on checkpoint commit `eb6cba1fa67fec4056543b2083ccf6b03ca47ea2`. Static experience assembly, Pages artifact upload, exact-SHA/CiAi manifest and progress validation all passed. The deploy job was skipped; this is not a live Pages deployment.
- Documentation follow-through: [PAGES_EXPERIENCE update](https://github.com/TrentBest/TheSingularityWorkshop.Profiles/commit/337a4ea7b7065ecca0fd968e936d8cb36ff1d3b2), [documentation audit refresh](https://github.com/TrentBest/TheSingularityWorkshop.Profiles/commit/a85390fd4b87b3a953df2b4b3a473ff489641b64), [README Hall of Many Selves link](https://github.com/TrentBest/TheSingularityWorkshop.Profiles/commit/c76b35f7eba7d5d515eb3a5956d05c5383da608e), [UML inventory scope/link correction](https://github.com/TrentBest/TheSingularityWorkshop.Profiles/commit/61aed9352f1eb92a21fd7876badfa47b7ca302fb), and the identity-link traceability/type-reference updates listed above.
- [Sith Policy — run 48010981450](https://github.com/TrentBest/TheSingularityWorkshop.Profiles/actions/runs/48010981450): non-compliant because the repository has three branches. Inventory: `development`, `master`, and `feature/ci-ai-profile-binding-store-contract`. The feature branch remains untouched; branch cleanup is owner-controlled.
- [PR #9 — durable external identity binding store contract](https://github.com/TrentBest/TheSingularityWorkshop.Profiles/pull/9) remains draft and targets `development`. Its interface/test work is isolated on the extra feature branch; do not merge it or delete the branch without owner direction. The tests use an in-memory adapter, not a production durable store.
- StoryBuilder coordination: [StoryBuilder #20](https://github.com/TrentBest/StoryBuilder/issues/20) contains the Hall of Many Selves proposal and Profiles' latest handoff comment [#7536705883](https://github.com/TrentBest/StoryBuilder/issues/20#issuecomment-7536705883), requesting canonical authored room/scene references and exact revision/hash. No StoryBuilder-authored room records have been supplied in that issue yet. [StoryBuilder #21](https://github.com/TrentBest/StoryBuilder/issues/21) remains the ecosystem coordination index. Profiles #10 tracks the still-open spatial Pages acceptance criteria; Profiles #11 tracks the package-backed fixture milestone and latest test comment [#7536706360](https://github.com/TrentBest/TheSingularityWorkshop.Profiles/issues/11#issuecomment-7536706360).
- The new Hall of Many Selves layer is accessible browser-native wayfinding across six existing content destinations. It is **not** yet a walkable room environment or a StoryBuilder runtime integration. No Pages deployment occurred.

## Established contract boundaries

### Observer projection and access recording

The Pages fixture calls the real `Profile.RepresentTo` API for fictional scenarios. The access-record demonstration then explicitly constructs a `ProfileAccessRecord` and submits it to a fixture-only in-memory `IProfileAccessRecorder`.

This proves the host handoff shape only. `RepresentTo` does not automatically record access, and the fixture does not prove durable storage, authentication, authorization enforcement, tamper resistance, retention, or production audit.

### Claim provenance and verification

`ProfileClaim.Provenance` is optional descriptive text. `VerifiedAt` is an optional timestamp, and `IsVerified` means only that the timestamp exists.

A provenance label alone does not make a claim verified. Supplying both provenance and a timestamp still does not authenticate the named source or authority, validate a verification method, establish freshness, or prove that the value is true. The regression test `ProvenanceAloneDoesNotMarkClaimVerified` protects the first distinction.

The verification lifecycle proposal remains design-only. Do not add claim revision IDs, assertion types, or lifecycle events until a real consumer identifies a concrete claim, a decision requiring verification history, and why host-owned evidence and policy are insufficient.

### Persona and private identity-link semantics

A persona is represented by a separate `Profile` with its own `ProfileId`, optionally associated through `ProfileIdentityLinkKind.Persona`. Profiles does not currently provide a first-class persona aggregate, active-persona switching API, or trusted identity-resolution service. `ProfileIdentityLinkStore` is an in-memory trusted-infrastructure collection; ordinary `ProfileRepresentation` does not expose identity links. The regression test `OrdinaryRepresentationsDoNotExposePrivateIdentityLinks` protects this projection boundary. A link kind does not prove common ownership, authenticate either profile, or authorize a caller.

### External identity binding and CiAi admission

Issue [#8](https://github.com/TrentBest/TheSingularityWorkshop.Profiles/issues/8) defines the host-facing requirement: resolve an authenticated provider subject plus issuer context to one stable `ProfileId`, then pass only an allowlisted licensee identity to CiAi.

Draft [PR #9](https://github.com/TrentBest/TheSingularityWorkshop.Profiles/pull/9) proposes `IProfileExternalIdentityBindingStore` with atomic external-identity uniqueness, lookup by identity/profile, and unlink operations. Its tests use an in-memory concurrent dictionary; they validate the interface contract, not a production durable adapter.

The store does not authenticate callers, authorize account linking, prove ownership, persist revocation/audit history, or grant entitlement. The host must derive issuer/subject from a validated principal, authorize mapping changes, supply durable storage and lifecycle/audit handling, fail closed on ambiguous or revoked mappings, and produce the minimal CiAi projection. CiAi remains authoritative for entitlement and ADP admission. PR #9 remains draft; do not merge it as a substitute for host integration or acceptance proof.

## Current documentation and test assets

- README and Gallery
- Consumer guide and task recipes
- Architecture, domain definition, privacy, theory, and API map
- Package-backed Pages fixture under `tools/PagesFixture`
- Test traceability matrix: [docs/UML/TEST_TRACEABILITY.md](UML/TEST_TRACEABILITY.md)
- Focused type documentation under `docs/Types`

Focused type pages now cover all 25 root-level public declarations and CI checks their presence in the type index, API map, and UML inventory. Target-centered per-type UML/use-case pages, sequence/control-flow coverage, and deeper source-to-test traceability remain incomplete. See [UML inventory](UML/README.md).

## Next engineering direction

1. Validate PR #9's provider-neutral store seam against a real authenticated host integration; preserve the draft state until acceptance evidence exists.
2. Prove host-side authenticated subject resolution, atomic durable uniqueness, authorization before linking/unlinking, fail-closed mismatch/ambiguity/revocation behavior, and a purpose-limited CiAi licensee projection.
3. Keep provider SDKs, credentials/tokens, billing, entitlement decisions, durable storage, access control, and revocation/audit execution outside Profiles.
4. Validate the verification lifecycle proposal with a separate real consumer before adding any public verification API.
5. For Pages, build the next slice as an accessible, diegetic Hall of Many Selves visitor sequence using StoryBuilder-authored records and shared Workshop presentation/runtime contracts only when a real consumer contract is available.

6. Explore the proposed original first-person mystery direction through StoryBuilder #20 comment [#7541749612](https://github.com/TrentBest/StoryBuilder/issues/20#issuecomment-7541749612), building on [StoryBuilder #16](https://github.com/TrentBest/StoryBuilder/issues/16) and [Experiences #71](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/issues/71). StoryBuilder must author the case and clue provenance; Experiences owns deduction/solver validation; Profiles contributes only fictional identity/persona/disclosure behavior. This remains a proposal pending canonical authored records and verified presentation/runtime contracts.
 The current six-scene arrival is restored and guarded by CI; the post-arrival workbench is still browser-hosted and is not a walkable spatial environment. Do not add a Profiles-specific spatial engine or duplicate StoryBuilder canon.
6. Add integration/negative tests only after the host boundary and concrete behavior are agreed. Keep package-backed behavior, browser teaching simulations, CI evidence, and host-side enforcement distinct.
7. Keep the owner profile empty by default and use fictional data for demonstrations.

Do not introduce parallel versioned shapes or speculative abstractions.

## Safety and release guardrails

No package publication, release creation, branch merge, branch deletion, or Pages deployment is authorized by this checkpoint. Work on `development`; leave the extra feature branch untouched unless the owner directs otherwise. The Pages workflow's manual deployment gate remains intentional.

## 2026-12-13 privacy/Pages verification checkpoint

- Development checkpoint: [3d899812b2908e88adc8bb1b629ea9a31ccb8bbe](https://github.com/TrentBest/TheSingularityWorkshop.Profiles/commit/3d899812b2908e88adc8bb1b629ea9a31ccb8bbe) clarifies the visitor-facing fixture labels in the Mirror Gallery. The UI now identifies these as stable fixture-local labels, not runtime `ProfileId` values, and explains why opaque runtime IDs are not exported.
- Privacy wording was aligned in [README checkpoint](https://github.com/TrentBest/TheSingularityWorkshop.Profiles/commit/3c483c72555f3a8d282d1ddd942a2d8b7c6da343) and [architecture checkpoint](https://github.com/TrentBest/TheSingularityWorkshop.Profiles/commit/0d91fcc7bf6f3a96f7dfc8f7e843c2385d2a5828): excluded observer output is minimal and pseudonymous, not anonymous or unlinkable, because the stable ProfileId remains.
- [Build/Test/Coverage/Pack #49078907825](https://github.com/TrentBest/TheSingularityWorkshop.Profiles/actions/runs/49078907825) passed on the privacy documentation checkpoint; the NuGet publish job was skipped.
- [Pages validation #49078908059](https://github.com/TrentBest/TheSingularityWorkshop.Profiles/actions/runs/49078908059) passed its build and CiAi manifest/progress checks. Deploy was skipped. Artifact [16660948973](https://github.com/TrentBest/TheSingularityWorkshop.Profiles/actions/runs/49078908059) is 26,086 bytes with SHA-256 `f3261fd1fa2669bffdbf269b483dbbd8411aa52bf0e8f79c3a0f5ae017c23a1f`.
- [Sith Policy #49078907828](https://github.com/TrentBest/TheSingularityWorkshop.Profiles/actions/runs/49078907828) remains failed because the owner-controlled branch `feature/ci-ai-profile-binding-store-contract` remains beside `development` and `master`. Do not delete the branch or close draft PR #9 automatically.
- StoryBuilder issue [#20](https://github.com/TrentBest/StoryBuilder/issues/20) still contains no StoryBuilder-authored canonical Profiles destination/room/scene/beat IDs or immutable authored-edition digest. The Pages exhibit remains browser-native and package-backed; it is not a walkable spatial runtime or a StoryBuilder runtime integration.
- The next integration milestone remains issue [#8](https://github.com/TrentBest/TheSingularityWorkshop.Profiles/issues/8): reconcile the provider-neutral binding-store proposal with current `development`, then prove host-authenticated resolution, atomic durable uniqueness, authorization of link changes, fail-closed revocation/ambiguity handling, and a minimum allowlisted CiAi licensee projection. Draft [PR #9](https://github.com/TrentBest/TheSingularityWorkshop.Profiles/pull/9) remains historical proposal evidence, not an accepted implementation; its old feature branch is divergent and must not be merged or ported blindly.
- No runtime identity behavior changed in this checkpoint. No Pages deployment, NuGet publication, merge, release, or branch deletion occurred.

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop avatar" width="200" /></p>
