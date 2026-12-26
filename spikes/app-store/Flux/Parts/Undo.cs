using System.Collections.Immutable;
using AppStore.Shared.Events;
using AppStore.Shared.Tree;
using Fluxor;

namespace AppStore.Flux.Parts.Undo;

public sealed record UndoAction(ActionId Action);

/// The archives of the last action on this device; other events cannot be undone in this spike.
public sealed record UndoState(ImmutableList<Archived> LastArchived);

public sealed class UndoFeature : Feature<UndoState>
{
    public override string GetName() => "undo";

    protected override UndoState GetInitialState() => new([]);
}

public static class UndoReducers
{
    [ReducerMethod]
    public static UndoState On(UndoState state, TreeEventsArrived arrived) =>
        arrived.Origin == Origin.ThisDevice ? new UndoState([.. arrived.Events.OfType<Archived>()]) : state;
}

public sealed class UndoEffects(IState<UndoState> undo, TreeStore tree, IIds ids)
{
    private readonly IState<UndoState> undo = undo;
    private readonly TreeStore tree = tree;
    private readonly IIds ids = ids;

    [EffectMethod]
    public Task Handle(UndoAction command, IDispatcher dispatcher) =>
        this.tree.Write(Origin.ThisDevice, now => Decide(this.undo.Value, command.Action, now, this.ids.NextAction()));

    private static IReadOnlyList<TreeEvent> Decide(UndoState undo, ActionId undone, Tree tree, ActionId action) =>
    [
        .. undo.LastArchived
            .Where(archived => archived.Action == undone && tree.Find(archived.Item) is { Archived: true })
            .Select(archived => new Unarchived(action, archived.Item)),
    ];
}
