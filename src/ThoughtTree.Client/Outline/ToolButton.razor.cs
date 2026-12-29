using ThoughtTree.Client.General;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;

namespace ThoughtTree.Client.Outline;

public sealed partial class ToolButton
{
    [Parameter]
    [EditorRequired]
    public string Text { get; set; } = default!;

    [Parameter]
    [EditorRequired]
    public BarIconShape Icon { get; set; }

    [Parameter]
    [EditorRequired]
    public string TestId { get; set; } = "";

    [Parameter]
    public EventCallback OnClick { get; set; }

    [Inject]
    private IStringLocalizer<OutlineTexts> Texts { get; set; } = default!;
}
