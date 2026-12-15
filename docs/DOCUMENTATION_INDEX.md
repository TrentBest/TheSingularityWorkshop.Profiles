<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" /></a></p>

# Profiles documentation index

## 01 — What

Profiles is a provider-neutral domain library for entity profiles, typed claims, disclosure rules, and observer-specific representations. This index routes readers to the authoritative explanation for each topic.

## 02 — Why

The [documentation audit](DOCUMENTATION_AUDIT.md) records the current documentation surface, concrete consistency defects, and the ordered work remaining on the development branch.

The documentation separates consumer tasks, domain contracts, architecture, privacy boundaries, theory, API structure, and UML. Read the focused authority rather than relying on duplicated summaries.

## 03 — How: choose a path

### New consumer

1. [README](../README.md)
2. [Consuming Profiles](CONSUMING.md)
3. [How-to guide](HOW_TO.md)
4. [API map](API.md)

### Understand the domain

1. [Domain definition](DOMAIN_DEFINITION.md)
2. [Architecture](ARCHITECTURE.md)
3. [Privacy model](PRIVACY.md)
4. [Theory](THEORY.md)
5. [Verification model proposal](VERIFICATION_MODEL.md) — lifecycle design; not a current API or verification capability

### Contribute or onboard an LLM

1. [Repository contributor guide](../AGENTS.md)
2. [LLM onboarding](../ProfilesLLM.md)
3. [Pause point](PAUSE_POINT.md)
4. [UML inventory](UML/README.md)

### Package and release preparation

- [Publishing and package metadata](PUBLISHING.md) — procedural package guidance; does not authorize publication.
- [Branch reconciliation](BRANCH_RECONCILIATION.md) — historical branch snapshot; refresh before relying on commit/run details.

## 04 — Enter the experience

**Current Pages status: staging, not a verified public deployment.** The checked-in [Profiles Pages source](../site/index.html) is the browser-native Hall of Many Selves/workbench. It is a teaching exhibit, not the selected end-state: the intended destination is a first-person murder mystery inside the Identity & Trust institution, with StoryBuilder owning canon and the shared Experience/Renderer/Visualize/host path owning the playable spatial runtime. See the [Pages experience brief](PAGES_EXPERIENCE.md) for the exact acceptance gates and the current limitations. A successful Pages artifact build is not a deployment; do not treat the historical public URL as verified until a separately authorized deployment is inspected.

### See it in code

The [README's minimal example](../README.md#-04-see-it-in-a-minute) creates a Profile, adds a typed claim, applies a public disclosure rule, and requests an observer-specific representation. The consumer guide contains fuller setup and task examples.

## 05 — Choose your next step

| If you need to… | Read |
|---|---|
| Add a profile or claim | [Consuming guide](CONSUMING.md) |
| Configure audience disclosure | [Privacy model](PRIVACY.md), [How-to](HOW_TO.md) |
| Understand observer projections | [Architecture](ARCHITECTURE.md), [API map](API.md) |
| Reason about unknown assumptions | [Domain definition](DOMAIN_DEFINITION.md), [Theory](THEORY.md) |
| Inspect type relationships | [UML inventory](UML/README.md) |
| Prepare a package release | [Publishing](PUBLISHING.md) and owner authorization |

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop avatar" width="200" /></p>
