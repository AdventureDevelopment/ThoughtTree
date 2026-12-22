namespace ThoughtTree.Client.App.Outline;

internal sealed class ShownNodes
{
    private IReadOnlyList<OutlineNode> last = [];

    public IReadOnlyList<OutlineNode> Show(IReadOnlyList<OutlineNode> nodes) => this.last = KeepingUnchanged(this.last, nodes);

    private static IReadOnlyList<OutlineNode> KeepingUnchanged(IReadOnlyList<OutlineNode> before, IReadOnlyList<OutlineNode> now)
    {
        var known = before.ToDictionary(node => node.Key);
        var shown = now.Select(node => known.TryGetValue(node.Key, out var shownBefore) ? KeepingUnchanged(shownBefore, node) : node).ToList();
        return shown.SequenceEqual(before, ReferenceEqualityComparer.Instance) ? before : shown;
    }

    private static OutlineNode KeepingUnchanged(OutlineNode before, OutlineNode now)
    {
        var children = KeepingUnchanged(before.Children, now.Children);
        return ReferenceEquals(children, before.Children) && now.ReadsTheSameAs(before) ? before : now.With(children);
    }
}
