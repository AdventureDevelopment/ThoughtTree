using System.Collections.Immutable;
using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Client.App.Outline;

internal abstract record EditedLine
{
    private protected EditedLine(ItemId item, TitleText draft)
    {
        this.Item = item;
        this.Draft = draft;
    }

    public ItemId Item { get; private init; }

    public TitleText Draft { get; init; }

    public int Moves { get; init; }

    public NodeKey Key => new($"{NodeKey.Of(this.Item)}/{this.Moves}");

    public abstract ItemId? SavedItem { get; }

    public abstract ItemId? CreatedItem { get; }

    public abstract ItemId? ExistingItem { get; }

    public abstract Place? NewPlace { get; }

    public abstract Place PlaceIn(Tree tree);

    public abstract ItemId? Save(TreeInMemory tree);

    public abstract EditedLine MovedTo(Place place, TreeInMemory tree);

    public abstract void UndoMoves(TreeInMemory tree);
}

internal sealed record NewLine : EditedLine
{
    public NewLine(ItemId item, Place place, TitleText draft)
        : base(item, draft)
    {
        this.Place = place;
    }

    public Place Place { get; private init; }

    public override ItemId? SavedItem => this.Draft.IsEmpty() ? null : this.Item;

    public override ItemId? CreatedItem => this.SavedItem;

    public override ItemId? ExistingItem => null;

    public override Place? NewPlace => this.Place;

    public override Place PlaceIn(Tree tree) => this.Place;

    public override ItemId? Save(TreeInMemory tree)
    {
        if (this.CreatedItem is { } created)
        {
            tree.Create(created, this.Place, this.Draft.ToTitle(), Note.Empty);
        }

        return this.CreatedItem;
    }

    public override EditedLine MovedTo(Place place, TreeInMemory tree) => this with { Place = place, Moves = this.Moves + 1 };

    public override void UndoMoves(TreeInMemory tree)
    {
    }
}

internal sealed record ExistingLine : EditedLine
{
    public ExistingLine(ItemId item, TitleText title)
        : base(item, title)
    {
        this.Original = title;
    }

    public TitleText Original { get; private init; }

    public ImmutableList<MadeMove> MadeMoves { get; private init; } = [];

    public override ItemId? SavedItem => this.Item;

    public override ItemId? CreatedItem => null;

    public override ItemId? ExistingItem => this.Item;

    public override Place? NewPlace => null;

    public override Place PlaceIn(Tree tree) => Place.Of(tree, this.Item);

    public override ItemId? Save(TreeInMemory tree)
    {
        if (this.Draft != this.Original)
        {
            tree.Rename(this.Item, this.Draft.ToTitle());
        }

        return this.Item;
    }

    public override EditedLine MovedTo(Place place, TreeInMemory tree)
    {
        var before = this.PlaceIn(tree.Tree);
        return this with { MadeMoves = this.MadeMoves.Add(new MadeMove(tree.Move(this.Item, place), before)), Moves = this.Moves + 1 };
    }

    public override void UndoMoves(TreeInMemory tree)
    {
        if (!this.MadeMoves.IsEmpty)
        {
            tree.MoveBack(this.MadeMoves);
        }
    }
}
