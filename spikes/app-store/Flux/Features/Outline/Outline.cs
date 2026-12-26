using AppStore.Flux.General;
using AppStore.Shared.Events;
using AppStore.Shared.Tree;
using Fluxor;

namespace AppStore.Flux.Features.Outline;

public sealed record OutlineRow(ItemId Item, string Title, int Depth);

public static class OutlineRows
{
    public static readonly WriterId Writer = new("outline");

    public static IReadOnlyList<OutlineRow> Of(Tree tree) => [.. tree.Outline().Select(row => new OutlineRow(row.Item.Id, row.Item.Title, row.Depth))];
}

/// For the outline a written title is a new name.
public sealed class RenamingEffects(TreeStore tree, IIds ids)
{
    private readonly TreeStore tree = tree;
    private readonly IIds ids = ids;

    [EffectMethod]
    public async Task Handle(TitleWritten written, IDispatcher dispatcher)
    {
        if (written.Writer != OutlineRows.Writer)
        {
            return;
        }

        await this.tree.Write(Origin.ThisDevice, now => now.Find(written.Item) is { } item && item.Title != written.Text
            ? [new Renamed(this.ids.NextAction(), written.Item, written.Text)]
            : []);
        dispatcher.Dispatch(new TitleKept(written.Writer));
    }
}
