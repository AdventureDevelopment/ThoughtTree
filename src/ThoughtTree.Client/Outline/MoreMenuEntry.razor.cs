using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.Outline;

public sealed partial class MoreMenuEntry
{
    private ElementReference entryElement;

    [Parameter]
    [EditorRequired]
    public MoreEntry Entry { get; set; }

    [Parameter]
    public EventCallback OnChoose { get; set; }

    [Inject]
    private OutlineScreen Screen { get; set; } = default!;

    [Inject]
    private IStringLocalizer<OutlineTexts> Texts { get; set; } = default!;

    private string Text => this.Entry switch
    {
        MoreEntry.CollapseAll => OutlineTexts.CollapseAll,
        MoreEntry.ExpandAll => OutlineTexts.ExpandAll,
    };

    private string MarkClass => this.Entry switch
    {
        MoreEntry.CollapseAll => BranchMarks.ClosedClass,
        MoreEntry.ExpandAll => BranchMarks.OpenClass,
    };

    private string MarkPath => this.Entry switch
    {
        MoreEntry.CollapseAll => BranchMarks.ClosedPath,
        MoreEntry.ExpandAll => BranchMarks.OpenPath,
    };

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (this.Screen.FocusedMoreEntry == this.Entry)
        {
            await this.entryElement.FocusAsync();
        }
    }
}
