<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" /></a></p>

# AssumptionResult

## 01 — What

`AssumptionResult` is a sealed record containing an `AssumptionKey`, an `AssumptionResultKind`, and an optional `Proof` string. `Proof` is the established property name for descriptive resolver text; it does not guarantee evidence provenance, verification, or cryptographic proof. Construction and `with` updates reject blank keys and undefined outcome values. Its computed `IsSatisfied` property is true only when `Kind == Satisfied`; explicit deconstruction is retained.

Source: [Assumptions.cs](../../Assumptions.cs).

## 02 — Why

The result carries the minimum outcome information needed by a consuming experience without returning unrelated profile claims or values.

## 03 — How

The record exposes its constructor values and validates both the assumption key and the three-state outcome at construction and on `with` updates. `IsSatisfied` is a convenience boolean; it is false for both `NotSatisfied` and `Unknown`, so consumers that need to distinguish those outcomes must inspect `Kind`.

The default resolver currently supplies the literal label `predicate-returned-true` for a satisfied result and no proof for the other outcomes. This records only that the supplied predicate returned true; it does not identify the evidence source or prove that the predicate used a profile claim. It is not a cryptographic proof, verifier signature, or independently validated evidence artifact.

## 04 — See it in a minute

```csharp
if (result.Kind == AssumptionResultKind.Unknown)
{
    // Keep uncertainty distinct from a failed proposition.
}
else if (result.IsSatisfied)
{
    // The proposition evaluated true.
}
```

The source tests assert the outcome kind, `IsSatisfied`, and evidence-neutral satisfied label for the default resolver, including a true predicate that reads no profile claims. See [ProfileTests.cs](../../tests/TheSingularityWorkshop.Profiles.Tests/ProfileTests.cs).

## 05 — Choose your next step

- [AssumptionResultKind](AssumptionResultKind.md) for the three-state outcome.
- [ProfileAssumptionResolver](ProfileAssumptionResolver.md) for result construction.
- [Assumptions.cs](../../Assumptions.cs) for source.

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop" width="200" /></p>
