using ThoughtTree.Client.App.Diagnostics;
using ThoughtTree.Client.App.General;
using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Client.App.Outline;

internal sealed record TreeShape(ItemCount Items, LogCount Levels, ItemCount Widest)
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
