using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Domain.Properties.Outline;

internal static class Hiding
{
    public static bool IsHidden(Tree tree, Item item)
    {
        for (Item? current = item; current is not null; current = current.Parent is { } parent ? tree.Find(parent) : null)
        {
            if (IsArchived(current))
            {
                return true;
            }
        }

        return false;
    }

    public static bool IsArchived(Item item) => item.Lifecycle == Lifecycle.Archived;
}
