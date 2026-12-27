using ThoughtTree.Client.Trial.App.Core;
using ThoughtTree.Client.Trial.App.Outline;

namespace ThoughtTree.Client.Trial.Outline;

public sealed class OutlineFeature : IFeature
{
    public FeatureName Name { get; } = new("outline");

    public IReadOnlyList<Type> States { get; } = [typeof(SelectedItems)];

    public IReadOnlyList<Type> Listeners { get; } = [typeof(OutlineDisplay)];

    public IReadOnlyList<Filling> Fillings { get; } = [new(PlaceName.Page, typeof(OutlinePart))];
}
