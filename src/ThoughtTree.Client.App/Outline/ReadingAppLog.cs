using ThoughtTree.Client.App.Capture;
using ThoughtTree.Client.App.Diagnostics;
using ThoughtTree.Client.App.Focus;
using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Client.App.Outline;

internal sealed record ReadingAppLog(ItemId? Selection, AppLogSheet Sheet) : ScreenState
{
    public override ScreenMode Mode => ScreenMode.Browsing;

    public override KeyboardTarget KeyboardTarget => KeyboardTarget.Sheet;

    public override ItemId? Selected => this.Selection;

    public override Writing Writing => Writing.Nothing;

    public override AppLogSheet? AppLogSheet => this.Sheet;

    public override HistoryEntry ShownEntry => HistoryEntry.PageSheet;

    public override Browsing End(ScreenContext context) => Browsing.With(this.Selection);

    public override ScreenState Show(AppLogSheet sheet) => this with { Sheet = sheet };

    public override ScreenState CloseSheet(ScreenContext context) => this.End(context);
}
