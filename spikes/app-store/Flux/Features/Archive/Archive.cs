using AppStore.Flux.States;
using AppStore.Shared.Events;
using AppStore.Shared.States;
using AppStore.Shared.Tree;
using Fluxor;

namespace AppStore.Flux.Features.Archive;

public sealed record ArchiveTicked(PaneId Pane);

public sealed class ArchiveEffects(IState<PanesState> panes, TreeStore tree, IIds ids)
{
    private readonly IState<PanesState> panes = panes;
    private readonly TreeStore tree = tree;
    private readonly IIds ids = ids;

    [EffectMethod]
    public Task Handle(ArchiveTicked command, IDispatcher dispatcher) =>
        this.tree.Write(Origin.ThisDevice, _ => Decide(this.panes.Value.Of(command.Pane), this.ids.NextAction()));

    private static IReadOnlyList<TreeEvent> Decide(PaneState pane, ActionId action) =>
        [.. pane.Ticked.Select(item => new Archived(action, item))];
}
