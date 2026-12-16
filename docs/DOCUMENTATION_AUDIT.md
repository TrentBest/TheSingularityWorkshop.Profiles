<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" /></a></p>

# Profiles documentation audit

> **Status:** Working inventory of the `development` branch, refreshed 2026-12-15. This is a documentation review, not a source-generated inventory or a CI verification report. The latest checked-in Profiles domain and documentation contracts remain source-backed; the murder-mystery Pages direction is an authored-work dependency, not an implemented runtime.

## 01 — What

This audit records the current documentation surface, identifies concrete consistency defects, and separates existing coverage from work that remains. The source code, tests, package metadata, and current workflow runs remain authoritative for implementation and verification.

## 02 — Why

Profiles has a substantial documentation foundation. The next improvement should not be another broad introductory document: it should make the existing material consistent, trace public contracts to source and tests, and ensure consumers can navigate from the README to the exact guidance they need.

## 03 — How: current inventory

| Area | Existing authority | Current assessment | Next improvement |
|---|---|---|---|
| Repository front door | `README.md` | Strong domain explanation, example, package boundaries, canonical Visualize moniker, badge row, and Workshop footer | Keep branding aligned; add links when the Hall of Many Selves and evidence surface materially change |
| Contributor onboarding | `AGENTS.md` | Clear mission, ownership, safety, workflow, and evidence rules | Keep aligned with the shared Workshop standard and this audit |
| LLM onboarding | `ProfilesLLM.md` | Strong source map and important behavioral/security caveats | Add links to type-level pages as those pages become authoritative |
| Documentation navigation | `docs/DOCUMENTATION_INDEX.md` | Useful reader paths across consumer, domain, contributor, and release topics | Link this audit and distinguish authoritative guides from inventories |
| Consumer guide | `docs/CONSUMING.md` | Covers installation, profiles, claims, disclosure, groups, assumptions, identity, licensing, access records, and host responsibilities | Verify every example against the current API and executable example tests |
| Task recipes | `docs/HOW_TO.md` | Covers common disclosure, identity, group, avatar, exclusion, assumption, licensing, exposure, and access-record tasks | Cross-link recipes to the relevant type pages and tests |
| Domain definition | `docs/DOMAIN_DEFINITION.md` | Strong vocabulary and responsibility boundaries | Add source/test traceability for each implemented contract |
| Architecture | `docs/ARCHITECTURE.md` and `docs/images/profiles-architecture.svg` | Good package boundaries and observer-projection explanation; SVG is explicitly hand-authored/source-informed | Keep provenance honest; later generate semantic diagrams from a normalized source model |
| Privacy | `docs/PRIVACY.md` | Explains ownership, minimum disclosure, exclusion, identity/persona, licensing, and enforcement limits | Add a compact behavior-to-test map for negative and boundary cases |
| Theory | `docs/THEORY.md` | Broad conceptual coverage across identity, micro-data, uncertainty, sovereignty, disclosure, licensing, groups, and mutability | Split into navigable chapters only when each chapter adds distinct depth and source-backed examples |
| API map | `docs/API.md` | Broad public-type overview | Make each declared public type traceable to a focused type page, XML docs, and tests |
| UML inventory | `docs/UML/README.md`, `docs/UML/ProfileUML.md` | Aggregate and Profile-centered material exist; inventory already lists declared types | Complete remaining type pages and neighborhoods; add selected sequence/control-flow diagrams and contract/test traceability |
| Gallery | `Gallery.md` | Explains the current diagram, examples, provenance, and future living-documentation path | Keep it a visual tour rather than duplicating the full theory or API guide |
| Package/release guidance | `docs/PUBLISHING.md`, `.github/workflows/build.yml` | Build/package validation and multiple publish gates are documented | Preserve the gates; refresh feed/version/run evidence before any release |
| Development checkpoint | `docs/PAUSE_POINT.md` | Captures current known gaps and guardrails | Update when material work lands; never treat this hand-maintained page as live CI evidence |
| Branch policy | `.github/workflows/sith-policy.yml`, `assets/sith-policy.svg` | Enforces the two-branch target | Recheck after branch-changing operations; do not add branches for documentation work |

## 04 — Findings and ordered work

### Immediate consistency defects

1. The previously recorded README branding defects are resolved in the current `development` snapshot: the moniker points to the shared Visualize asset, the Sith Policy badge is in the badge row, and the canonical Workshop PNG footer is retained. No personal-avatar footer is present.
2. Keep one clear footer convention. Do not substitute a personal avatar or the SVG moniker for the canonical footer PNG.
3. Several focused guides are intentionally concise and some lack the shared moniker/footer treatment. Align them as they are substantively edited rather than performing risky, blind mass replacements.
4. The current Hall of Many Selves wayfinding shell improves narrative orientation, but it does not satisfy the spatial acceptance criterion: its six doorways link to browser sections and do not create connected rooms or a walkable environment. The owner has since selected a first-person murder mystery as the intended destination; `docs/PAGES_EXPERIENCE.md` records the non-canonical creative brief, ownership split, privacy/evidence rules, and explicit 3D integration gates. The README now describes that direction without implying it is implemented.
5. The documentation index previously linked the historical public Pages URL as a live experience and described the older observer chamber as the current visitor destination. That overstated deployment evidence and obscured the selected mystery direction. The index now labels the checked-in browser experience as staging, links to the source artifact, and requires a separately authorized deployment plus inspection before treating the public route as verified.

### StoryBuilder manifest consumer boundary
### Browser 3D and hosted-viewport source inventory

A follow-up cross-repository source inventory found an existing Visualize-owned browser WebGPU scene in `samples/Starbase01/WebGpuRunner`: deterministic 3D geometry, a host observer API, and a bounded WASD/arrow + drag-look Hangar camera walkabout. Its README explicitly excludes Physics locomotion/collision and a live Renderer-selected frame path. GUI's `docs/integrations/VISUALIZE_HOSTED_VIEWPORT.md` documents an executable Blazor `RenderWithHostedSurface` seam but explicitly leaves camera/projection, input/hit testing, resize, focus, lifecycle, and GPU capability handoff open. Experiences' `samples/CapsuleClinic.Web` is a stronger authoritative browser-host pattern (browser input → semantic intent → session → snapshot → Renderer → Visualize → GUI.SVG), but it is CPU/SVG and not a 3D FPS. `samples/Lenny.MotionHost` is a synthetic C# prescribed-motion host composition sample, not a browser movement/collision host. Visualize `integrations/RendererAdapter/RendererFrameAdapter.cs` is also an implemented C# bridge from Renderer `RenderFrame` to Visualize `VisualizerFrame`, preserving ordered commands, transforms, index ranges, semantic entity IDs, resource mapping, representation, and optional source ID/revision provenance via `AdaptWithProvenance`. This adapter and the Starbase browser WebGPU runner are separate pieces: Starbase builds procedural geometry and does not consume the adapted frame/resource catalog. The missing Profiles path is the browser WebGPU backend/host bridge that consumes the adapted frame and logical resource catalog, plus a revision-pinned Profiles scene and collision-aware host/Physics locomotion. Do not claim the Starbase camera walkabout is Physics locomotion or a complete Profiles runtime.


StoryBuilder currently supplies a draft authored-scene/beat manifest with stable scene/beat and revision identities, authored ordering/intent, text alternatives, event links, and exact visual-asset revision/rights provenance. Its identifier and schema filename still carry a .v1 label; Profiles has asked StoryBuilder to verify an external compatibility obligation and remove the pre-release generation label in place if none exists. Profiles does not treat that suffix as a released compatibility generation. The Profiles Pages contract now records the exact schema boundary and its limitations: nullable `placeId`; no visitor-destination register, murder-case/clue/cast/culprit/solution model, or authored-edition digest field. Consumers needing a historical pin must retain the exact exported bytes and compute/store their content digest. The neutral example is not Profiles canon. Visualize's C# RendererFrameAdapter and standalone browser WebGPU runner are both source-backed, but they are not yet connected: the browser runner does not consume the adapted VisualizerFrame/resource catalog. Visualize #62 remains open to define that bridge and host path. This is a documentation/consumer-contract clarification only.

### Assumption result evidence-label correction — 2026-12-15

A source-contract review found that the default `ProfileAssumptionResolver` accepted an arbitrary caller-supplied predicate over the original Profile, but labeled every true result with `profile-claim`. That label implied an evidence source the resolver cannot know: a predicate may instead consult host policy or other state, or simply return a constant. The success label is now `predicate-returned-true`, and XML/type/sequence documentation states that it records only the predicate result. A regression verifies the label remains accurate even when a true predicate reads no profile claims. The result is still not a cryptographic proof, verifier assertion, or authenticated evidence record.

### UML interaction coverage — 2026-12-16

Extended `docs/UML/InteractionSequences.md` with source-backed sequences for the private `ProfileIdentityLinkStore` lifecycle and the host-supplied `IProfileExternalIdentityBindingStore` contract. The new views distinguish exact-link removal from symmetric pair lookup, document the live read-only link view and non-thread-safe in-memory store, and trace provider-qualified atomic uniqueness, multi-issuer mappings, lookup, unlink, and host-owned provenance/revocation retention. Each sequence names existing regression tests; the diagrams are authored from source and are not runtime traces. Updated the UML inventory and test-traceability navigation accordingly. Documentation-only; exact-head validation is pending.

### Stable typed-claim key lifecycle — 2026-12-15

A lifecycle audit found that `Profile.SetClaim` replaced a claim by exact key without checking whether its declared CLR type changed. Because disclosure rules and the independent data-license allow-list are keyed separately, a different kind of value could inherit the old key's permissions. `SetClaim` now rejects a same-key replacement with a different declared type before mutating the aggregate. The original claim and its disclosure/licensing policy remain unchanged after rejection. A different live attribute should use a new key; alternatively, removing the old claim first withdraws its policy and permits safe key reuse. Regressions cover both rejected in-place type changes and safe reuse after removal. The Profile, API, domain, attribute-definition, and test-traceability documentation state the invariant. This is a per-Profile stable-key rule, not a global schema registry or semantic-value validator.

### Claim removal is conditional on an existing claim — 2026-12-15

A follow-up lifecycle audit found that `Profile.RemoveClaim` previously removed a disclosure rule and licensing allow-list entry even when no claim existed, then returned `false`. This was observable state mutation behind a failed removal result and could silently erase policy deliberately configured before a future claim was added. The method now returns `false` immediately when the claim key is absent; only successful claim removal withdraws the associated disclosure and licensing policy. A regression proves a missing-claim removal preserves both preconfigured policies and that the subsequent claim receives the deliberately configured behavior. This keeps the return value and mutation semantics consistent without restricting policy-first configuration.

### Mutable state and consumer lifecycle

A source review of `Profile`, `ProfileGroup`, `ProfileIdentityLinkStore`, `ProfileClaim`, and `ProfileRepresentation` identified a consumer-facing contract that deserves explicit documentation: read-only collection interfaces are not uniformly snapshots, mutable claim values are retained by reference, and the mutable domain objects provide no internal synchronization. The domain definition and consuming guide now distinguish live read-only views, defensive structural copies, shallow claim-value sharing, and host-owned concurrency/snapshot policy. This is a documentation clarification; it does not change runtime behavior or public API.

### Domain/type documentation

The current UML inventory names these declared types:

| Source | Declared types |
|---|---|
| `Assumptions.cs` | `AssumptionDefinition`, `AssumptionResultKind`, `AssumptionResult`, `IProfileAssumptionResolver`, `ProfileAssumptionResolver` |
| `Disclosure.cs` | `DisclosureScope`, `DisclosureRule` |
| `ExternalIdentityBinding.cs` | `ExternalIdentityReference`, `ProfileExternalIdentityBinding` |
| `Profile.cs` | `Profile` |
| `ProfileAccessLog.cs` | `ProfileAccessRecord`, `IProfileAccessRecorder` |
| `ProfileAttributeDefinition.cs` | `ProfileAttributeDefinition` |
| `ProfileClaim.cs` | `ProfileClaim` |
| `ProfileDataLicensePolicy.cs` | `ProfileDataLicensePolicy` |
| `ProfileEntityKind.cs` | `ProfileEntityKind` |
| `ProfileGroup.cs` | `ProfileGroup` |
| `ProfileId.cs` | `ProfileId` |
| `ProfileIdentityLink.cs` | `ProfileIdentityLink`, `ProfileIdentityLinkKind` |
| `ProfileIdentityLinkStore.cs` | `ProfileIdentityLinkStore` |
| `ProfilePublicDataReport.cs` | `ProfilePublicDataReport`, `ProfilePublicDataReporter` |
| `ProfileRelationship.cs` | `ProfileRelationship` |
| `ProfileRepresentation.cs` | `ProfileRepresentation` |

A direct inspection of all 17 root-level C# implementation files on development confirmed 26 top-level public declarations, including the external identity binding store contract. `tools/ContractAudit/audit_public_types.py` now discovers these root-level declarations during CI and verifies a focused type page plus entries in the type index, API map, and UML inventory. This is a coverage drift check—not a Roslyn semantic model, member-level API verification, generated call graph, or proof of test completeness. It does not enumerate nested/private declarations or all external consumers.

### Existing coverage versus missing coverage

- **Exists:** README, consumer guide, task recipes, theory, architecture, domain definition, privacy, API map, publishing guide, Gallery, contributor guide, LLM onboarding, documentation index, aggregate UML, and a Profile-centered UML/use-case page.
- **Partial:** focused per-type documentation is complete for the 26 root-level public declarations and checked for index/API/UML coverage; per-type target-centered UML/use cases, source-to-test traceability, data ownership/mutability catalog, and architecture diagram coverage remain partial.
- **Not yet systematic:** sequence diagrams for key interactions and activity/control-flow diagrams for meaningful alternatives, failures, and exceptions.
- **Not appropriate by default:** deployment topology and MicroBundle/manifest diagrams; Profiles is a domain library and does not own host deployment or MicroBundles.

## 05 — Next execution sequence

**CI improvement delivered:** `tools/ContractAudit/audit_public_types.py` now discovers root-level public C# declarations and checks that each has a focused type page and entries in the type index, API map, and UML inventory. The build workflow runs this check before restore/build/test. It is deliberately a coverage drift check, not a generated API model or a substitute for member-level review, test traceability, or semantic accuracy.


1. Complete the remaining target-centered UML/use-case neighborhoods and deepen source-to-test traceability, keeping each contract linked to source, tests, and consumer examples.
2. Independently rescan public declarations and members; compare the result with `docs/UML/README.md`, `docs/API.md`, and the source-to-test traceability matrix.
3. Add sequence/control-flow diagrams only for interactions whose behavior is useful and source-verifiable.
4. Deliver the murder-mystery Pages experience only after StoryBuilder supplies canonical case/scene/clue IDs and an immutable authored-edition digest, Experiences supplies a validated unique-solution puzzle contract, and the owning host/Renderer/Visualize path proves actual browser-hosted 3D manifestation, locomotion, collision, and interaction. Do not add a Profiles-owned spatial engine or invent story canon.
5. Validate the external identity-binding store seam now present on development against a real authenticated host integration before treating it as an accepted production capability. The former draft PR #9 is closed unmerged and its feature branch is absent; the current interface and in-memory test adapter are not proof of a production persistence or authentication integration.
6. Strengthen CI for internal documentation links, required branding, public-type inventory drift, and executable examples where practical. Pages CI now also checks the arrival overlay's skip/replay affordances and the Hall wayfinding contract.
7. Run the actual build/test workflow and report the exact revision and results. Do not claim green CI based on file presence or an unrun command.

## Guardrails

- Work on `development`; preserve exactly `master` and `development`.
- Keep Profiles independently consumable and provider-neutral.
- A representation is not authentication, authorization, encryption, or complete host security.
- Identity bindings are not caller authentication; assumptions are not zero-knowledge proofs; licensing policy is not a transaction.
- Do not weaken existing verification or NuGet publication gates.
- No merge, branch deletion, release, deployment, or NuGet publication is authorized by this audit.

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop" width="200" /></p>


## Browser WebGPU / host-contract evidence refresh — 2026-12-13

A follow-up Visualize source inventory found additional browser WebGPU examples beyond Starbase 01. The [Soldier Field runner](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/tree/development/samples/SoldierField/WebGpuRunner) exposes a versioned same-origin host observer API with validated scene/observer identity, coordinate space, pose, perspective projection, and logical viewport; its scene is still procedural and the API does not provide collision-aware player locomotion. The [Array-First runner](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/tree/development/samples/ArrayFirstWorkload/WebGpuRunner) consumes the shared binary workload dataset and accepts a versioned Renderer decision trace to gate near/far cohort uploads. The trace contract validates ordered frame decisions, but the sample README explicitly describes the trace as synthetic deterministic input with simulated refresh completion, not a live cross-process Renderer frame or scene.

These findings strengthen the browser WebGPU and host-observer evidence without closing the central Profiles integration gap. Visualize's C# `RendererFrameAdapter` still has no verified browser WebGPU consumer that receives the adapted `VisualizerFrame`, logical resource catalog, and provenance sidecar. The host/Experience still needs collision-aware locomotion, interaction focus/range, accessibility, and lifecycle. `docs/PAGES_EXPERIENCE.md` now distinguishes the three WebGPU proofs and their exact evidence boundaries. No Profiles runtime/API implementation was added.


## Pre-release contract identifier correction — 2026-12-14

Profiles' own package-generated Pages fixture and build metadata now use neutral, unversioned identifiers. The previous numbered fixture label counted development iterations rather than published compatibility generations; the .NET producer, workflow validator, browser consumer, and Pages documentation have been corrected together. Exact source SHA remains separate from contract identity. The current StoryBuilder authored-scene/beat manifest still carries a numbered suffix in its upstream filename and identifier; Profiles has asked StoryBuilder to establish whether a real publication/compatibility obligation exists and, if not, correct the label in the owning repository. Profiles will not modify StoryBuilder-owned contracts. The external suffix is not treated here as proof of a released generation.


### Package metadata and published-feed alignment — 2026-12-14

A source/feed comparison found a material mismatch: the current project metadata declared `0.1.0-alpha.1`, while the NuGet feed lists the immutable published prerelease `0.1.0-alpha.2` targeting .NET 8.0. The current `development` source targets .NET 10.0. The repository's own package workflow also hard-coded the stale `alpha.1` value, so it could validate a package identity that did not match the published feed or the owner's pre-1.0.0 version policy.

The development candidate is now **1.0.0** in the project metadata and packed-package audit. Publishing guidance, consumer guidance, and the README distinguish that unpublished .NET 10 candidate from the historical published .NET 8 prerelease. This does not modify or replace the published package. The package workflow must pass exact-head validation before this metadata change is treated as verified; NuGet publication remains separately gated.



### Profile aggregate removal lifecycle — 2026-12-14

A source review found that the mutable Profile aggregate could add/replace claims and relationships but offered no supported removal operation for either. This left a consumer needing to mutate the exposed read-only views (which is intentionally prohibited) or rebuild the aggregate to remove domain data. The aggregate now exposes `RemoveClaim`, `RemoveDisclosureRule`, and `RemoveRelationship`. Claim removal also removes the corresponding disclosure rule, preventing a later value under the same key from inheriting stale audience permission; rule-only removal retains the claim but makes it undisclosable by default. Relationship removal is exact-value and owner-scoped. Regression tests cover each behavior. These are in-memory domain mutations, not persistence deletion, replication, retention enforcement, or a security authorization service. Exact source/test candidate `848d25c817f0ffe0b9f1e99ba242f8fbf7106e2b` passed Build/Test/Coverage/Pack run [#49193081925](https://github.com/TrentBest/TheSingularityWorkshop.Profiles/actions/runs/49193081925), including 69/69 tests and the packed-package audit. The Pages artifact was separately validated by run [#49193003688](https://github.com/TrentBest/TheSingularityWorkshop.Profiles/actions/runs/49193003688) on the immediately preceding source/docs SHA; deployment was skipped.


### Public projection and access-event identity invariants — 2026-12-14

A source audit found two public constructors that accepted default `ProfileId` values even though normal profile projection, relationship, external-binding, identity-link, and disclosure boundaries reject uninitialized IDs. `ProfileRepresentation` now validates its represented profile ID. `ProfileAccessRecord` validates both profile and observer IDs at construction and through guarded `init` accessors, so record `with` updates cannot bypass the invariant. Named constructor arguments, value-record equality, and deconstruction are retained; timestamp interpretation remains caller-owned. Direct regression tests cover the invalid construction/update paths and valid deconstruction.

The same pass corrected a literal escaped newline in the `docs/Types/Profile.md` public-member table. Source/test/doc commits are listed in `docs/PAUSE_POINT.md`. Exact-head CI has not yet been observed for this increment; the audit does not claim the change is validated until the build/test/coverage/pack and Pages artifact workflows complete.


## Public exposure report invariants — 2026-12-14

A second direct-construction audit extended the same boundary discipline to `ProfilePublicDataReport`. The report now validates its profile identity on construction and `with` updates, validates every attribute key, and snapshots the supplied list into a read-only collection. This prevents a caller-owned mutable list from silently changing a previously created exposure report. The explicit record retains the established constructor/property names and deconstruction contract. Regression coverage and focused type/API/traceability documentation were updated together. Exact-head CI is pending for this increment; prior green workflow results do not validate these new commits.


## Assumption outcome construction invariants — 2026-12-14

`AssumptionResult` now rejects blank keys and undefined `AssumptionResultKind` values both at construction and through record `with` updates. Explicit deconstruction preserves the established consumer shape. The optional proof text remains descriptive rather than a cryptographic or independently verified proof. Regression tests, focused type documentation, the API map, test traceability, and the development pause point were aligned in the same increment. Exact-head CI is pending.
