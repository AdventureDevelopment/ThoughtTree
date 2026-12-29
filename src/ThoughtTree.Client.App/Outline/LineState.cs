using ThoughtTree.Client.App.Focus;
using ThoughtTree.Client.App.General;
using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Client.App.Outline;

internal abstract record LineState : KeptState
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

    public override Browsing End(ScreenContext context) => this.Save(context).Line.Finish(context);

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

        if (this.PlaceAfter(OutlineCommands.Outdented, context) is { } place)
        {
            return this.MovedTo(place, context);
        }

        return this.Edited.IsEmptyNewLine() ? this.EndEmptyNewLine(context) : this;
    }

    public override ScreenState Enter(ScreenContext context)
    {
        var (line, saved) = this.Save(context);
        return saved is { } item
            ? line with { Edited = NewLine.EmptyAt(OutlineCommands.Below(context.Tree.Tree, item), context.Tree) }
            : line.Close(context);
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

    public override ScreenState LeavePage(ScreenContext context)
    {
        var stored = this.Edited.Stored(context.Tree);
        return (stored.Created is { } item ? this.WithCreated(item) : this) with { Edited = stored.Line };
    }

    public override ScreenState ReturnToPage(KeyboardReturn keyboard, ScreenContext context) => keyboard switch
    {
        KeyboardReturn.Closed => this.End(context),
        KeyboardReturn.Usable => this,
    };

    public override ScreenState Indent(ScreenContext context) => this.Move(OutlineCommands.Indented, context);

    public override ScreenState Outdent(ScreenContext context) => this.Move(OutlineCommands.Outdented, context);

    public override ScreenState MoveUp(ScreenContext context) => this.Reorder(OutlineCommands.MovedUp, context);

    public override ScreenState MoveDown(ScreenContext context) => this.Reorder(OutlineCommands.MovedDown, context);

    public abstract ScreenState Close(ScreenContext context);

    protected abstract Browsing BrowsingAfter();

    protected abstract LineState WithCreated(ItemId created);

    protected abstract ScreenState EndEmptyNewLine(ScreenContext context);

    protected abstract ScreenState Reorder(Place.Move move, ScreenContext context);

    protected abstract Place? Within(Tree tree, Place place);

    protected virtual Browsing Finish(ScreenContext context) => this.BrowsingAfter();

    protected ScreenState Move(Place.Move move, ScreenContext context)
    {
        return this.PlaceAfter(move, context) is { } place ? this.MovedTo(place, context) : this;
    }

    private (LineState Line, ItemId? Saved) Save(ScreenContext context)
    {
        var created = this.Edited.CreatedItem;
        var saved = this.Edited.Save(context.Tree);
        return (created is { } item ? this.WithCreated(item) : this, saved);
    }

    private LineState MovedTo(Place place, ScreenContext context)
    {
        context.Navigator.Reveal(place);
        return this with { Edited = this.Edited.MovedTo(place, context.Tree) };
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
        return move(tree, this.Edited.PlaceIn(tree), this.Edited.Item) is { } place ? this.Within(tree, place) : null;
    }
}
