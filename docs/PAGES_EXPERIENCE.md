# Profiles Pages experience

**Purpose:** present Profiles as the Workshop's identity and disclosure institution. The site demonstrates profile-owned claims and explicit disclosure decisions without turning a browser fixture into an identity provider, authorization service, or durable access log.

## Domain authority

Profiles owns provider-neutral profile/entity abstractions, relationships, representations, assumptions, disclosure rules, and the explicit access-record contract. Consuming applications and hosts own authentication, session context, enforcement, and durable persistence unless a separate verified contract assigns those responsibilities elsewhere.

The Pages fixture is generated from the repository's own package/source contract. Its access-record demonstration is an explicit host handoff and in-memory fixture; it does not claim automatic capture from every representation call or durable storage.

## Build and publication

- Pushes and pull requests targeting `development` build and validate the static `site/` experience and package-backed fixture.
- The artifact includes `build.json`, `repository.json`, and `progress.json`.
- CiAi validates the repository manifest and weighted progress declaration.
- Publication requires a manual `workflow_dispatch` on `development` with explicit `deploy=true`.
- The deploy job calls CiAi's reusable workflow pinned to `1f47f5b2a3e806ba0ab70fcc2d5ca53e48bdabdf`.

A successful artifact build proves the static exhibit and its fixture checks passed. It does not prove production authentication, external authorization enforcement, durable access recording, or a live Pages deployment.

## CiAi declarations

The Profiles package currently has no direct external package references in its primary project file. The manifest therefore does not invent upstream package dependencies; it records the pinned CiAi build/deployment relationship only. The progress declaration leaves completion unassessed until each workstream has exact implementation and test evidence.

## Local preview

Serve the `site/` directory with a static HTTP server. The package-backed Pages fixture can be generated with:

```sh
dotnet run --project tools/PagesFixture/PagesFixture.csproj --configuration Release -- --output site/data/package-fixture.json
```

The public route remains unverified until a separately authorized deployment succeeds and the live site is inspected.
