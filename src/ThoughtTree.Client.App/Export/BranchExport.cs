using ThoughtTree.Client.App.Export.Formats;
using ThoughtTree.Client.App.Outline;
using ThoughtTree.Domain.Export;
using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Client.App.Export;

internal static class BranchExport
{
    public static ExportSheet SheetFor(ItemId item, TreeInMemory tree, PastExports past)
    {
        FormatChoice? lastFormat = past.LatestExportOf(item) is { } last ? FormatChoices.Of(last.Format) : null;
        var warning = past.HasExportFrom(tree.Device) ? ExportWarning.Brief : ExportWarning.FullUnread;
        return new(TitleOf(item, tree.Tree).WithoutMarkers(), new ItemCount(Branch(item, tree.Tree).Count), lastFormat, warning);
    }

    public static PreparedExport Prepare(ItemId item, ExportSheet sheet, TreeInMemory tree)
    {
        var branch = Branch(item, tree.Tree);
        var file = new ReadableFile(ReadableFileName.Of(TitleOf(item, tree.Tree), sheet.Format), sheet.Format.Written(branch));
        return new(item, new ItemCount(branch.Count), sheet.Format, tree.Seen(), file);
    }

    public static ScreenMessage Finish(PreparedExport prepared, SaveOutcome outcome, TreeInMemory tree) => outcome switch
    {
        SaveOutcome.Saved => Record(prepared, tree),
        SaveOutcome.Failed => new NotSavedMessage(),
    };

    private static ExportMessage Record(PreparedExport prepared, TreeInMemory tree)
    {
        tree.Export(prepared.Item, prepared.Format.ToFormat(), prepared.Seen);
        return new(prepared.Items, prepared.File.Name);
    }

    private static TitleText TitleOf(ItemId item, Tree tree) => TitleText.From(new ItemLinks(tree).AsText(tree.Get(item).Title));

    private static List<ReadableItem> Branch(ItemId top, Tree tree)
    {
        var links = new ItemLinks(tree);
        var branch = new List<ReadableItem>();
        var waiting = new Stack<(ItemId Item, int Depth)>([(top, 0)]);
        while (waiting.TryPop(out var next))
        {
            var item = tree.Get(next.Item);
            branch.Add(new ReadableItem(next.Depth, links.AsText(item.Title).Text, links.AsText(item.Note).Text));
            foreach (var child in tree.ChildrenOf(next.Item).Reverse())
            {
                waiting.Push((child, next.Depth + 1));
            }
        }

        return branch;
    }
}
