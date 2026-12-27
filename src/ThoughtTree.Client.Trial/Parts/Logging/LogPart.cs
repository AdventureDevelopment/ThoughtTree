using ThoughtTree.Client.Trial.App.Core;
using ThoughtTree.Client.Trial.App.Parts.Logging;

namespace ThoughtTree.Client.Trial.Parts.Logging;

public sealed class LogPart : IFeature
{
    public FeatureName Name { get; } = new("log");

    public IReadOnlyList<Type> States { get; } = [typeof(LogText)];

    public IReadOnlyList<Type> Listeners { get; } = [typeof(LogListener)];

    public IReadOnlyList<Filling> Fillings { get; } = [new(PlaceName.Bar, typeof(LogButtons))];
}
