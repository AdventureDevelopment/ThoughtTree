using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Client.App.Outline;

internal sealed class LineEditor
{
    private readonly TreeInMemory tree;
    private readonly Action<Place> reveal;
    private readonly ILineScope outline;
    private ILineScope scope;
    private FieldExit nextFieldExit = FieldExit.EndsEditing;

    public LineEditor(TreeInMemory tree, ILineScope outline, Action<Place> reveal)
    {
        this.tree = tree;
        this.outline = outline;
        this.scope = outline;
        this.reveal = reveal;
    }

    public EditedLine? Line { get; private set; }

    public void Open(ItemId item)
    {
        var title = TitleText.From(this.tree.Tree.Get(item).Title);
        this.Start(new ExistingLine(item, title, title, []), this.outline);
    }

    public void StartNew(Place place) => this.StartNew(place, this.outline);

    public void StartNew(Place place, ILineScope scope) => this.Start(new NewLine(this.tree.NewItemId(), place, TitleText.Empty), scope);

    public bool IsEdited(NodeKey node) => this.Line is { } line && line.Key == node;

    public ItemId ItemOf(NodeKey node) => this.Line is { } line && line.Key == node ? line.Item : node.ToItem();

    public void Type(TitleText draft)
    {
        if (this.Line is not { } line)
        {
            return;
        }

        var typed = TypedTitle.Of(draft);
        switch (typed.Entry)
        {
            case TitleEntry.Confirmed:
                this.Line = line with { Draft = typed.Text };
                this.Enter();
                break;
            case TitleEntry.Typing:
                this.TypeInto(line, draft);
                break;
        }
    }

    public void Backspace()
    {
        if (this.Line is not { } line || !line.Draft.IsEmpty())
        {
            return;
        }

        if (this.PlaceAfter(line, OutlineCommands.Outdented) is not null)
        {
            this.Outdent();
        }
        else if (line is NewLine && this.scope.ClosesEmptyLine())
        {
            this.Line = null;
        }
    }

    public void Enter()
    {
        if (this.Save() is { } saved)
        {
            this.StartNew(OutlineCommands.Below(this.tree.Tree, saved), this.scope);
        }
    }

    public void TabFromTitleField() => this.nextFieldExit = FieldExit.KeepsEditing;

    public void ShiftTabFromTitleField() => this.nextFieldExit = FieldExit.EndsEditing;

    public void Leave(NodeKey node)
    {
        var exit = this.nextFieldExit;
        this.nextFieldExit = FieldExit.EndsEditing;
        var endsEditing = exit switch
        {
            FieldExit.EndsEditing => this.IsEdited(node),
            FieldExit.KeepsEditing => false,
        };
        if (endsEditing)
        {
            this.Save();
        }
    }

    public void Cancel()
    {
        if (this.scope.KeepsTextOnCancel())
        {
            this.Save();
            return;
        }

        if (this.Line is ExistingLine { MadeMoves.IsEmpty: false } line)
        {
            this.tree.MoveBack(line.MadeMoves);
        }

        this.Line = null;
    }

    public void Indent() => this.Move(OutlineCommands.Indented);

    public void Outdent() => this.Move(OutlineCommands.Outdented);

    public void MoveUp() => this.Reorder(OutlineCommands.MovedUp);

    public void MoveDown() => this.Reorder(OutlineCommands.MovedDown);

    public ItemId? Save()
    {
        var line = this.Line;
        this.Line = null;
        switch (line)
        {
            case NewLine newLine when !newLine.Draft.IsEmpty():
                this.tree.Create(newLine.Item, newLine.Place, newLine.Draft.ToTitle(), Note.Empty);
                this.scope.Keep(newLine.Item);
                return newLine.Item;
            case ExistingLine existing:
                if (existing.Draft != existing.Original)
                {
                    this.tree.Rename(existing.Item, existing.Draft.ToTitle());
                }

                return existing.Item;
            default:
                return null;
        }
    }

    private void Start(EditedLine line, ILineScope scope)
    {
        this.Line = line;
        this.scope = scope;
    }

    private void TypeInto(EditedLine line, TitleText draft)
    {
        var nests = line.Draft.IsEmpty() && draft == TitleText.Space && this.PlaceAfter(line, OutlineCommands.Indented) is not null;
        if (nests)
        {
            this.Indent();
        }
        else
        {
            this.Line = line with { Draft = draft };
        }
    }

    private void Reorder(Place.Move move)
    {
        if (this.scope.AllowsReordering())
        {
            this.Move(move);
        }
    }

    private void Move(Place.Move move)
    {
        if (this.Line is not { } line || this.PlaceAfter(line, move) is not { } place)
        {
            return;
        }

        this.reveal(place);
        switch (line)
        {
            case NewLine newLine:
                this.Line = newLine with { Place = place, Moves = line.Moves + 1 };
                break;
            case ExistingLine existing:
                var before = existing.PlaceIn(this.tree.Tree);
                this.Line = existing.After(new MadeMove(this.tree.Move(existing.Item, place), before));
                break;
        }
    }

    private Place? PlaceAfter(EditedLine line, Place.Move move) =>
        move(this.tree.Tree, line.PlaceIn(this.tree.Tree), line.Item) is { } place && this.scope.Allows(this.tree.Tree, place) ? place : null;
}
