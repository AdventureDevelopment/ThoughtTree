using ThoughtTree.Client.App.Formats;
using ThoughtTree.Client.App.General;
using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Client.App.Documents;

internal static class ReadableBranch
{
    public static TitleText TitleOf(ItemId item, Tree tree) => TitleText.From(new ItemLinks(tree).AsText(tree.Get(item).Title));

    public static IReadOnlyList<ReadableItem> Of(ItemId top, Tree tree)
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
