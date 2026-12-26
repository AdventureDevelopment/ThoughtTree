using System.Collections.Immutable;
using Contributions.App.General;
using Contributions.Domain;
using Fluxor;

namespace Contributions.App.Parts.Interaction;

public sealed record DraftTyped(string Text) : IEvent;

public sealed record WritingConfirmed : IEvent;

public sealed record FieldFocused : IEvent;

/// The browser took the keyboard out of the field. Leaving it saves (D-94).
public sealed record FieldLeft : IEvent;

public static class InteractionReducers
{
    [ReducerMethod]
    public static InteractionState On(InteractionState state, RowFocused focused) => state.At(focused.Pane, focused.Row.Item, Keyboard.OnRow);

    [ReducerMethod]
    public static InteractionState On(InteractionState state, TitleOpened opened) =>
        state.At(opened.Pane, opened.Row.Item, Keyboard.InField) with { Draft = new Draft(opened.Pane, opened.Row.Item, opened.Text, state.CurrentIn(opened.Pane)) };

    [ReducerMethod]
    public static InteractionState On(InteractionState state, DraftTyped typed) =>
        state.Draft is { } draft ? state with { Draft = draft with { Text = typed.Text } } : state;

    [ReducerMethod(typeof(FieldFocused))]
    public static InteractionState OnFieldFocused(InteractionState state) =>
        state.Draft is { } draft ? state with { KeyboardPane = draft.Pane, Keyboard = Keyboard.InField } : state;

    [ReducerMethod(typeof(FieldLeft))]
    public static InteractionState OnFieldLeft(InteractionState state) =>
        state.Keyboard is Keyboard.InField ? state with { Keyboard = Keyboard.Elsewhere } : state;

    [ReducerMethod]
    public static InteractionState On(InteractionState state, TitleKept kept) =>
        state.Draft?.Item == kept.Row.Item ? BackOnTheRow(state) with { Draft = null } : state;

    [ReducerMethod(typeof(WritingEnded))]
    public static InteractionState OnDropped(InteractionState state) => state.Draft is { } draft
        ? BackOnTheRow(state) with { Current = state.Current.SetItem(draft.Pane, draft.CameFrom ?? draft.Item), Draft = null }
        : state;

    [ReducerMethod]
    public static InteractionState On(InteractionState state, TreeEventsArrived arrived) =>
        state.Current.Values.All(Fits(state, arrived.Tree)) ? state : state with { Current = state.Current.Where(current => Fits(state, arrived.Tree)(current.Value)).ToImmutableDictionary() };

    private static Func<ItemId, bool> Fits(InteractionState state, Tree tree) => item => item == state.Draft?.Item || tree.Shows(item);

    private static InteractionState BackOnTheRow(InteractionState state) =>
        state.Keyboard is Keyboard.InField ? state with { Keyboard = Keyboard.OnRow } : state;
}

/// Says that a title was written; what that means is up to whoever opened it.
public sealed class WritingEffects(IState<InteractionState> interaction)
{
    private readonly IState<InteractionState> interaction = interaction;

    [EffectMethod(typeof(WritingConfirmed))]
    public Task HandleConfirmed(IDispatcher dispatcher) => this.Finish(dispatcher);

    [EffectMethod(typeof(FieldLeft))]
    public Task HandleLeft(IDispatcher dispatcher) => this.Finish(dispatcher);

    private Task Finish(IDispatcher dispatcher)
    {
        if (this.interaction.Value.Draft is { } draft)
        {
            dispatcher.Dispatch(new TitleWritten(draft.Pane, RowKey.Of(draft.Item), draft.Text));
        }

        return Task.CompletedTask;
    }
}

/// What the field in the one row shows.
public sealed record TitleView(string Text, bool HasKeyboard)
{
    public static TitleView? Of(InteractionState state, PaneId pane) =>
        state.Draft is { } draft && draft.Pane == pane ? new TitleView(draft.Text, state.In(pane).Keyboard is Keyboard.InField) : null;
}
