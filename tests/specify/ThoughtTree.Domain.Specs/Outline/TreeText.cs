using ThoughtTree.Domain.Outline;
using ThoughtTree.Testing.Outline;

namespace ThoughtTree.Domain.Specs.Outline;

internal static class TreeText
{
    public static string ToOutline(this Tree tree) =>
        OutlineText.Of(tree.VisibleOutline().Select(entry => new OutlineTextLine(entry.Depth.Levels, entry.Item.Title.Text, IsEdited: false)));

    public static IReadOnlyList<string> RestoreView(this Tree tree) =>
        [.. tree.AllItems.Where(item => item.Lifecycle == Lifecycle.Archived).Select(item => item.Title.Text).Order(StringComparer.Ordinal)];

    public static string Full(Tree tree)
    {
        var lines = new List<string> { $"tree {tree.Lifecycle}" };
        Walk(tree.TopLevelOrder, 0);
        lines.AddRange(tree.Anomalies.Select(anomaly => $"anomaly {anomaly.Kind} {anomaly.EventId}"));
        return string.Join('\n', lines);

        void Walk(IReadOnlyList<ItemId> ids, int depth)
        {
            foreach (var id in ids)
            {
                var item = tree.Find(id)!;
                lines.Add($"{depth} {id} parent={item.Parent?.ToString() ?? "-"} '{item.Title}' '{item.Note}'");
                Walk(tree.ChildrenOf(id), depth + 1);
            }
        }
    }
}
