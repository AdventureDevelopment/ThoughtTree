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
    public BarIconShape Symbol { get; set; }

    [Parameter]
    public EventCallback OnClick { get; set; }

    [Inject]
    private IStringLocalizer<OutlineTexts> Texts { get; set; } = default!;
}
