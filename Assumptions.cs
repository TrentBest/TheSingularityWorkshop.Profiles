namespace TheSingularityWorkshop.Profiles;

/// <summary>Describes a proposition an experience needs resolved.</summary>
public sealed record AssumptionDefinition
{
    /// <summary>Creates a proposition with a stable key, human-readable meaning, and resolver.</summary>
    public AssumptionDefinition(string key, string description, Func<Profile, bool> resolver)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(key);
        ArgumentException.ThrowIfNullOrWhiteSpace(description);
        Key = key;
        Description = description;
        Resolver = resolver ?? throw new ArgumentNullException(nameof(resolver));
    }

    /// <summary>Stable key identifying the assumption.</summary>
    public string Key { get; }

    /// <summary>Human-readable explanation of the proposition.</summary>
    public string Description { get; }

    /// <summary>Evaluates the proposition against a profile.</summary>
    public Func<Profile, bool> Resolver { get; }

    /// <summary>Deconstructs the definition into its constructor values.</summary>
    public void Deconstruct(out string key, out string description, out Func<Profile, bool> resolver)
    {
        key = Key;
        description = Description;
        resolver = Resolver;
    }
}

/// <summary>Outcome of resolving an assumption.</summary>
public enum AssumptionResultKind
{
    /// <summary>The proposition was established.</summary>
    Satisfied,
    /// <summary>The proposition was established as false.</summary>
    NotSatisfied,
    /// <summary>There is insufficient information to decide.</summary>
    Unknown
}

/// <summary>Result of resolving an assumption without exposing unrelated data.</summary>
public sealed record AssumptionResult
{
    private string _assumptionKey = string.Empty;
    private AssumptionResultKind _kind;

    /// <summary>Creates an assumption outcome with a non-empty key and defined outcome kind.</summary>
    public AssumptionResult(string AssumptionKey, AssumptionResultKind Kind, string? Proof = null)
    {
        this.AssumptionKey = AssumptionKey;
        this.Kind = Kind;
        this.Proof = Proof;
    }

    /// <summary>Stable key identifying the resolved assumption.</summary>
    public string AssumptionKey
    {
        get => _assumptionKey;
        init
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(value);
            _assumptionKey = value;
        }
    }

    /// <summary>Defined three-state outcome of the resolution.</summary>
    public AssumptionResultKind Kind
    {
        get => _kind;
        init
        {
            if (!Enum.IsDefined(value))
                throw new ArgumentOutOfRangeException(nameof(Kind), value, "Unknown assumption result kind.");
            _kind = value;
        }
    }

    /// <summary>Optional descriptive resolver label; it does not establish evidence provenance or proof.</summary>
    public string? Proof { get; init; }

    /// <summary>Whether the assumption is satisfied.</summary>
    public bool IsSatisfied => Kind == AssumptionResultKind.Satisfied;

    /// <summary>Deconstructs the result into its constructor values.</summary>
    public void Deconstruct(out string AssumptionKey, out AssumptionResultKind Kind, out string? Proof)
    {
        AssumptionKey = this.AssumptionKey;
        Kind = this.Kind;
        Proof = this.Proof;
    }
}

/// <summary>Resolves experience assumptions against a profile.</summary>
public interface IProfileAssumptionResolver
{
    /// <summary>Resolves an assumption and returns its outcome with an optional descriptive label.</summary>
    AssumptionResult Resolve(Profile profile, AssumptionDefinition assumption);
}

/// <summary>Default in-process assumption resolver.</summary>
public sealed class ProfileAssumptionResolver : IProfileAssumptionResolver
{
    /// <inheritdoc />
    /// <remarks>
    /// A true predicate produces the descriptive label <c>predicate-returned-true</c>.
    /// The resolver cannot infer which claims, external evidence, or host facts the predicate used.
    /// </remarks>
    public AssumptionResult Resolve(Profile profile, AssumptionDefinition assumption)
    {
        ArgumentNullException.ThrowIfNull(profile);
        ArgumentNullException.ThrowIfNull(assumption);

        try
        {
            return assumption.Resolver(profile)
                ? new AssumptionResult(assumption.Key, AssumptionResultKind.Satisfied, "predicate-returned-true")
                : new AssumptionResult(assumption.Key, AssumptionResultKind.NotSatisfied);
        }
        catch (KeyNotFoundException)
        {
            return new AssumptionResult(assumption.Key, AssumptionResultKind.Unknown);
        }
        catch (InvalidOperationException)
        {
            return new AssumptionResult(assumption.Key, AssumptionResultKind.Unknown);
        }
    }
}
