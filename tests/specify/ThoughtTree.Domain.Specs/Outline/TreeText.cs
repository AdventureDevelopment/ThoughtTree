using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Domain.Specs.Outline;

internal static class TreeText
{
    /// <summary>The whole tree, archived items included: depth, id, parent, lifecycle, title, note, then anomalies.</summary>
    public static string Full(Tree tree)
    {
        var lines = new List<string>();
        Walk(tree.TopLevelOrder, 0);
        lines.AddRange(tree.Anomalies.Select(anomaly => $"anomaly {anomaly.Kind} {anomaly.EventId}"));
        return string.Join('\n', lines);

        void Walk(IReadOnlyList<ItemId> ids, int depth)
        {
            foreach (var id in ids)
            {
                var item = tree.Find(id)!;
                lines.Add($"{depth} {id} parent={item.Parent?.ToString() ?? "-"} {item.Lifecycle} '{item.Title}' '{item.Note}'");
                Walk(tree.ChildrenOf(id), depth + 1);
            }
        }
    }
}
