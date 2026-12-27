using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;
using ThoughtTree.Client.Trial.App.Core;

namespace ThoughtTree.Client.Trial.SpecHost;

public sealed class SampleSheet : ComponentBase
{
    protected override void BuildRenderTree(RenderTreeBuilder builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        builder.AddContent(0, "A sample sheet");
    }
}

public sealed class SampleSheetFeature : IFeature
{
    public static SheetName Sheet { get; } = new("sample");

    public FeatureName Name { get; } = new("sample-sheet");

    public IReadOnlyList<Type> States { get; } = [];

    public IReadOnlyList<Type> Listeners { get; } = [];

    public IReadOnlyList<Filling> Fillings { get; } = [new(PlaceName.Of(Sheet), typeof(SampleSheet))];
}
