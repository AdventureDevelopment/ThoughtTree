using LineSpike.Domain;

namespace LineSpike.App.General;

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

/// Over: the line written in before goes on when the new one ends.
public enum Opening
{
    Instead,
    Over,
}

public enum Moving
{
    Free,
    Fixed,
}

/// All in which the places one can write in differ. Top: the item the line cannot be moved out of.
public sealed record LineRules(EnterMeans Enter, EscapeMeans Escape, Moving Moving, ItemId? Top);

public abstract record LineKey;

public sealed record Typed(string Text) : LineKey;

public sealed record Backspace : LineKey;

public sealed record Enter : LineKey;

public sealed record Escape : LineKey;

/// The keyboard went somewhere else.
public sealed record Leave : LineKey;

/// Save, and go on writing: the page is hidden, or something opens over the line.
public sealed record SaveAndGoOn : LineKey;

/// Pressed in the field of this item; a field that is no longer written in still reports that it was left.
public sealed record LineKeyPressed(ItemId Item, LineKey Key) : IEvent;

/// No line: writing has ended.
public sealed record Step(Line? Line, IReadOnlyList<TreeEvent> Events);

/// The line being written: its text, its place and the moves made while writing. New: where an item goes that the tree does not have yet.
/// Before: where the item stood before it was moved from here.
public sealed record Line(ItemId Item, string Text, string Original, Position? New, Position? Before, LineRules Rules)
{
    public static Line Renaming(Item item, LineRules rules) => new(item.Id, item.Title, item.Title, null, null, rules);

    public static Line NewAt(ItemId item, Position at, LineRules rules) => new(item, "", "", at, null, rules);

    public Gap Gap(Tree tree) => new(this.Item, this.PlaceIn(tree));

    public Step After(LineKey key, Tree tree, INames names) => key switch
    {
        Typed { Text: " " } when this.Text == "" && this.Nested(tree) is { } place => this.MovedTo(place, tree),
        Typed typed => new Step(this with { Text = typed.Text }, []),
        Backspace when this.Text != "" => new Step(this, []),
        Backspace when this.MovedOut(tree) is { } place => this.MovedTo(place, tree),
        Backspace => new Step(this.New is null ? this : null, []),
        Enter when this.Rules.Enter is EnterMeans.NextLine && !this.IsEmptyNew => new Step(this.Next(tree, names), this.Finished()),
        Escape when this.Rules.Escape is EscapeMeans.Forget => new Step(null, this.Before is { } before ? [new Moved(this.Item, before)] : []),
        Enter or Escape or Leave => new Step(null, this.Finished()),
        SaveAndGoOn when this.IsEmptyNew => new Step(this, []),
        SaveAndGoOn => new Step(this with { Original = this.Text, New = null, Before = null }, this.Finished()),
        _ => throw new ArgumentOutOfRangeException(nameof(key)),
    };

    private bool IsEmptyNew => this.New is not null && string.IsNullOrWhiteSpace(this.Text);

    private Position PlaceIn(Tree tree) => this.New ?? tree.PositionOf(this.Item);

    private Position? Nested(Tree tree) => this.Rules.Moving is Moving.Free ? tree.Nested(this.PlaceIn(tree)) : null;

    private Position? MovedOut(Tree tree) => this.Rules.Moving is Moving.Free ? tree.MovedOut(this.PlaceIn(tree), this.Rules.Top) : null;

    private Step MovedTo(Position place, Tree tree) => this.New is not null
        ? new Step(this with { New = place }, [])
        : new Step(this with { Before = this.Before ?? tree.PositionOf(this.Item) }, [new Moved(this.Item, place)]);

    private Line? Next(Tree tree, INames names) =>
        NewAt(names.Next(), new Position(this.PlaceIn(tree).Parent, this.Item), this.Rules);

    private IReadOnlyList<TreeEvent> Finished() => this.New switch
    {
        { } when this.IsEmptyNew => [],
        { } place => [new Created(this.Item, this.Text.Trim(), place)],
        null when this.Text != this.Original => [new Renamed(this.Item, this.Text.Trim())],
        null => [],
    };
}
