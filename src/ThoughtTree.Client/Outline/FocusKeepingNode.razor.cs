using Microsoft.AspNetCore.Components;

namespace ThoughtTree.Client.Outline;

public sealed partial class FocusKeepingNode
{
    [Parameter]
    public EventCallback OnClick { get; set; }

    [Parameter]
    public RenderFragment? ChildContent { get; set; }

    [Parameter(CaptureUnmatchedValues = true)]
    public IReadOnlyDictionary<string, object>? Attributes { get; set; }
}
