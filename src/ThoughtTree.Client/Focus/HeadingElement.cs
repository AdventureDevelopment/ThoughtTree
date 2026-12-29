using System.Globalization;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;
using ThoughtTree.Client.App.Formatting;
using ThoughtTree.Client.App.Markdown;

namespace ThoughtTree.Client.Focus;

public sealed class HeadingElement : ComponentBase
{
    private const string HeadingTag = "h";
    private const string Direction = "dir";
    private const string FromContent = "auto";

    [Parameter]
    [EditorRequired]
    public HeadingLevel Level { get; set; }

    [Parameter]
    public RenderFragment? ChildContent { get; set; }

    protected override void BuildRenderTree(RenderTreeBuilder builder)
    {
        builder.OpenElement(0, HeadingTag + this.Level.Value.ToString(CultureInfo.InvariantCulture));
        builder.AddAttribute(1, Direction, FromContent);
        builder.AddContent(2, this.ChildContent);
        builder.CloseElement();
    }
}
