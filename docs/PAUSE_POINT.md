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

- Exact current `development` source head: [`d420e93e66022b56585437f5951ca00aeb9f623c`](https://github.com/TrentBest/TheSingularityWorkshop.Profiles/commit/d420e93e66022b56585437f5951ca00aeb9f623c), a Sith-policy evidence refresh after the implementation commits below.
- [Build, Test, Coverage, and Pack — run 47693721149](https://github.com/TrentBest/TheSingularityWorkshop.Profiles/actions/runs/47693721149): success on source commit `5c6cf95111e732ef4cd453469536eccbba00351a). Documentation/visual-provenance audit, restore, build, tests, coverage, pack, and packed-artifact audit passed. NuGet publication was skipped.
- [Profiles Pages — run 47693721446](https://github.com/TrentBest/TheSingularityWorkshop.Profiles/actions/runs/47693721446): success on the same source commit. Static experience assembly, .NET package fixture generation, six disclosure-scenario checks, explicit access-record handoff checks, arrival controls/reduced-motion/CSS regression checks, inline JavaScript syntax validation, exact-SHA provenance, artifact upload, and CiAi manifest/progress/AgentOnboarding validation passed. The deploy job was skipped by the explicit manual `deploy=true` gate; this is artifact validation, not a live deployment.
- [Sith Policy — run 47693721208](https://github.com/TrentBest/TheSingularityWorkshop.Profiles/actions/runs/47693721208): non-compliant because three branches exist. Current inventory: `development`, `master`, and `feature/ci-ai-profile-binding-store-contract`. The feature branch remains untouched; branch cleanup is owner-controlled.
- The latest policy evidence refresh is [d420e93e](https://github.com/TrentBest/TheSingularityWorkshop.Profiles/commit/d420e93e66022b56585437f5951ca00aeb9f623c), recording the same three-branch non-compliant state.
- Recent validated experience/documentation fixes: [arrival cinematic restored](https://github.com/TrentBest/TheSingularityWorkshop.Profiles/commit/ada42f4ab4767ea397671be5d8d54c33851de5eb), [README publication boundary corrected](https://github.com/TrentBest/TheSingularityWorkshop.Profiles/commit/baa99143157e056602cdc5a3355c7b807b3b8030), [Pages experience boundaries aligned](https://github.com/TrentBest/TheSingularityWorkshop.Profiles/commit/c9c8c1494f06c1d48a8c7d8736c7297f8c24e544), and [arrival regression guard corrected](https://github.com/TrentBest/TheSingularityWorkshop.Profiles/commit/5c6cf95111e732ef4cd453469536eccbba00351a).
- StoryBuilder coordination: [issue #21 Profiles evidence refresh](https://github.com/TrentBest/StoryBuilder/issues/21) asks StoryBuilder to mark the existing Profiles destination partial while keeping `canonicalRoute: null` until an authorized deployment and independent live inspection.
- Verification lifecycle proposal: [docs/VERIFICATION_MODEL.md](VERIFICATION_MODEL.md). Design documentation only; it adds no public API or verification capability.
- Issue [#11](https://github.com/TrentBest/TheSingularityWorkshop.Profiles/issues/11) records the package-backed access-record handoff and provenance milestone.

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
