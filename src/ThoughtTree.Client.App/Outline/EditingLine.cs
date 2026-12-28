using ThoughtTree.Client.App.General;
using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Client.App.Outline;

internal sealed record EditingLine : LineState
{
    private EditingLine(EditedLine edited, ItemId? selectionAfterEnding)
        : base(edited)
    {
        this.SelectionAfterEnding = selectionAfterEnding;
    }

    public ItemId? SelectionAfterEnding { get; private init; }

    public override ScreenMode Mode => ScreenMode.Editing;

    public static EditingLine Of(ItemId item, ScreenContext context)
    {
        var title = TitleText.From(context.Tree.Tree.Get(item).Title);
        return new(new ExistingLine(item, title), item);
    }

    public static EditingLine New(Place place, ItemId? selectionAfterEnding, ScreenContext context) =>
        new(NewLine.EmptyAt(place, context.Tree), selectionAfterEnding);

    public override ScreenState Close(ScreenContext context) => this.End(context);

    public override ScreenState Cancel(ScreenContext context)
    {
        this.Edited.UndoMoves(context.Tree);
        return this.BrowsingAfter();
    }

    protected override Browsing BrowsingAfter() => Browsing.With(this.SelectionAfterEnding);

    protected override LineState WithCreated(ItemId created) => this with { SelectionAfterEnding = created };

    protected override ScreenState EndEmptyNewLine(ScreenContext context) => this.BrowsingAfter();

    protected override ScreenState Reorder(Place.Move move, ScreenContext context) => this.Move(move, context);

    protected override Place? Within(Tree tree, Place place) => place;
}
