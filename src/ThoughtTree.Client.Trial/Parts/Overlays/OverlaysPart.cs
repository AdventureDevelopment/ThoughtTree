using ThoughtTree.Client.Trial.App.Core;
using ThoughtTree.Client.Trial.App.Parts.Overlays;

namespace ThoughtTree.Client.Trial.Parts.Overlays;

public sealed class OverlaysPart : IFeature
{
    public FeatureName Name { get; } = new("overlays");

    public IReadOnlyList<Type> States { get; } = [typeof(OpenSheets)];

    public IReadOnlyList<Type> Listeners { get; } = [typeof(OverlaysDisplay)];

    public IReadOnlyList<Filling> Fillings { get; } = [new(PlaceName.Overlay, typeof(SheetFrame))];
}
