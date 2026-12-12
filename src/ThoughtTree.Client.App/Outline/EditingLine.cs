using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Client.App.Outline;

internal sealed record EditingLine : LineState
{
    private EditingLine(EditedLine edited, ItemId? returnSelection)
        : base(edited)
    {
        this.ReturnSelection = returnSelection;
    }

    public ItemId? ReturnSelection { get; private init; }

    public override ScreenMode Mode => ScreenMode.Editing;

    public static EditingLine Of(ItemId item, ScreenContext context)
    {
        var title = TitleText.From(context.Tree.Tree.Get(item).Title);
        return new(new ExistingLine(item, title, title, []), item);
    }

    public static EditingLine New(Place place, ItemId? returnSelection, ScreenContext context) =>
        new(new NewLine(context.Tree.NewItemId(), place, TitleText.Empty), returnSelection);

    public override ScreenState Close(ScreenContext context) => this.End(context);

    public override ScreenState Cancel(ScreenContext context)
    {
        if (this.Edited is ExistingLine { MadeMoves.IsEmpty: false } line)
        {
            context.Tree.MoveBack(line.MadeMoves);
        }

        return this.Ended(context);
    }

    protected override Browsing Ended(ScreenContext context) => Browsing.With(this.ReturnSelection);

    protected override LineState Kept(ItemId created) => this with { ReturnSelection = created };

    protected override ScreenState EndEmptyNewLine(ScreenContext context) => this.Ended(context);

    protected override ScreenState Reorder(Place.Move move, ScreenContext context) => this.Move(move, context);

    protected override bool Allows(Tree tree, Place place) => true;
}
