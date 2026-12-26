using Contributions.App.General;
using Contributions.Domain;

namespace Contributions.App.Features.Archive;

public sealed record ArchiveItems(IReadOnlyList<ItemId> Items) : ITreeCommand
{
    public IReadOnlyList<TreeEvent> Decide(Tree tree, ActionId action) => [.. this.Items.Where(tree.Shows).Select(item => new Archived(action, item))];
}

public sealed class ArchiveOffer : ICommandOffer
{
    public string Name => "archive";

    public string Text => "Archive";

    public bool IsAvailable(Target target, Tree tree) => target.Items.Any(tree.Shows);

    public object For(Target target) => new ArchiveItems(target.Items);
}

public sealed class ArchiveEntry : IEntry
{
    public string Name => "archive";

    public void Register(Registry registry) => registry.Offers<ArchiveOffer>();
}
