using Contributions.App.General;
using Fluxor;

namespace Contributions.App.Parts.Writing;

public sealed record DraftTyped(string Text) : IEvent;

public sealed record WritingConfirmed : IEvent;

public sealed record FieldFocused(PaneId Pane) : IActivatesPane;

public static class WritingReducers
{
    [ReducerMethod]
    public static WritingState On(WritingState state, TitleOpened opened) => new(new Draft(opened.Pane, opened.Row.Item, opened.Text), FieldKeyboard.InField);

    [ReducerMethod]
    public static WritingState On(WritingState state, DraftTyped typed) =>
        state.Draft is { } draft ? state with { Draft = draft with { Text = typed.Text } } : state;

    [ReducerMethod(typeof(FieldFocused))]
    public static WritingState OnFieldFocused(WritingState state) => state with { Keyboard = FieldKeyboard.InField };

    [ReducerMethod(typeof(FieldLeft))]
    public static WritingState OnFieldLeft(WritingState state) => state with { Keyboard = FieldKeyboard.Elsewhere };

    [ReducerMethod]
    public static WritingState On(WritingState state, TitleKept kept) => state.Draft?.Item == kept.Row.Item ? new(null, FieldKeyboard.Elsewhere) : state;

    [ReducerMethod(typeof(WritingEnded))]
    public static WritingState OnDropped(WritingState state) => new(null, FieldKeyboard.Elsewhere);
}

/// Says that a title was written; what that means is up to whoever opened it.
public sealed class WritingEffects(IState<WritingState> writing)
{
    private readonly IState<WritingState> writing = writing;

    [EffectMethod(typeof(WritingConfirmed))]
    public Task HandleConfirmed(IDispatcher dispatcher) => this.Finish(dispatcher);

    [EffectMethod(typeof(FieldLeft))]
    public Task HandleLeft(IDispatcher dispatcher) => this.Finish(dispatcher);

    private Task Finish(IDispatcher dispatcher)
    {
        if (this.writing.Value.Draft is { } draft)
        {
            dispatcher.Dispatch(new TitleWritten(draft.Pane, RowKey.Of(draft.Item), draft.Text));
        }

        return Task.CompletedTask;
    }
}

/// What the field in the one row shows.
public sealed record TitleView(string Text, FieldKeyboard Keyboard)
{
    public static TitleView? Of(WritingState state, PaneId pane) =>
        state.Draft is { } draft && draft.Pane == pane ? new TitleView(draft.Text, state.Keyboard) : null;
}
