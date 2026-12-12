using ThoughtTree.Client.App.Focus;
using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Client.App.Outline;

internal abstract record LineState : ScreenState
{
    private protected LineState(EditedLine edited)
    {
        this.Edited = edited;
    }

    public EditedLine Edited { get; private init; }

    public FieldExit Exit { get; private init; } = FieldExit.EndsEditing;

    public override EditedLine? Line => this.Edited;

    public override KeyboardTarget KeyboardTarget => KeyboardTarget.Title;

    public override ItemId? Selected => null;

    public override Writing Writing => Writing.Nothing;

    public override Browsing End(ScreenContext context) => this.Saved(context).Kept.Ended(context);

    public override ScreenState Done(ScreenContext context) => this.Close(context);

    public override ScreenState Type(TitleText draft, ScreenContext context)
    {
        var typed = TypedTitle.Of(draft);
        return typed.Entry switch
        {
            TitleEntry.Confirmed => this.Drafted(typed.Text).Enter(context),
            TitleEntry.Typing => this.TypeInto(draft, context),
        };
    }

    public override ScreenState Backspace(ScreenContext context)
    {
        if (!this.Edited.Draft.IsEmpty())
        {
            return this;
        }

        if (this.PlaceAfter(OutlineCommands.Outdented, context) is not null)
        {
            return this.Outdent(context);
        }

        return this.Edited is NewLine ? this.EndEmptyNewLine(context) : this;
    }

    public override ScreenState Enter(ScreenContext context)
    {
        var (kept, saved) = this.Saved(context);
        return saved is { } item
            ? kept with { Edited = new NewLine(context.Tree.NewItemId(), OutlineCommands.Below(context.Tree.Tree, item), TitleText.Empty) }
            : kept.EndEmptyNewLine(context);
    }

    public override ScreenState TabFromTitleField() => this with { Exit = FieldExit.KeepsEditing };

    public override ScreenState ShiftTabFromTitleField() => this with { Exit = FieldExit.EndsEditing };

    public override ScreenState Leave(NodeKey node, ScreenContext context)
    {
        var endsEditing = this.Exit switch
        {
            FieldExit.EndsEditing => this.Edits(node),
            FieldExit.KeepsEditing => false,
        };
        var left = this with { Exit = FieldExit.EndsEditing };
        return endsEditing ? left.Close(context) : left;
    }

    public override ScreenState Indent(ScreenContext context) => this.Move(OutlineCommands.Indented, context);

    public override ScreenState Outdent(ScreenContext context) => this.Move(OutlineCommands.Outdented, context);

    public override ScreenState MoveUp(ScreenContext context) => this.Reorder(OutlineCommands.MovedUp, context);

    public override ScreenState MoveDown(ScreenContext context) => this.Reorder(OutlineCommands.MovedDown, context);

    public abstract ScreenState Close(ScreenContext context);

    protected abstract Browsing Ended(ScreenContext context);

    protected abstract LineState Kept(ItemId created);

    protected abstract ScreenState EndEmptyNewLine(ScreenContext context);

    protected abstract ScreenState Reorder(Place.Move move, ScreenContext context);

    protected abstract bool Allows(Tree tree, Place place);

    protected ScreenState Move(Place.Move move, ScreenContext context)
    {
        if (this.PlaceAfter(move, context) is not { } place)
        {
            return this;
        }

        context.Navigator.Reveal(place);
        switch (this.Edited)
        {
            case NewLine newLine:
                return this with { Edited = newLine with { Place = place, Moves = newLine.Moves + 1 } };
            case ExistingLine existing:
                var before = existing.PlaceIn(context.Tree.Tree);
                return this with { Edited = existing.After(new MadeMove(context.Tree.Move(existing.Item, place), before)) };
            default:
                return this;
        }
    }

    private (LineState Kept, ItemId? Saved) Saved(ScreenContext context)
    {
        switch (this.Edited)
        {
            case NewLine newLine when !newLine.Draft.IsEmpty():
                context.Tree.Create(newLine.Item, newLine.Place, newLine.Draft.ToTitle(), Note.Empty);
                return (this.Kept(newLine.Item), newLine.Item);
            case ExistingLine existing:
                if (existing.Draft != existing.Original)
                {
                    context.Tree.Rename(existing.Item, existing.Draft.ToTitle());
                }

                return (this, existing.Item);
            default:
                return (this, null);
        }
    }

    private LineState Drafted(TitleText draft) => this with { Edited = this.Edited with { Draft = draft } };

    private ScreenState TypeInto(TitleText draft, ScreenContext context)
    {
        var nests = this.Edited.Draft.IsEmpty() && draft == TitleText.Space && this.PlaceAfter(OutlineCommands.Indented, context) is not null;
        return nests ? this.Indent(context) : this.Drafted(draft);
    }

    private Place? PlaceAfter(Place.Move move, ScreenContext context)
    {
        var tree = context.Tree.Tree;
        return move(tree, this.Edited.PlaceIn(tree), this.Edited.Item) is { } place && this.Allows(tree, place) ? place : null;
    }
}
