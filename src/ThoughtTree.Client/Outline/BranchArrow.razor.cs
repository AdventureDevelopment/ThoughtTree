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
        NodeBranch.Collapsed => BranchMarks.ClosedClass,
        NodeBranch.None or NodeBranch.Expanded => BranchMarks.OpenClass,
    };

    private string MarkPath => this.Branch switch
    {
        NodeBranch.Collapsed => BranchMarks.ClosedPath,
        NodeBranch.None or NodeBranch.Expanded => BranchMarks.OpenPath,
    };
}
