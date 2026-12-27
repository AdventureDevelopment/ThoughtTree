using Contributions.App.General;
using Contributions.Domain;

namespace Contributions.App.Core.Writing;

public enum EnterMeans
{
    NextLine,
    End,
}

public enum EscapeMeans
{
    Forget,
    Keep,
}

public enum Moving
{
    Free,
    Fixed,
}

/// What Backspace does in an empty new line that cannot move out any further: D-3 in the outline, D-203 in Capture.
public enum BackspaceAtTheTop
{
    DropsTheLine,
    DoesNothing,
}

/// Over: the line written in before goes on when the new one ends.
public enum Opening
{
    Instead,
    Over,
}

/// All in which the places one can write in differ. Top: the item the line cannot be moved out of.
public sealed record LineRules(EnterMeans Enter, EscapeMeans Escape, Moving Moving, ItemId? Top, BackspaceAtTheTop Backspace);

public abstract record LineKey;

public sealed record Typed(string Text) : LineKey;

public sealed record Backspace : LineKey;

public sealed record Enter : LineKey;

public sealed record Escape : LineKey;

/// The keyboard went somewhere else.
public sealed record Leave : LineKey;

/// Save the text as it was typed, marks included, and go on writing: the page is hidden, or something opens over the line (D-94). That is no finishing.
public sealed record SaveAndGoOn : LineKey;

/// No line: writing has ended.
public sealed record Step(Line? Line, IReadOnlyList<TreeEvent> Events);

public sealed record LineWorld(Tree Tree, INames Names, IReadOnlyList<ITitleMark> Marks);

/// The line being written: its text, its place and the moves made while writing. Saved: the title as the tree has it from here. New: where an item goes that the tree does not have yet.
/// Before: where the item stood before it was moved from here. Opened: the title it began with, none for a new one; the tree may have the item since, saved in between.
public sealed record Line(ItemId Item, string Text, string Saved, Position? New, Position? Before, string? Opened, LineRules Rules)
{
    public static Line Renaming(Item item, LineRules rules) => new(item.Id, item.Title, item.Title, null, null, item.Title, rules);

    public static Line NewAt(ItemId item, Position at, LineRules rules) => new(item, "", "", at, null, null, rules);

    public LineBegan Began => this.Opened is null ? LineBegan.AsANewOne : LineBegan.WithATitle;

    public Position PlaceIn(Tree tree) => this.New is { } place ? tree.Settled(place) : tree.PositionOf(this.Item);

    public Step After(LineKey key, LineWorld world) => key switch
    {
        Typed { Text: " " } when this.Text == "" && this.Nested(world.Tree) is { } place => this.MovedTo(place, world),
        Typed typed => new Step(this with { Text = typed.Text }, []),
        Backspace when this.Text != "" => new Step(this, []),
        Backspace when this.MovedOut(world.Tree) is { } place => this.MovedTo(place, world),
        Backspace => new Step(this.New is not null && this.Rules.Backspace is BackspaceAtTheTop.DropsTheLine ? null : this, []),
        Enter when this.Rules.Enter is EnterMeans.NextLine && !this.IsEmptyNew => new Step(this.Next(world), this.Finished(world)),
        Escape when this.Rules.Escape is EscapeMeans.Forget => new Step(null, this.Before is { } before ? [new Moved(Action(world), this.Item, before)] : []),
        Enter or Escape or Leave => new Step(null, this.Finished(world)),
        SaveAndGoOn when this.IsEmptyNew => new Step(this, []),
        SaveAndGoOn => this.SavedAsTyped(world),
        _ => throw new ArgumentOutOfRangeException(nameof(key)),
    };

    private bool IsEmptyNew => this.New is not null && string.IsNullOrWhiteSpace(this.Text);

    private static ActionId Action(LineWorld world) => new(world.Names.Next());

    private Position? Nested(Tree tree) => this.Rules.Moving is Moving.Free ? tree.Nested(this.PlaceIn(tree)) : null;

    private Position? MovedOut(Tree tree) => this.Rules.Moving is Moving.Free ? tree.MovedOut(this.PlaceIn(tree), this.Rules.Top) : null;

    private Step MovedTo(Position place, LineWorld world) => this.New is not null
        ? new Step(this with { New = place }, [])
        : new Step(this with { Before = this.Before ?? world.Tree.PositionOf(this.Item) }, [new Moved(Action(world), this.Item, place)]);

    private Line Next(LineWorld world) => NewAt(new ItemId(world.Names.Next()), new Position(this.PlaceIn(world.Tree).Parent, this.Item), this.Rules);

    private Step SavedAsTyped(LineWorld world) =>
        new(this with { Saved = this.Title, New = null, Before = null }, this.New is not null || this.Text != this.Saved ? this.Written(this.Title, Action(world), world) : []);

    private string Title => this.Text.Trim();

    /// The same everywhere: an item the tree does not have is created, one it has is renamed if the text changed.
    private IReadOnlyList<TreeEvent> Written(string title, ActionId action, LineWorld world) =>
        this.New is not null ? [new Created(action, this.Item, title, this.PlaceIn(world.Tree))] : title != this.Saved ? [new Renamed(action, this.Item, title)] : [];

    /// Now each contributor takes out its own part, unless the title is the one the line began with. What becomes of it is decided on the tree that has the item, and all of it is one action.
    private IReadOnlyList<TreeEvent> Finished(LineWorld world)
    {
        if (this.IsEmptyNew || (this.Text == this.Opened && this.Text == this.Saved))
        {
            return [];
        }

        var (title, action) = (this.Title, Action(world));
        IReadOnlyList<ITitleMark> marks = title == this.Opened ? [] : world.Marks;
        var becomes = new List<ITreeCommand>();
        foreach (var mark in marks.OrderBy(mark => mark.Takes))
        {
            if (mark.Take(title, this.Began, this.Item) is { } taken)
            {
                title = taken.Title.Trim();
                becomes.Add(taken.Becomes);
            }
        }

        return becomes.Aggregate(this.Written(title, action, world), (events, next) => [.. events, .. next.Decide(world.Tree.With(events), action)]);
    }
}
