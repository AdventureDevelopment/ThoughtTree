using Microsoft.AspNetCore.Components;
using ThoughtTree.Client.General;

namespace ThoughtTree.Client.Outline;

public sealed partial class BarIcon
{
    [Parameter]
    [EditorRequired]
    public BarIconShape Shape { get; set; }
}
