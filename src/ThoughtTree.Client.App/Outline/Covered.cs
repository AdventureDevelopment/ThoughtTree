using ThoughtTree.Client.App.Capture;
using ThoughtTree.Client.App.Focus;
using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Client.App.Outline;

internal sealed record Covered(KeptState Beneath, ISheetOverThePage Sheet) : ScreenState
{
    public override KeptState Kept => this.Beneath;

    public override ScreenMode Mode => this.Beneath.Mode;

    public override KeyboardTarget KeyboardTarget => KeyboardTarget.Sheet;

    public override ItemId? Selected => this.Beneath.Selected;

    public override Writing Writing => Writing.Nothing;

    public override PageReach PageReach => PageReach.BehindASheet;

    public override HistoryEntry ShownEntry => HistoryEntry.PageSheet;

    public override Browsing End(ScreenContext context)
    {
        this.Sheet.Close();
        return this.Beneath.End(context);
    }

    public override ScreenState CloseSheet(ScreenContext context)
    {
        this.Sheet.GoBack();
        return context.State;
    }
}
