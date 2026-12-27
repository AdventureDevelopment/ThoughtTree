using Contributions.App.General;
using Contributions.Domain;

namespace Contributions.App.Features.Archive;

/// An archived item takes its branch along, so of two where one is below the other, only the upper one is archived.
public sealed record ArchiveItems(IReadOnlySet<ItemId> Items) : ITreeCommand
{
    public IReadOnlyList<TreeEvent> Decide(Tree tree, ActionId action) => [.. tree.Topmost(this.Items).Select(item => new Archived(action, item))];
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
