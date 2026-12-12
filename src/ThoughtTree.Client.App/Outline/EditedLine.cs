using System.Collections.Immutable;
using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Client.App.Outline;

internal abstract record EditedLine(ItemId Item, TitleText Draft)
{
    public int Moves { get; init; }

    public NodeKey Key => new($"{NodeKey.Of(this.Item)}/{this.Moves}");

    public abstract ItemId? SavedItem { get; }

    public abstract Place PlaceIn(Tree tree);
}

internal sealed record NewLine(ItemId Item, Place Place, TitleText Draft) : EditedLine(Item, Draft)
{
    public override ItemId? SavedItem => this.Draft.IsEmpty() ? null : this.Item;

    public override Place PlaceIn(Tree tree) => this.Place;
}

internal sealed record ExistingLine(ItemId Item, TitleText Original, TitleText Draft, ImmutableList<MadeMove> MadeMoves) : EditedLine(Item, Draft)
{
    public override ItemId? SavedItem => this.Item;

    public override Place PlaceIn(Tree tree) => Place.Of(tree, this.Item);

    public ExistingLine After(MadeMove made) => this with { MadeMoves = this.MadeMoves.Add(made), Moves = this.Moves + 1 };
}
