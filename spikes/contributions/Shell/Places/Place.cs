using Contributions.App.General;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;

namespace Contributions.Shell.Places;

/// Draws whatever was registered under its name.
public sealed class Place : ComponentBase
{
    [Inject] private Fillings Fillings { get; set; } = default!;

    [Parameter, EditorRequired] public string Name { get; set; } = default!;

    [Parameter] public PaneId? Pane { get; set; }

    protected override void BuildRenderTree(RenderTreeBuilder builder)
    {
        foreach (var component in this.Fillings.For(this.Name))
        {
            builder.OpenComponent(0, component);
            if (this.Pane is { } pane)
            {
                builder.AddComponentParameter(1, "Pane", pane);
            }

            builder.CloseComponent();
        }
    }
}
