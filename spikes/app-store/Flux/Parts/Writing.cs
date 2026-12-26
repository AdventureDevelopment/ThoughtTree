using System.Text.Json.Serialization;
using AppStore.Flux.General;
using AppStore.Shared.Events;
using AppStore.Shared.Parts.Sheets;
using AppStore.Shared.Parts.Writing;
using AppStore.Shared.Persist;
using AppStore.Shared.Tree;
using Fluxor;

namespace AppStore.Flux.Parts.Writing;

[JsonSerializable(typeof(WritingState))]
public sealed partial class WritingJson : JsonSerializerContext;

public sealed class WritingFeature : Feature<WritingState>, ISavedSlice
{
    public const string Name = "writing";

    public SavedAs SavedAs { get; } = new(Name, 1, WritingJson.Default.WritingState);

    public object ToSave => this.State;

    public override string GetName() => Name;

    protected override WritingState GetInitialState() => WritingState.Start;
}

public static class WritingReducers
{
    [ReducerMethod]
    public static WritingState On(WritingState state, WritingBegan began) => new(new Draft(began.Pane, began.Item, began.Title));

    [ReducerMethod]
    public static WritingState On(WritingState state, DraftTyped typed) =>
        state.Draft is { } draft ? new WritingState(draft with { Text = typed.Text }) : state;

    [ReducerMethod(typeof(WritingEnded))]
    public static WritingState OnEnded(WritingState state) => WritingState.Start;

    [ReducerMethod]
    public static WritingState On(WritingState state, Rehydrated again) => again.Saved.Of<WritingState>(WritingFeature.Name) ?? state;
}

public sealed class WritingEffects(IState<WritingState> writing, IState<ScreenState> screen, TreeStore tree, IIds ids)
{
    private readonly IState<WritingState> writing = writing;
    private readonly IState<ScreenState> screen = screen;
    private readonly TreeStore tree = tree;
    private readonly IIds ids = ids;

    [EffectMethod]
    public Task Handle(TitleTapped tapped, IDispatcher dispatcher)
    {
        if (SheetsDisplay.OpenSheet(this.screen.Value, this.writing.Value, this.tree.Tree) is null && this.tree.Tree.Find(tapped.Item) is { } item)
        {
            dispatcher.Dispatch(new ItemFocused(tapped.Pane, tapped.Item));
            dispatcher.Dispatch(new WritingBegan(tapped.Pane, tapped.Item, item.Title));
        }

        return Task.CompletedTask;
    }

    [EffectMethod(typeof(WritingConfirmed))]
    public async Task HandleConfirmed(IDispatcher dispatcher)
    {
        await this.tree.Write(Origin.ThisDevice, now => Decide(this.writing.Value, now, this.ids));
        dispatcher.Dispatch(new WritingEnded());
    }

    private static IReadOnlyList<TreeEvent> Decide(WritingState writing, Tree tree, IIds ids) =>
        writing.Draft is { } draft && tree.Find(draft.Item) is { } item && item.Title != draft.Text
            ? [new Renamed(ids.NextAction(), draft.Item, draft.Text)]
            : [];
}
