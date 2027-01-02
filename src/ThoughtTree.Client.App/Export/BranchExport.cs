using ThoughtTree.Client.App.Export.Formats;
using ThoughtTree.Client.App.Outline;
using ThoughtTree.Domain.Clock;
using ThoughtTree.Domain.Export;
using ThoughtTree.Domain.Graph;

namespace ThoughtTree.Client.App.Export;

internal static class BranchExport
{
    public static ExportOpened OpenedFor(ItemId item, PastExports past, DeviceId device)
    {
        FormatChoice? lastFormat = past.LatestExportOf(item) is { } last ? FormatChoices.Of(last.Format) : null;
        return new(item, lastFormat, past.HasExportFrom(device) ? ExportWarning.Brief : ExportWarning.FullUnread);
    }

    public static ExportSheet SheetOf(ChosenExport.Open choice, ItemCount items, Tree tree) => new(TitleOf(choice.Item, tree).WithoutMarkers(), items, choice);

    public static ItemCount Count(ItemId top, Tree tree) => new(ItemsFrom(top, tree).Count());

    public static PreparedExport Prepare(ChosenExport.Open choice, TreeInMemory tree)
    {
        var branch = Branch(choice.Item, tree.Tree);
        var file = new ReadableFile(ReadableFileName.Of(TitleOf(choice.Item, tree.Tree), choice.Format), choice.Format.Written(branch));
        return new(choice.Item, new ItemCount(branch.Count), choice.Format, tree.Seen(), file);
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
        return [.. ItemsFrom(top, tree).Select(placed => ReadableOf(tree.Get(placed.Item), placed.Depth, links))];
    }

    private static ReadableItem ReadableOf(Item item, int depth, ItemLinks links) => new(depth, links.AsText(item.Title).Text, links.AsText(item.Note).Text);

    private static IEnumerable<(ItemId Item, int Depth)> ItemsFrom(ItemId top, Tree tree)
    {
        var waiting = new Stack<(ItemId Item, int Depth)>([(top, 0)]);
        while (waiting.TryPop(out var next))
        {
            yield return next;
            foreach (var child in tree.ChildrenOf(next.Item).Reverse())
            {
                waiting.Push((child, next.Depth + 1));
            }
        }
    }
}
