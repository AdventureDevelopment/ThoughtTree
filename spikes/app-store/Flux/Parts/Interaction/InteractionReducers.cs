using System.Collections.Immutable;
using AppStore.Flux.General;
using AppStore.Shared.Events;
using AppStore.Shared.Tree;
using Fluxor;

namespace AppStore.Flux.Parts.Interaction;

public static class PanesReducers
{
    [ReducerMethod]
    public static InteractionState On(InteractionState state, ItemTicked ticked) =>
        state with { Panes = state.Panes.With(ticked.Pane, state.Panes.Of(ticked.Pane).Toggle(ticked.Item)) };

    [ReducerMethod]
    public static InteractionState On(InteractionState state, ItemFocused focused) =>
        state with { Panes = state.Panes.With(focused.Pane, state.Panes.Of(focused.Pane) with { Focused = focused.Item }) with { Keyboard = focused.Pane, Spot = KeyboardSpot.Tick } };

    [ReducerMethod(typeof(TitleFieldFocused))]
    public static InteractionState OnFieldFocused(InteractionState state) => state.Draft is { } draft
        ? state with { Panes = state.Panes with { Keyboard = draft.Pane, Spot = KeyboardSpot.TitleField } }
        : state;
}

public static class WritingReducers
{
    [ReducerMethod]
    public static InteractionState On(InteractionState state, TitleOpened opened) => state.OpenSheet is not null
        ? state
        : state with
        {
            Draft = new Draft(opened.Writer, opened.Pane, opened.Item, opened.Text, Sight.InSight),
            Panes = state.Panes.With(opened.Pane, state.Panes.Of(opened.Pane) with { Focused = opened.Item }) with { Keyboard = opened.Pane, Spot = KeyboardSpot.TitleField },
        };

    [ReducerMethod]
    public static InteractionState On(InteractionState state, DraftTyped typed) =>
        state.Draft is { } draft ? state with { Draft = draft with { Text = typed.Text } } : state;

    [ReducerMethod]
    public static InteractionState On(InteractionState state, TitleKept kept) => state.Draft?.Writer == kept.Writer ? Closed(state) : state;

    [ReducerMethod(typeof(WritingEnded))]
    public static InteractionState OnDropped(InteractionState state) => Closed(state);

    private static InteractionState Closed(InteractionState state) =>
        state with { Draft = null, Panes = state.Panes.Spot == KeyboardSpot.Tick ? state.Panes : state.Panes with { Spot = KeyboardSpot.Tick } };
}

public static class SheetsReducers
{
    [ReducerMethod]
    public static InteractionState On(InteractionState state, SheetReady ready) => state with { Sheets = state.Sheets.Add(ready.Sheet) };

    [ReducerMethod]
    public static InteractionState On(InteractionState state, SheetClosed closed) => state with { Sheets = state.Sheets.Remove(closed.Sheet) };
}

public static class FittingReducers
{
    [ReducerMethod]
    public static InteractionState On(InteractionState state, TreeEventsArrived arrived) => Fitting(state, arrived.Tree);

    [ReducerMethod]
    public static InteractionState On(InteractionState state, Rehydrated again)
    {
        var panes = again.Saved.Of<SavedPanes>(InteractionFeature.SavedPanes.Key) is { } saved
            ? new Panes(saved.ByPane.ToImmutableDictionary(), saved.Keyboard, saved.Spot)
            : state.Panes;
        return Fitting(state with { Panes = panes, Draft = again.Saved.Of<SavedDraft>(InteractionFeature.SavedDraft.Key)?.Draft ?? state.Draft }, again.Tree);
    }

    private static InteractionState Fitting(InteractionState state, Tree tree)
    {
        var draft = state.Draft?.Fitting(tree);
        return state with { Panes = state.Panes.Fitting(tree), Draft = draft == state.Draft ? state.Draft : draft };
    }
}

/// Says that a title was written; what that means is up to whoever opened it.
public sealed class WritingEffects(IState<InteractionState> interaction)
{
    private readonly IState<InteractionState> interaction = interaction;

    [EffectMethod(typeof(WritingConfirmed))]
    public Task HandleConfirmed(IDispatcher dispatcher)
    {
        if (this.interaction.Value.Draft is { } draft)
        {
            dispatcher.Dispatch(new TitleWritten(draft.Writer, draft.Item, draft.Text));
        }

        return Task.CompletedTask;
    }
}
