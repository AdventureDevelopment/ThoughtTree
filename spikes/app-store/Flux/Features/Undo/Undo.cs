using AppStore.Shared.Events;
using AppStore.Shared.States;
using AppStore.Shared.Tree;
using Fluxor;

namespace AppStore.Flux.Features.Undo;

public sealed record UndoArchive;

public sealed class UndoEffects(IState<MessageState> message, TreeStore tree, IIds ids)
{
    private readonly IState<MessageState> message = message;
    private readonly TreeStore tree = tree;
    private readonly IIds ids = ids;

    [EffectMethod(typeof(UndoArchive))]
    public Task Handle(IDispatcher dispatcher) =>
        this.tree.Write(Origin.ThisDevice, now => Decide(this.message.Value, now, this.ids.NextAction()));

    private static IReadOnlyList<TreeEvent> Decide(MessageState message, Tree tree, ActionId action) =>
    [
        .. message.Archived
            .Where(item => tree.Find(item) is { Archived: true })
            .Select(item => new Unarchived(action, item)),
    ];
}
