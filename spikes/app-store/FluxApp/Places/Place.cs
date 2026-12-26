using AppStore.Flux.General;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;

namespace AppStore.FluxShell.Places;

/// Draws whatever was registered under its name, or its own content when nothing was.
public sealed class Place : ComponentBase
{
    [Inject] private Fillings Fillings { get; set; } = default!;

    [Parameter, EditorRequired] public string Name { get; set; } = default!;

    /// Only the filling of this name; without it, all of them.
    [Parameter] public string? Only { get; set; }

    [Parameter] public object? Context { get; set; }

    [Parameter] public RenderFragment? ChildContent { get; set; }

    protected override void BuildRenderTree(RenderTreeBuilder builder)
    {
        var filled = false;
        foreach (var filling in this.Fillings.For(this.Name))
        {
            if (this.Only is not null && this.Only != filling.Name)
            {
                continue;
            }

            filled = true;
            builder.OpenComponent(0, filling.Component);
            if (this.Context is not null)
            {
                builder.AddComponentParameter(1, "Context", this.Context);
            }

            if (this.ChildContent is not null)
            {
                builder.AddComponentParameter(2, "Otherwise", this.ChildContent);
            }

            builder.CloseComponent();
        }

        if (!filled)
        {
            builder.AddContent(3, this.ChildContent);
        }
    }
}
