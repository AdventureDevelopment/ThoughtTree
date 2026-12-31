using ThoughtTree.Client.App.Capture;
using ThoughtTree.Client.App.Focus;
using ThoughtTree.Client.App.Outline;
using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Client.App.Export;

internal sealed record Exporting(ItemId Selection, ExportSheet Sheet) : ScreenState
{
    public override ScreenMode Mode => ScreenMode.Browsing;

    public override KeyboardTarget KeyboardTarget => KeyboardTarget.Sheet;

    public override ItemId? Selected => this.Selection;

    public override Writing Writing => Writing.Nothing;

    public override ExportSheet? ExportSheet => this.Sheet;

    public override HistoryEntry ShownEntry => HistoryEntry.PageSheet;

    public static Exporting Of(ItemId item, ScreenContext context) => new(item, BranchExport.SheetFor(item, context.Tree, context.Exports.Value));

    public override Browsing End(ScreenContext context) => Browsing.With(this.Selection);

    public override ScreenState Show(ExportSheet sheet) => this with { Sheet = sheet };

    public override ScreenState CloseSheet(ScreenContext context) => Browsing.With(this.Selection);

    public override PreparedExport? ConfirmExport(ScreenContext context) =>
        this.Sheet.MayExport() ? BranchExport.Prepare(this.Selection, this.Sheet, context.Tree) : null;
}
