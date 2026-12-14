# Profiles Publishing Checklist

## Package identity

- Repository: TrentBest/TheSingularityWorkshop.Profiles
- Package ID: TheSingularityWorkshop.Profiles
- Current development package candidate: 1.0.0 (not yet published)
- Target framework: net10.0
- Existing NuGet publication: 0.1.0-alpha.2, targeting .NET 8.0; this historical prerelease remains immutable. The next package candidate is 1.0.0 and must be explicitly released before it is described as published.
- License: MIT

## NuGet Trusted Publishing

The repository-scoped publisher should use:

~~~text
Repository:
TrentBest/TheSingularityWorkshop.Profiles

Glob asset filter:
TheSingularityWorkshop.Profiles
~~~

The glob is intentionally restricted to the package ID. Do not use a wildcard when this publisher only needs to publish Profiles.

## Before publishing

1. Review the development branch.
2. Confirm the package metadata.
3. Confirm the README renders correctly.
4. Confirm XML documentation builds without warnings.
5. Confirm the unit-test workflow passes.
6. Build the package locally or manually dispatch `.github/workflows/build.yml` with publication set to `false`.
7. Inspect the generated .nupkg.
8. Confirm the package README, linked Markdown guides, and architecture SVG are present in the generated package.
9. Confirm no credentials, provider secrets, private identity data, or environment-specific configuration are packaged.
10. Confirm the intended version.
11. Review the NuGet Trusted Publishing configuration.
12. Only after the repository owner explicitly declares a release, set the repository Actions variable `NUGET_PUBLISH_AUTHORIZED=true` and manually invoke the package workflow with publication set to `true`. Remove or set the variable to `false` after the authorized release.

## Build and inspect locally

~~~bash
dotnet restore TheSingularityWorkshop.Profiles.csproj
dotnet build TheSingularityWorkshop.Profiles.csproj --configuration Release
dotnet test tests/TheSingularityWorkshop.Profiles.Tests/TheSingularityWorkshop.Profiles.Tests.csproj --configuration Release
dotnet pack TheSingularityWorkshop.Profiles.csproj --configuration Release --output ./artifacts
unzip -l ./artifacts/TheSingularityWorkshop.Profiles.1.0.0.nupkg
~~~

The shared `build.yml` workflow now runs restore, build, tests, coverage, Codecov upload, package creation, package-content/metadata audit, and artifact uploads. Run it manually with publication set to `false` to validate the package without using NuGet credentials.

## What publication means

NuGet publication makes the package available to external consumers. It does not mean the domain is complete in every future direction.

The current package is an intentionally small semantic foundation for:

- entity abstraction
- profile identity
- provider-neutral external identity mapping contracts
- micro-data
- relationships
- disclosure
- representations
- assumptions
- access transparency
- sovereign personas
- voluntary data licensing

Host applications or dedicated security components must enforce authorization and protect access to the original profile data. External identity binding contracts describe a mapping; they do not authenticate callers or establish authorization. Future adapters can add authentication, verification, persistence, jurisdiction policy, communications, Economy, and other infrastructure without changing the core into those systems.

SingularityWarehouse's set-based, mathematically bounded security theory may inform those integrations. Profiles does not mandate that implementation, and its observer-specific representation must not be presented as complete application-wide access control.

## Release boundary

Publication is an explicit release action.

The combined build workflow supports manual validation and a separately gated NuGet publishing action. Dispatching it with `publish=false` validates and packages without publishing. A publish dispatch with `publish=true` is still insufficient by itself: the job also requires the repository Actions variable `NUGET_PUBLISH_AUTHORIZED=true`, the `development` branch, and a successful verification job. The owner must explicitly authorize the release before setting that variable. Keep it unset or false during ordinary development; reset it after the authorized release. Building or validating a package is never approval to publish.
