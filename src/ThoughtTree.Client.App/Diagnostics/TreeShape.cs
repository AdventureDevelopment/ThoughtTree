using ThoughtTree.Client.App.Outline;
using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Client.App.Diagnostics;

internal sealed record TreeShape(ItemCount Items, ItemCount Levels, ItemCount Widest)
{
    public static TreeShape Of(Tree tree)
    {
        var levels = 0;
        var widest = 0;
        for (var level = tree.TopLevelOrder; level.Count > 0; level = [.. level.SelectMany(item => tree.ChildrenOf(item))])
        {
            levels++;
            widest = Math.Max(widest, level.Max(item => tree.ChildrenOf(item).Count));
        }

        return new TreeShape(new(tree.AllItems.Count), new(levels), new(Math.Max(widest, tree.TopLevelOrder.Count)));
    }
}
