using System.Collections.Immutable;
using ThoughtTree.Client.App.Framework.Contracts;
using ThoughtTree.Testing.Framework.Parts;

namespace ThoughtTree.Client.App.Specs.Support;

internal sealed class FeaturesOnTheScreen
{
    private const string Refused = "sour";

    private readonly List<Exception> errors = [];
    private readonly FeaturesInSpecs features;

    public FeaturesOnTheScreen() => this.features = FeaturesInSpecs.ReportingErrorsTo(this.errors, Keep);

    public IReadOnlyList<string> HeardByTheStrictOne => this.features.StateOf<StrictEars>().Value.Heard;

    public IReadOnlyList<string> HeardByTheOther => this.features.StateOf<AnyEars>().Value.Heard;

    public IReadOnlyList<Exception> Errors => this.errors;

    public void Tell(string tasted) => this.features.AppEvents.Tell(new Tasted(tasted));

    private static void Keep(IFeatureStates states)
    {
        states.Keep(new StrictEars([]), static (ears, appEvent) => ears.After(appEvent));
        states.Keep(new AnyEars([]), static (ears, appEvent) => ears.After(appEvent));
    }

    private static string TasteOf(IAppEvent appEvent) => ((Tasted)appEvent).Taste;

    private sealed record Tasted(string Taste) : IAppEvent;

    private sealed record AnyEars(ImmutableList<string> Heard)
    {
        public AnyEars After(IAppEvent appEvent) => new(this.Heard.Add(TasteOf(appEvent)));
    }

    private sealed record StrictEars(ImmutableList<string> Heard)
    {
        public StrictEars After(IAppEvent appEvent) => TasteOf(appEvent) is not Refused and var taste ? new(this.Heard.Add(taste)) : throw new InvalidOperationException("planted for a refused taste");
    }
}
