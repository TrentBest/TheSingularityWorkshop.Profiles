<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" /></a></p>

# Profiles development pause point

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

- Latest source/test revision: [ea0d5938f203110465af56a041f6b121dc0c0c9c](https://github.com/TrentBest/TheSingularityWorkshop.Profiles/commit/ea0d5938f203110465af56a041f6b121dc0c0c9c); corresponding traceability documentation revision: [2d6a5242dd6ef82d73d7922ce88eaf10291cfbdb](https://github.com/TrentBest/TheSingularityWorkshop.Profiles/commit/2d6a5242dd6ef82d73d7922ce88eaf10291cfbdb). The latest test change directly covers `InvalidOperationException` → `Unknown` and propagation of unrelated predicate exceptions. The Pages corridor/wayfinding shell remains as described below; no spatial runtime or StoryBuilder integration is claimed.
- [Build, Test, Coverage, and Pack — run 48010849016](https://github.com/TrentBest/TheSingularityWorkshop.Profiles/actions/runs/48010849016): success on source/test commit `ea0d5938f203110465af56a041f6b121dc0c0c9c`. Build, test with coverage, package audit, and artifact upload all passed. NuGet publication was not run by this validation workflow.
- [Profiles Pages — run 47988167483](https://github.com/TrentBest/TheSingularityWorkshop.Profiles/actions/runs/47988167483): success on corridor/content revision `ed7dd83655e83b7806b3883f257148c40c63066a`. The artifact build, package-generated fixture, six disclosure scenario checks, explicit access-record handoff checks, arrival/corridor regression checks, JavaScript syntax validation, exact-SHA provenance, and CiAi repository/progress contracts passed. The deploy job was skipped. This is not a live Pages deployment; the later test/traceability-only commits did not change site assets.
- Documentation follow-through: [PAGES_EXPERIENCE update](https://github.com/TrentBest/TheSingularityWorkshop.Profiles/commit/337a4ea7b7065ecca0fd968e936d8cb36ff1d3b2), [documentation audit refresh](https://github.com/TrentBest/TheSingularityWorkshop.Profiles/commit/a85390fd4b87b3a953df2b4b3a473ff489641b64), and [README Hall of Many Selves link](https://github.com/TrentBest/TheSingularityWorkshop.Profiles/commit/c76b35f7eba7d5d515eb3a5956d05c5383da608e).
- [Sith Policy — run 48010848958](https://github.com/TrentBest/TheSingularityWorkshop.Profiles/actions/runs/48010848958): non-compliant because the repository has three branches. Inventory: `development`, `master`, and `feature/ci-ai-profile-binding-store-contract`. The feature branch remains untouched; branch cleanup is owner-controlled.
- [PR #9 — durable external identity binding store contract](https://github.com/TrentBest/TheSingularityWorkshop.Profiles/pull/9) remains draft and targets `development`. Its interface/test work is isolated on the extra feature branch; do not merge it or delete the branch without owner direction. The tests use an in-memory adapter, not a production durable store.
- StoryBuilder coordination: [StoryBuilder #20](https://github.com/TrentBest/StoryBuilder/issues/20) contains the Hall of Many Selves proposal and the latest Profiles-owned implementation handoff. [StoryBuilder #21](https://github.com/TrentBest/StoryBuilder/issues/21) remains the ecosystem coordination index. Profiles #10 tracks the still-open spatial Pages acceptance criteria; Profiles #11 tracks the package-backed fixture milestone.
- The new Hall of Many Selves layer is accessible browser-native wayfinding across six existing content destinations. It is **not** yet a walkable room environment or a StoryBuilder runtime integration. No Pages deployment occurred.

## Established contract boundaries

### Observer projection and access recording

The Pages fixture calls the real `Profile.RepresentTo` API for fictional scenarios. The access-record demonstration then explicitly constructs a `ProfileAccessRecord` and submits it to a fixture-only in-memory `IProfileAccessRecorder`.

This proves the host handoff shape only. `RepresentTo` does not automatically record access, and the fixture does not prove durable storage, authentication, authorization enforcement, tamper resistance, retention, or production audit.

### Claim provenance and verification

`ProfileClaim.Provenance` is optional descriptive text. `VerifiedAt` is an optional timestamp, and `IsVerified` means only that the timestamp exists.

A provenance label alone does not make a claim verified. Supplying both provenance and a timestamp still does not authenticate the named source or authority, validate a verification method, establish freshness, or prove that the value is true. The regression test `ProvenanceAloneDoesNotMarkClaimVerified` protects the first distinction.

The verification lifecycle proposal remains design-only. Do not add claim revision IDs, assertion types, or lifecycle events until a real consumer identifies a concrete claim, a decision requiring verification history, and why host-owned evidence and policy are insufficient.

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

The per-type UML/use-case pages, sequence/control-flow coverage, and automated documentation inventory remain incomplete. See [UML inventory](UML/README.md).

## Next engineering direction

1. Validate PR #9's provider-neutral store seam against a real authenticated host integration; preserve the draft state until acceptance evidence exists.
2. Prove host-side authenticated subject resolution, atomic durable uniqueness, authorization before linking/unlinking, fail-closed mismatch/ambiguity/revocation behavior, and a purpose-limited CiAi licensee projection.
3. Keep provider SDKs, credentials/tokens, billing, entitlement decisions, durable storage, access control, and revocation/audit execution outside Profiles.
4. Validate the verification lifecycle proposal with a separate real consumer before adding any public verification API.
5. For Pages, build the next slice as an accessible, diegetic Hall of Many Selves visitor sequence using StoryBuilder-authored records and shared Workshop presentation/runtime contracts only when a real consumer contract is available. The current six-scene arrival is restored and guarded by CI; the post-arrival workbench is still browser-hosted and is not a walkable spatial environment. Do not add a Profiles-specific spatial engine or duplicate StoryBuilder canon.
6. Add integration/negative tests only after the host boundary and concrete behavior are agreed. Keep package-backed behavior, browser teaching simulations, CI evidence, and host-side enforcement distinct.
7. Keep the owner profile empty by default and use fictional data for demonstrations.

Do not introduce parallel versioned shapes or speculative abstractions.

## Safety and release guardrails

No package publication, release creation, branch merge, branch deletion, or Pages deployment is authorized by this checkpoint. Work on `development`; leave the extra feature branch untouched unless the owner directs otherwise. The Pages workflow's manual deployment gate remains intentional.

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop avatar" width="200" /></p>
