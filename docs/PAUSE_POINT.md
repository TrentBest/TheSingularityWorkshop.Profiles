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

The consuming host owns persistence, authentication, transport, rendering, verification authority, transaction execution, jurisdiction decisions, and enforcement.

## Latest verified engineering evidence

- Development commit: `a18b90cc942fb8ff67c77954d6844a523ff4402f`.
- [Build, Test, Coverage, and Pack — run 47066400425](https://github.com/TrentBest/TheSingularityWorkshop.Profiles/actions/runs/47066400425): success. Restore, build, tests, coverage, pack, and packed-artifact audit completed successfully. NuGet publication was skipped.
- [Profiles Pages — run 47066400994](https://github.com/TrentBest/TheSingularityWorkshop.Profiles/actions/runs/47066400994): success. The package-backed fixture and static experience were assembled, validated, and deployed.
- [Sith Policy — run 47066400420](https://github.com/TrentBest/TheSingularityWorkshop.Profiles/actions/runs/47066400420): failed because the repository still has an additional feature branch beyond the intended two. It was deliberately left untouched; the owner handles branch deletion.
- Issue [#11](https://github.com/TrentBest/TheSingularityWorkshop.Profiles/issues/11) records the package-backed access-record handoff and this provenance milestone.

## Established contract boundaries

### Observer projection and access recording

The Pages fixture calls the real `Profile.RepresentTo` API for fictional scenarios. The access-record demonstration then explicitly constructs a `ProfileAccessRecord` and submits it to a fixture-only in-memory `IProfileAccessRecorder`.

This proves the host handoff shape only. `RepresentTo` does not automatically record access, and the fixture does not prove durable storage, authentication, authorization enforcement, tamper resistance, retention, or production audit.

### Claim provenance and verification

`ProfileClaim.Provenance` is optional descriptive text. `VerifiedAt` is an optional timestamp, and `IsVerified` means only that the timestamp exists.

A provenance label alone does not make a claim verified. Supplying both provenance and a timestamp still does not authenticate the named source or authority, validate a verification method, establish freshness, or prove that the value is true. The regression test `ProvenanceAloneDoesNotMarkClaimVerified` protects the first distinction.

The current claim model is intentionally not presented as a cryptographic attestation or complete verification system. Authority authentication, proof validation, policy, and enforcement remain host responsibilities.

## Current documentation and test assets

- README and Gallery
- Consumer guide and task recipes
- Architecture, domain definition, privacy, theory, and API map
- Package-backed Pages fixture under `tools/PagesFixture`
- Test traceability matrix: [docs/UML/TEST_TRACEABILITY.md](UML/TEST_TRACEABILITY.md)
- Focused type documentation under `docs/Types`

The per-type UML/use-case pages, sequence/control-flow coverage, and automated documentation inventory remain incomplete. See [UML inventory](UML/README.md).

## Next engineering direction

1. Define the *meaning* of a verification event before adding API or versioned data shapes. Keep descriptive provenance, verifier identity, verification method, evidence reference, outcome, timestamp, freshness/expiry, and later dispute or revocation as separate concepts rather than overloading one string and one timestamp.
2. Make the trust boundary explicit: the host authenticates the verifier and validates evidence; Profiles may define provider-neutral vocabulary only where that vocabulary is genuinely reusable.
3. Decide whether verification history belongs in immutable events separate from the current claim value. Specify correction, supersession, expiry, and revocation semantics before implementation.
4. Add negative tests for missing, stale, disputed, or revoked verification only after the corresponding behavior is defined.
5. Continue distinguishing package-backed behavior, illustrative browser interactions, CI evidence, and host-side enforcement.
6. Keep the owner profile empty by default and use fictional data for demonstrations.

Do not introduce parallel versioned shapes or speculative abstractions. No new public verification API should be added until its semantics and consumer need are established.

## Safety and release guardrails

No package publication, release creation, branch merge, or branch deletion is authorized by this checkpoint. Work on `development`; leave the extra feature branch untouched unless the owner directs otherwise.

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop avatar" width="200" /></p>
