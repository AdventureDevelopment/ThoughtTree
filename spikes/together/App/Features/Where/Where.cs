using Contributions.App.General;
using Contributions.Domain;
using Fluxor;

namespace Contributions.App.Features.Where;

/// Added last: says under which item a row stands. The first look that depends on another item, so the tree is a part of what it says.
public sealed class WhereItStands(IState<TreeState> tree) : IDecorator
{
    public static readonly DecoratorId Id = new("where");

    private readonly IState<TreeState> tree = tree;

    public Looks? In(PaneId pane) => new Above(this.tree.Value.Tree);

    private sealed record Above(Tree Tree) : Looks
    {
        public override IEnumerable<Decoration> Of(Item item) =>
            item.Parent is { } parent && this.Tree.Find(parent) is { } above ? [new Mark(Id, Spot.AfterTitle, Look.Chip, above.Title, $"In {above.Title}")] : [];
    }
}

public sealed class WhereEntry : IEntry
{
    public string Name => "where";

    public void Register(Registry registry) => registry.Decorates<WhereItStands>();
}
