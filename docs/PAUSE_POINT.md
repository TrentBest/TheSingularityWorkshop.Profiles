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

- Latest source/design commit reviewed: `5ec67174aa7e198bcc0d3921aa679b6ac801349a` ([identity bindings distinguished from claim verification](https://github.com/TrentBest/TheSingularityWorkshop.Profiles/commit/5ec67174aa7e198bcc0d3921aa679b6ac801349a)).
- [Build, Test, Coverage, and Pack — run 47493180912](https://github.com/TrentBest/TheSingularityWorkshop.Profiles/actions/runs/47493180912): success. Restore, build, tests, coverage, pack, and packed-artifact audit passed. NuGet publication was skipped.
- [Profiles Pages — run 47493181030](https://github.com/TrentBest/TheSingularityWorkshop.Profiles/actions/runs/47493181030): static artifact assembly, fixture validation, and CiAi manifest/progress/onboarding checks passed. Deployment was skipped by the explicit manual `deploy=true` gate.
- [Sith Policy — run 47493180911](https://github.com/TrentBest/TheSingularityWorkshop.Profiles/actions/runs/47493180911): non-compliant because three branches exist. Current inventory: `development`, `master`, and `feature/ci-ai-profile-binding-store-contract`. The feature branch remains untouched; the owner handles branch deletion.
- The policy workflow updates its living evidence on `development`; the latest observed evidence refresh is [f8c2b72](https://github.com/TrentBest/TheSingularityWorkshop.Profiles/commit/f8c2b72727579589bb1d8a59ce2ba3a5ff8735b5), recording the same three-branch non-compliant state.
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
5. Add integration/negative tests only after the host boundary and concrete behavior are agreed. Keep package-backed behavior, browser teaching simulations, CI evidence, and host-side enforcement distinct.
6. Keep the owner profile empty by default and use fictional data for demonstrations.

Do not introduce parallel versioned shapes or speculative abstractions.

## Safety and release guardrails

No package publication, release creation, branch merge, branch deletion, or Pages deployment is authorized by this checkpoint. Work on `development`; leave the extra feature branch untouched unless the owner directs otherwise. The Pages workflow's manual deployment gate remains intentional.

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop avatar" width="200" /></p>
