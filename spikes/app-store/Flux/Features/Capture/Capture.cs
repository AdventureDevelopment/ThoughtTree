using AppStore.Flux.General;
using AppStore.Shared.Events;
using AppStore.Shared.States;
using AppStore.Shared.Tree;
using Fluxor;

namespace AppStore.Flux.Features.Capture;

public sealed record AddThought(PaneId Pane);

/// For capture a written title is a new item.
public sealed class CaptureEffects(TreeStore tree, IIds ids)
{
    public static readonly WriterId Writer = new("capture");

    private readonly TreeStore tree = tree;
    private readonly IIds ids = ids;

    [EffectMethod]
    public Task Handle(AddThought command, IDispatcher dispatcher)
    {
        dispatcher.Dispatch(new TitleOpened(Writer, command.Pane, this.ids.NextItem(), ""));
        return Task.CompletedTask;
    }

    [EffectMethod]
    public async Task Handle(TitleWritten written, IDispatcher dispatcher)
    {
        if (written.Writer != Writer)
        {
            return;
        }

        await this.tree.Write(Origin.ThisDevice, now => now.Find(written.Item) is null && !string.IsNullOrWhiteSpace(written.Text)
            ? [new Created(this.ids.NextAction(), written.Item, written.Text, null)]
            : []);
        dispatcher.Dispatch(new TitleKept(Writer));
    }
}
