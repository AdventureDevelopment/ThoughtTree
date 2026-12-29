using System.Collections.Immutable;
using ThoughtTree.Client.App.General;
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

    public NodeKey Key => NodeKey.OfMovedLine(this.Item, this.Moves);

    public ItemId? SavedItem => this.CreatedItem ?? this.ExistingItem;

    public abstract ItemId? CreatedItem { get; }

    public abstract ItemId? ExistingItem { get; }

    public abstract Place? NewPlace { get; }

    private int Moves { get; init; }

    public ItemId? ItemAt(NodeKey node) => this.Key == node ? this.Item : null;

    public abstract bool IsEmptyNewLine();

    public abstract Place PlaceIn(Tree tree);

    public abstract ItemId? Save(TreeInMemory tree);

    public abstract StoredLine Stored(TreeInMemory tree);

    public abstract EditedLine MovedTo(Place place, TreeInMemory tree);

    public abstract void UndoMoves(TreeInMemory tree);

    protected EditedLine WithOneMoreMove() => this with { Moves = this.Moves + 1 };

    protected EditedLine KeepingMovesIn(EditedLine next) => next with { Moves = this.Moves };
}

internal sealed record NewLine : EditedLine
{
    public NewLine(ItemId item, Place place, TitleText draft)
        : base(item, draft)
    {
        this.Place = place;
    }

    public Place Place { get; private init; }

    public static NewLine EmptyAt(Place place, TreeInMemory tree) => new(tree.NewItemId(), place, TitleText.Empty);

    public override ItemId? CreatedItem => this.Draft.IsEmpty() ? null : this.Item;

    public override ItemId? ExistingItem => null;

    public override Place? NewPlace => this.Place;

    public override bool IsEmptyNewLine() => this.Draft.IsEmpty();

    public override Place PlaceIn(Tree tree) => this.Place;

    public override ItemId? Save(TreeInMemory tree)
    {
        if (this.CreatedItem is { } created)
        {
            tree.Create(created, this.Place, this.Draft.ToTitle(), Note.Empty);
        }

        return this.CreatedItem;
    }

    public override StoredLine Stored(TreeInMemory tree) =>
        this.Save(tree) is { } created ? new StoredLine(this.KeepingMovesIn(new ExistingLine(created, this.Draft)), created) : new StoredLine(this, null);

    public override EditedLine MovedTo(Place place, TreeInMemory tree) => (this with { Place = place }).WithOneMoreMove();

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

    public override ItemId? CreatedItem => null;

    public override ItemId? ExistingItem => this.Item;

    public override Place? NewPlace => null;

    public override bool IsEmptyNewLine() => false;

    public override Place PlaceIn(Tree tree) => Place.Of(tree, this.Item);

    public override ItemId? Save(TreeInMemory tree)
    {
        this.RenameIn(tree);
        return this.Item;
    }

    public override StoredLine Stored(TreeInMemory tree)
    {
        this.RenameIn(tree);
        return new StoredLine(this with { Original = this.Draft, MadeMoves = [] }, null);
    }

    public override EditedLine MovedTo(Place place, TreeInMemory tree)
    {
        var before = this.PlaceIn(tree.Tree);
        return (this with { MadeMoves = this.MadeMoves.Add(new MadeMove(tree.Move(this.Item, place), before)) }).WithOneMoreMove();
    }

    public override void UndoMoves(TreeInMemory tree)
    {
        if (!this.MadeMoves.IsEmpty)
        {
            tree.MoveBack(this.MadeMoves);
        }
    }

    private void RenameIn(TreeInMemory tree)
    {
        if (this.Draft != this.Original)
        {
            tree.Rename(this.Item, this.Draft.ToTitle());
        }
    }
}
