using System.Globalization;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;
using ThoughtTree.Client.App.Formatting;

namespace ThoughtTree.Client.Focus;

public sealed class HeadingElement : ComponentBase
{
    private const int DeepestHeading = 6;

    [Parameter]
    [EditorRequired]
    public HeadingLevel Level { get; set; }

    [Parameter]
    public RenderFragment? ChildContent { get; set; }

    protected override void BuildRenderTree(RenderTreeBuilder builder)
    {
        var level = Math.Clamp(this.Level.Value, 1, DeepestHeading).ToString(CultureInfo.InvariantCulture);
        builder.OpenElement(0, "h" + level);
        builder.AddAttribute(1, "dir", "auto");
        builder.AddContent(2, this.ChildContent);
        builder.CloseElement();
    }
}
