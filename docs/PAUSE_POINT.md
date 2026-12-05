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

- Latest development commit at this checkpoint: `d5bf646a0ea86ea02ad5202fc996dd383271eb26`.
- [Build, Test, Coverage, and Pack — run 47479137453](https://github.com/TrentBest/TheSingularityWorkshop.Profiles/actions/runs/47479137453): success on parent commit `565c836977b391fa863738a481205d815c0308f7`. Restore, build, tests, coverage, pack, and packed-artifact audit passed. NuGet publication was skipped.
- [Profiles Pages — run 47478221731](https://github.com/TrentBest/TheSingularityWorkshop.Profiles/actions/runs/47478221731): artifact assembly and validation passed on `6809280d48a325fd77fb2cc57b3b4497cd7432ba`; deployment was skipped because the workflow now requires an explicit manual `deploy=true` dispatch.
- [Sith Policy — run 47479137461](https://github.com/TrentBest/TheSingularityWorkshop.Profiles/actions/runs/47479137461): queued when this checkpoint was refreshed. The branch inventory is `development`, `master`, and `feature/ci-ai-profile-binding-store-contract`; the extra branch remains untouched.
- Verification lifecycle design proposal: [docs/VERIFICATION_MODEL.md](VERIFICATION_MODEL.md). This is design documentation only; it adds no public API or verification capability.
- Documentation commits `60849be838bad75178735f92264a0b15d0ad87fb` and `d5bf646a0ea86ea02ad5202fc996dd383271eb26` have validation workflows queued/pending. Refresh this checkpoint after those runs complete.
- Issue [#11](https://github.com/TrentBest/TheSingularityWorkshop.Profiles/issues/11) records the package-backed access-record handoff and provenance milestone.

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

1. Validate the new [verification lifecycle proposal](VERIFICATION_MODEL.md) with a real consumer before turning any concept into a public API. The proposal separates claim state, immutable verification assertions, opaque evidence references, host evaluation, and observer disclosure.
2. Confirm whether consumers need stable claim revision identity; do not add identifiers speculatively.
3. Resolve the minimal provider-neutral outcome vocabulary and the exact semantics of supersession, expiry, dispute, correction, and revocation.
4. Keep verifier authentication, evidence validation, trusted time, policy, persistence, ordering, integrity, retention, audit, and enforcement in the host.
5. Add negative tests only after a concrete behavior and owner are agreed. Continue distinguishing package-backed behavior, browser teaching simulations, CI evidence, and host-side enforcement.
6. Keep the owner profile empty by default and use fictional data for demonstrations.

Do not introduce parallel versioned shapes or speculative abstractions. No new public verification API should be added until its semantics and consumer need are established.

## Safety and release guardrails

No package publication, release creation, branch merge, or branch deletion is authorized by this checkpoint. Work on `development`; leave the extra feature branch untouched unless the owner directs otherwise.

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop avatar" width="200" /></p>
