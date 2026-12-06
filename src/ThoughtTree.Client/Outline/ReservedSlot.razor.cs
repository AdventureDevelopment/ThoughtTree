using Microsoft.AspNetCore.Components;

namespace ThoughtTree.Client.Outline;

public sealed partial class ReservedSlot
{
    [Parameter]
    [EditorRequired]
    public ReservedFor For { get; set; }
}
