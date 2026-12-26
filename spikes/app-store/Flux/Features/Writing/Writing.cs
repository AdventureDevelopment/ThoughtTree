using AppStore.Shared.Display;
using AppStore.Shared.Events;
using AppStore.Shared.States;
using AppStore.Shared.Tree;
using Fluxor;

namespace AppStore.Flux.Features.Writing;

public sealed record BeginWriting(PaneId Pane, ItemId Item);

public sealed record FinishWriting;

public sealed class WritingEffects(IState<WritingState> writing, IState<ScreenState> screen, TreeStore tree, IIds ids)
{
    private readonly IState<WritingState> writing = writing;
    private readonly IState<ScreenState> screen = screen;
    private readonly TreeStore tree = tree;
    private readonly IIds ids = ids;

    [EffectMethod]
    public Task Handle(BeginWriting command, IDispatcher dispatcher)
    {
        if (Displays.OpenSheet(this.screen.Value, this.writing.Value, this.tree.Tree) is null && this.tree.Tree.Find(command.Item) is { } item)
        {
            dispatcher.Dispatch(new ItemFocused(command.Pane, command.Item));
            dispatcher.Dispatch(new WritingBegan(command.Pane, command.Item, item.Title));
        }

        return Task.CompletedTask;
    }

    [EffectMethod(typeof(FinishWriting))]
    public async Task HandleFinish(IDispatcher dispatcher)
    {
        await this.tree.Write(Origin.ThisDevice, now => Decide(this.writing.Value, now, this.ids));
        dispatcher.Dispatch(new WritingEnded());
    }

    private static IReadOnlyList<TreeEvent> Decide(WritingState writing, Tree tree, IIds ids) =>
        writing.Draft is { } draft && tree.Find(draft.Item) is { } item && item.Title != draft.Text
            ? [new Renamed(ids.NextAction(), draft.Item, draft.Text)]
            : [];
}
