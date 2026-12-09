using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using ThoughtTree.Client.Outline;

namespace ThoughtTree.Client.Capture;

public sealed partial class CaptureButton
{
    [Parameter]
    [EditorRequired]
    public EventCallback OnCapture { get; set; }

    [Inject]
    private IStringLocalizer<OutlineTexts> Texts { get; set; } = default!;
}
