using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;
using ThoughtTree.Client.App.General;

namespace ThoughtTree.Client.General;

public sealed class Place : ComponentBase
{
    [Parameter]
    [EditorRequired]
    public PlaceName Name { get; set; }

    [Inject]
    private IEnumerable<Filling> Fillings { get; set; } = [];

    protected override void BuildRenderTree(RenderTreeBuilder builder)
    {
        foreach (var filling in this.Fillings.Where(filling => filling.Place == this.Name))
        {
            builder.OpenComponent(0, filling.Component);
            builder.CloseComponent();
        }
    }
}
