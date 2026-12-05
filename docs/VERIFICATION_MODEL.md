<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" /></a></p>

# Verification model — design proposal

**Status:** design proposal only. This document does not define a public API, authorize a verifier, or claim that the current package performs verification.

## Purpose

A profile claim is a statement with a typed value. A verification assertion is evidence that an identified authority evaluated a particular version of that statement under a particular method and reached a particular outcome.

Those are different domain facts with different lifetimes. The current `ProfileClaim` intentionally remains a small value object: `VerifiedAt` is a timestamp supplied by the caller, `IsVerified` means only that the timestamp exists, and `Provenance` is descriptive text. Neither property authenticates a source, validates evidence, or proves truth.

This proposal keeps that honest baseline while giving future consumers a coherent design to evaluate before any public type is introduced.

## Recommended separation

1. **Claim state** — the current value and semantic definition held by a profile.
2. **Verification assertion** — an immutable historical statement that an authority evaluated a specific claim revision/value.
3. **Evidence reference** — an opaque locator or identifier supplied by the host. Profiles does not fetch, retain, interpret, or authenticate the evidence.
4. **Evaluation** — a host-side decision about whether an assertion is applicable and acceptable *now*, under the host's trust and policy rules.
5. **Disclosure** — the existing observer projection decision. A verification assertion must not silently override disclosure rules.

Do not put a mutable `IsVerified` status on the claim and do not overload `Provenance` with verifier identity, method, evidence, or outcome.

## Verification assertion facts

If a reusable consumer need is demonstrated, an assertion should be able to distinguish these facts without implying that Profiles validates them:

| Fact | Meaning | Trust owner |
|---|---|---|
| Subject reference | Which profile claim/revision was evaluated | Profiles defines a stable reference only if needed; host binds it to stored state |
| Verifier reference | Which authority performed the evaluation | Host authenticates and resolves the authority |
| Method | Which declared procedure or standard was used | Host defines and validates method semantics |
| Evidence reference | Where supporting material may be obtained | Host controls access, integrity, retention, and disclosure |
| Outcome | Result such as passed, failed, or inconclusive | Verifier/host defines allowed outcomes and policy meaning |
| Assertion time | When the evaluation was made | Host supplies a trusted time source |
| Validity interval | Optional period during which the assertion may be relied upon | Host policy; expiry is not proof that the claim became false |
| Relationship | Optional reference to an assertion being superseded, disputed, or revoked | Host governs the lifecycle and records the event |

These are conceptual facts, not a proposed constructor signature or a requirement to implement every field. Do not invent verifier IDs, evidence URLs, or timestamps inside the Profiles library.

## Lifecycle semantics

### Issuance

An assertion is created only after the host has authenticated the verifier and validated the evidence according to its own policy. Profiles may eventually carry the resulting assertion as data; it must not represent the host's validation as having been performed by the library.

The assertion must identify the exact claim revision or value it concerns. If the library cannot reliably identify a claim revision, the host must own that binding until a stable package-level subject reference is justified.

### Re-evaluation and supersession

A later evaluation creates a new assertion. It does not rewrite the earlier assertion. A superseding assertion points to the prior assertion and explains the relationship through its own outcome and method metadata.

A changed claim value is a new claim state/revision. An assertion about the old value does not automatically transfer to the new value, even when the semantic key is unchanged.

### Expiry

Expiry means the assertion is no longer eligible for reliance after its declared validity boundary. It does not mean the claim is false, nor does it erase the historical fact that an evaluation occurred.

The host decides how to handle missing, malformed, or unavailable time information. Profiles must not assume its local clock is authoritative.

### Dispute

A dispute records that an assertion or claim has been challenged. It does not silently delete the assertion or automatically establish that the claim is false. The host decides whether a dispute suspends reliance while it is unresolved.

### Revocation

Revocation records that an authority or host policy no longer permits reliance on an assertion from an effective point in time. It does not rewrite history or imply that the original evaluation never occurred.

Revocation of an assertion is distinct from withdrawal of a claim, deletion of source data, revocation of disclosure consent, and revocation of a verifier's authority. Each has a different subject and effect.

### Correction

Correcting a mistaken assertion should append a correction/supersession relationship and preserve the prior event for audit. Correcting the underlying claim is a separate claim-state change. The host owns durable event ordering, tamper evidence, retention, and audit.

## Current-state evaluation

A consumer should not infer current trust from the existence of one assertion. The host evaluates whether an assertion is applicable using, at minimum:

- exact subject/revision match;
- verifier authentication and authority at the relevant time;
- accepted method and outcome;
- evidence validation and availability;
- validity interval and trusted current time;
- supersession, dispute, or revocation state;
- consumer-specific policy and jurisdiction, where applicable.

This is a host policy decision, not a universal boolean computed by Profiles. Two hosts may legitimately reach different reliance decisions from the same historical assertion because their policies or trust roots differ.

## Responsibility boundary

**Profiles may own:** provider-neutral vocabulary and immutable data contracts, but only after a concrete consumer need and stable semantics are demonstrated.

**The host owns:** verifier authentication, evidence validation, trusted time, authorization, policy, event persistence, ordering, integrity/tamper evidence, retention, audit, revocation execution, and the decision to rely on an assertion.

**Consumers own:** deciding whether a host's resulting representation is sufficient for their task. A StoryBuilder narrative, for example, must not upgrade an untrusted claim into a fact merely because a provenance label exists.

**CiAi owns:** exact-SHA build/dependency evidence and repository workflow policy. CI success is not identity verification, claim verification, or runtime authorization.

## Consumer review: identity binding is adjacent, not the same problem

The existing stable-identity integration track is a useful boundary test, but it does **not yet establish a requirement for this claim-verification model**.

Profiles issue [#8](https://github.com/TrentBest/TheSingularityWorkshop.Profiles/issues/8) requires a trusted host to resolve an authenticated provider subject to a stable `ProfileId`, preserve binding provenance/status, and fail closed for untrusted, ambiguous, revoked, or mismatched bindings. Its draft [PR #9](https://github.com/TrentBest/TheSingularityWorkshop.Profiles/pull/9) adds a provider-neutral persistence seam for mappings. That work concerns the lifecycle and trust of an external-identity-to-profile relationship.

A binding is not a claim verification assertion:

- The external provider's validated principal is authenticated by the host; the mapping store does not authenticate it.
- A binding's existence does not prove that the mapped profile's claims are true.
- Unlinking a binding is not revocation of a claim assertion, and a binding-store lookup does not establish verifier authority.
- The host's account-link authorization and CiAi's entitlement decision remain separate from both identity mapping and claim verification.

Therefore, do not use issue #8 or PR #9 alone as justification for adding verification-assertion types, claim revision IDs, or lifecycle events. A separate consumer must identify a concrete claim, the decision it needs to make from verification history, and why the existing host-owned evidence/policy boundary is insufficient.

## Decisions required before implementation

1. Identify at least one real consumer that needs verification history beyond the current claim timestamp.
2. Determine whether claim revisions already have a stable identity in the consuming host; do not add an identifier to every claim speculatively.
3. Agree on a minimal outcome vocabulary and whether it is genuinely provider-neutral.
4. Decide whether disputes and revocations are separate event kinds or relationships represented by later assertions.
5. Define how host policy exposes current applicability without pretending that Profiles is the policy engine.
6. Specify serialization, compatibility, and retention expectations only after the above decisions.

Until those decisions are made, retain the current API and its explicit limitations. No parallel versioned shapes, cryptographic claims, persistence adapters, or speculative verification service should be added.

## Guardrails

- No secrets or credentials belong in profile claims, evidence references, or browser fixtures.
- Private by default. Useful by permission. Revocable by design.
- A copied representation may already have been disclosed; revocation can stop future access/use where supported, but cannot promise recall of prior copies.
- Keep source access, computation purpose, derivative retention, derivative disclosure, source disclosure, and downstream reuse/redistribution as separate permissions.
- Use fictional values in demonstrations and leave the owner profile empty by default.

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop avatar" width="200" /></p>
