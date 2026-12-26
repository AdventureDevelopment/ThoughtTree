using System.Collections.Immutable;
using Contributions.App.General;
using Contributions.App.Parts.Interaction;
using Contributions.Domain;
using Fluxor;

namespace Contributions.App.Parts.Bar;

public sealed record CommandView(string Name, string Text, bool Available);

/// What the outline reported last. It is the outline's state a second time: a bar that may not know the outline has to remember.
public sealed record BarState(ImmutableDictionary<PaneId, IReadOnlySet<ItemId>> Ticked);

public sealed class BarFeature : Feature<BarState>
{
    public override string GetName() => "bar";

    protected override BarState GetInitialState() => new(ImmutableDictionary<PaneId, IReadOnlySet<ItemId>>.Empty);
}

public static class BarReducers
{
    [ReducerMethod]
    public static BarState On(BarState state, SelectionReported reported) =>
        new(reported.Ticked is { } ticked ? state.Ticked.SetItem(reported.Pane, ticked) : state.Ticked.Remove(reported.Pane));
}

/// Asks the offered commands; while selecting they get the ticked items, otherwise the current one. It knows them by name only.
public sealed class CommandBar(IEnumerable<ICommandOffer> offers, IState<BarState> bar, IState<InteractionState> interaction, TreeStore tree, IDispatcher dispatcher)
{
    private readonly IReadOnlyList<ICommandOffer> offers = [.. offers];
    private readonly IState<BarState> bar = bar;
    private readonly IState<InteractionState> interaction = interaction;
    private readonly TreeStore tree = tree;
    private readonly IDispatcher dispatcher = dispatcher;

    public IReadOnlyList<CommandView> For(PaneId pane)
    {
        var target = this.TargetIn(pane);
        return [.. this.offers.Select(offer => new CommandView(offer.Name, offer.Text, offer.IsAvailable(target, this.tree.Tree)))];
    }

    public void Choose(PaneId pane, string name)
    {
        var target = this.TargetIn(pane);
        if (this.offers.SingleOrDefault(offer => offer.Name == name) is { } chosen && chosen.IsAvailable(target, this.tree.Tree))
        {
            this.dispatcher.Dispatch(chosen.For(target));
        }
    }

    private Target TargetIn(PaneId pane) =>
        this.bar.Value.Ticked.TryGetValue(pane, out var ticked) ? new Target(pane, [.. ticked])
        : this.interaction.Value.CurrentIn(pane) is { } current ? new Target(pane, [current])
        : new Target(pane, []);
}
