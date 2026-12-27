using Contributions.App.General;
using Contributions.Domain;

namespace Contributions.App.Features.Archive;

/// An archived item takes its branch along, so of two where one is below the other, only the upper one is archived.
public sealed record ArchiveItems(IReadOnlySet<ItemId> Items) : ITreeCommand
{
    public IReadOnlyList<TreeEvent> Decide(Tree tree, ActionId action) => [.. this.Items.Where(item => tree.Shows(item) && !this.HasOneAbove(tree, item)).Select(item => new Archived(action, item))];

    private bool HasOneAbove(Tree tree, ItemId item)
    {
        for (var above = tree.Find(item)?.Parent; above is { } next; above = tree.Find(next)?.Parent)
        {
            if (this.Items.Contains(next))
            {
                return true;
            }
        }

        return false;
    }
}

public sealed class ArchiveOffer : ICommandOffer
{
    public string Name => "archive";

    public string Text => "Archive";

    public Reach Reach => Reach.SeveralItems;

    public bool IsAvailable(Target target, Tree tree) => target.Items.Any(tree.Shows);

    public object For(Target target) => new ArchiveItems(target.Items.ToHashSet());
}

public sealed class ArchiveEntry : IEntry
{
    public string Name => "archive";

    public void Register(Registry registry) => registry.Offers<ArchiveOffer>();
}
