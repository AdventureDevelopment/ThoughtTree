using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.Outline;

public sealed partial class NodeMark
{
    [Parameter]
    [EditorRequired]
    public Mark Mark { get; set; }

    [Parameter]
    public EventCallback OnToggle { get; set; }

    [Inject]
    private IStringLocalizer<OutlineTexts> Texts { get; set; } = default!;

    private string ArrowText => this.Mark switch
    {
        Mark.Collapsed => OutlineTexts.Expand,
        Mark.Dot or Mark.Expanded => OutlineTexts.Collapse,
    };
}
