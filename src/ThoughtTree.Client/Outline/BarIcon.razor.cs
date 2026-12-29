using ThoughtTree.Client.General;
using Microsoft.AspNetCore.Components;

namespace ThoughtTree.Client.Outline;

public sealed partial class BarIcon
{
    [Parameter]
    [EditorRequired]
    public BarIconShape Shape { get; set; }
}
