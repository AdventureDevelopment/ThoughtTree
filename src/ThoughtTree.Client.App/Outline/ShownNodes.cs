using ThoughtTree.Client.App.General;

namespace ThoughtTree.Client.App.Outline;

internal sealed class ShownNodes
{
    private IReadOnlyList<OutlineNode> last = [];

    public ItemCount Rows => new(this.last.Sum(node => node.Rows.Value));

    public IReadOnlyList<OutlineNode> Show(IReadOnlyList<OutlineNode> nodes) => this.last = KeepingUnchanged(this.last, nodes);

    private static IReadOnlyList<OutlineNode> KeepingUnchanged(IReadOnlyList<OutlineNode> before, IReadOnlyList<OutlineNode> now)
    {
        if (before.Count == 0 || now.Count == 0)
        {
            return before.Count == now.Count ? before : now;
        }

        var known = before.Select(node => node.Key).SequenceEqual(now.Select(node => node.Key)) ? null : before.ToDictionary(node => node.Key);
        var shown = now.Select((node, index) => (known is null ? before[index] : known.GetValueOrDefault(node.Key)) is { } shownBefore ? KeepingUnchanged(shownBefore, node) : node).ToList();
        return shown.SequenceEqual(before, ReferenceEqualityComparer.Instance) ? before : shown;
    }

    private static OutlineNode KeepingUnchanged(OutlineNode before, OutlineNode now)
    {
        var children = KeepingUnchanged(before.Children, now.Children);
        return ReferenceEquals(children, before.Children) && now.ReadsTheSameAs(before) ? before : now.With(children);
    }
}
