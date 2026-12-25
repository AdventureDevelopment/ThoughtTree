using ThoughtTree.Client.App.Capture;
using ThoughtTree.Client.App.Focus;
using ThoughtTree.Client.App.Outline;
using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Client.App.Diagnostics;

internal sealed record ReadingAppLog(ItemId? Selection, AppLogSheet Sheet) : ScreenState
{
    public override ScreenMode Mode => ScreenMode.Browsing;

    public override KeyboardTarget KeyboardTarget => KeyboardTarget.Sheet;

    public override ItemId? Selected => this.Selection;

    public override Writing Writing => Writing.Nothing;

    public override AppLogSheet? AppLogSheet => this.Sheet;

    public override HistoryEntry ShownEntry => HistoryEntry.FileSheet;

    public override Browsing End(ScreenContext context)
    {
        context.Log.Lines.ForgetTheCleared();
        return Browsing.With(this.Selection);
    }

    public override ScreenState Show(AppLogSheet sheet) => this with { Sheet = sheet };

    public override ScreenState CloseSheet(ScreenContext context) => this.End(context);
}
