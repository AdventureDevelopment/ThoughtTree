using Fluxor;
using LineSpike.App.General;
using LineSpike.Domain;

namespace LineSpike.App.A.Outline;

public sealed record RenameHere(ItemId Item);

public sealed record NewLineBelow(ItemId Item);

/// What the outline needs: a place that somebody else fills, and somebody who takes over when a title is tapped.
public interface IOutlineGap
{
    Gap? Gap { get; }

    void Rename(Item item);

    void New(Position at);
}

public sealed class OutlineEffects(TreeStore tree, IOutlineGap gap)
{
    private readonly TreeStore tree = tree;
    private readonly IOutlineGap gap = gap;

    [EffectMethod]
    public Task Handle(RenameHere command, IDispatcher dispatcher)
    {
        this.gap.Rename(this.tree.Tree.Find(command.Item)!);
        return Task.CompletedTask;
    }

    [EffectMethod]
    public Task Handle(NewLineBelow command, IDispatcher dispatcher)
    {
        this.gap.New(new Position(this.tree.Tree.Find(command.Item)!.Parent, command.Item));
        return Task.CompletedTask;
    }
}

public sealed class OutlineDisplay(TreeStore tree, IOutlineGap gap, IEnumerable<IHome> home)
{
    private readonly TreeStore tree = tree;
    private readonly IOutlineGap gap = gap;
    private readonly IEnumerable<IHome> home = home;

    public IReadOnlyList<Row> Rows => General.Rows.Of(this.tree, this.home.SingleOrDefault()?.Item, this.gap.Gap);
}
