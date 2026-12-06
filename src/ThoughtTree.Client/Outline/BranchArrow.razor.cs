using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.Outline;

public sealed partial class BranchArrow
{
    [Parameter]
    [EditorRequired]
    public NodeBranch Branch { get; set; }

    [Parameter]
    public EventCallback OnToggle { get; set; }

    [Inject]
    private IStringLocalizer<OutlineTexts> Texts { get; set; } = default!;

    private string Text => this.Branch switch
    {
        NodeBranch.Collapsed => OutlineTexts.Expand,
        NodeBranch.None or NodeBranch.Expanded => OutlineTexts.Collapse,
    };

    private string MarkClass => this.Branch switch
    {
        NodeBranch.Collapsed => "branch-mark closed-triangle",
        NodeBranch.None or NodeBranch.Expanded => "branch-mark open-triangle",
    };

    private string MarkPath => this.Branch switch
    {
        NodeBranch.Collapsed => "M6 3.5l7 5.5-7 5.5z",
        NodeBranch.None or NodeBranch.Expanded => "M3.5 6h11L9 13z",
    };
}
