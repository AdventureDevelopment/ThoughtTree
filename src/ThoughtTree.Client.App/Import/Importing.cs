using ThoughtTree.Client.App.Capture;
using ThoughtTree.Client.App.Focus;
using ThoughtTree.Client.App.Outline;
using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Client.App.Import;

internal sealed record Importing(ItemId? Selection, ArrivedFile Arrived) : ScreenState
{
    public override ScreenMode Mode => ScreenMode.Browsing;

    public override KeyboardTarget KeyboardTarget => KeyboardTarget.Sheet;

    public override ItemId? Selected => this.Selection;

    public override Writing Writing => Writing.Nothing;

    public override ArrivedFile? ArrivedFile => this.Arrived;

    public override HistoryEntry ShownEntry => HistoryEntry.PageSheet;

    public override Browsing End(ScreenContext context) => Browsing.With(this.Selection);

    public override bool TakesASheet() => true;

    public override ScreenState Open(ArrivedFile file) => this with { Arrived = file };

    public override ScreenState Show(ImportSheet sheet) => this with { Arrived = this.Arrived with { Sheet = sheet } };

    public override ScreenState CloseSheet(ScreenContext context)
    {
        context.EndRequest();
        return Browsing.With(this.Selection);
    }

    public override string ToString() => $"Importing: {this.Arrived}";
}
