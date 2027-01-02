using ThoughtTree.Client.App.Capture;
using ThoughtTree.Client.App.Focus;
using ThoughtTree.Client.App.Framework.Contracts;
using ThoughtTree.Domain.Graph;

namespace ThoughtTree.Client.App.Outline;

internal sealed record NamedSheetOpen(ItemId Selection, ISheetOpened Opened) : ScreenState
{
    public override ScreenMode Mode => ScreenMode.Browsing;

    public override KeyboardTarget KeyboardTarget => KeyboardTarget.Sheet;

    public override ItemId? Selected => this.Selection;

    public override Writing Writing => Writing.Nothing;

    public override ISheetOpened? OpenedSheet => this.Opened;

    public override HistoryEntry ShownEntry => HistoryEntry.PageSheet;

    public override Browsing End(ScreenContext context) => Browsing.With(this.Selection);

    public override ScreenState CloseSheet(ScreenContext context) => this.End(context);
}
