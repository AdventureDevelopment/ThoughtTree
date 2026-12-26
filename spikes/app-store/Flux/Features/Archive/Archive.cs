using AppStore.Flux.General;
using AppStore.Shared.Tree;
using Fluxor;

namespace AppStore.Flux.Features.Archive;

public sealed record ArchiveItems(IReadOnlyCollection<ItemId> Items) : ITreeCommand
{
    public IReadOnlyList<TreeEvent> Decide(Tree tree, IIds ids)
    {
        var action = ids.NextAction();
        return [.. this.Items.Where(item => tree.Find(item) is { Archived: false }).Select(item => new Archived(action, item))];
    }
}

public sealed class ArchiveOffer : ICommandOffer
{
    public string Name => "archive";

    public string Text => "Archive";

    public WorksOn WorksOn => WorksOn.Items;

    public IStateChangedNotifier? DependsOn => null;

    public bool IsAvailable(IReadOnlyCollection<ItemId> items, Tree tree) => items.Any(tree.Shows);

    public object For(IReadOnlyCollection<ItemId> items) => new ArchiveItems(items);
}
