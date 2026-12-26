using System.Collections.Immutable;
using Contributions.App.General;
using Contributions.Domain;
using Fluxor;

namespace Contributions.App.Parts.Interaction;

public sealed record SelectingToggled(PaneId Pane) : IEvent;

public sealed class SelectOffer : ICommandOffer
{
    public string Name => "select";

    public string Text => "Select";

    public bool IsAvailable(Target target, Tree tree) => true;

    public object For(Target target) => new SelectingToggled(target.Pane);
}

/// A circle on every row while selecting, nothing otherwise.
public sealed class SelectionCircle(IState<InteractionState> interaction) : IDecorator
{
    public static readonly DecoratorId Id = new("selection");

    private readonly IState<InteractionState> interaction = interaction;

    public IEnumerable<Decoration> For(PaneId pane, Item item) => this.interaction.Value.Of(pane).Ticked is { } ticked
        ? [new Mark(Id, Spot.BeforeTitle, ticked.Contains(item.Id) ? Look.FullCircle : Look.EmptyCircle, "", $"Select {item.Title}")]
        : [];
}

public static class SelectingReducers
{
    [ReducerMethod]
    public static InteractionState On(InteractionState state, SelectingToggled toggled)
    {
        var pane = state.Of(toggled.Pane);
        return state.With(toggled.Pane, pane with { Ticked = pane.Ticked is null ? ImmutableHashSet<ItemId>.Empty : null });
    }

    [ReducerMethod]
    public static InteractionState On(InteractionState state, DecorationTapped tapped) =>
        tapped.By == SelectionCircle.Id ? state.With(tapped.Pane, state.Of(tapped.Pane).Toggle(tapped.Row.Item)) : state;
}

/// A slice may not start anything, so somebody else has to say "new for these items".
public sealed class SelectionLooks
{
    [EffectMethod]
    public Task On(SelectingToggled toggled, IDispatcher dispatcher)
    {
        dispatcher.Dispatch(new LooksChanged(toggled.Pane, null));
        return Task.CompletedTask;
    }

    [EffectMethod]
    public Task On(DecorationTapped tapped, IDispatcher dispatcher)
    {
        if (tapped.By == SelectionCircle.Id)
        {
            dispatcher.Dispatch(new LooksChanged(tapped.Pane, [tapped.Row]));
        }

        return Task.CompletedTask;
    }
}
