using AppStore.Own.Commands;
using AppStore.Own.Slices;
using AppStore.Own.Store;
using AppStore.Shared.Display;
using AppStore.Shared.Events;
using AppStore.Shared.States;
using AppStore.Shared.Tree;

namespace AppStore.Own.Features.Writing;

public sealed record BeginWriting(PaneId Pane, ItemId Item) : IAppCommand
{
    public IReadOnlyList<IEvent> Decide(States states, Tree tree, IIds ids) =>
        SheetsDisplay.OpenSheet(states.Of(Keys.Screen), states.Of(Keys.Writing), tree) is null && tree.Find(this.Item) is { } item
            ? [new ItemFocused(this.Pane, this.Item), new WritingBegan(this.Pane, this.Item, item.Title)]
            : [];
}

public sealed record FinishWriting : ITreeCommand
{
    public IReadOnlyList<IEvent> Afterwards => [new WritingEnded()];

    public IReadOnlyList<TreeEvent> Decide(States states, Tree tree, IIds ids) =>
        states.Of(Keys.Writing).Draft is { } draft && tree.Find(draft.Item) is { } item && item.Title != draft.Text
            ? [new Renamed(ids.NextAction(), draft.Item, draft.Text)]
            : [];
}
