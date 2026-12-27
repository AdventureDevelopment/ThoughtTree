using System.Collections.Immutable;
using Contributions.Domain;

namespace Contributions.App.General;

public enum Spot
{
    BeforeTitle,
    AfterTitle,
}

/// Looks of the whole row.
public enum RowLook
{
    Faded,
}

/// All the looks there are. The row draws them; a new one is a design decision.
public enum Look
{
    EmptyCircle,
    FullCircle,
    Star,
    Chip,
}

/// Who put a decoration there. The row passes it on with a tap and never reads it.
public readonly record struct DecoratorId(string Value);

public abstract record Decoration
{
    private protected Decoration()
    {
    }
}

/// Something at a spot beside the title. It can be tapped and has a name to read out.
public sealed record Mark(DecoratorId By, Spot Spot, Look Look, string Text, string Name) : Decoration;

/// A part of the title that stands out. A tap on it is a tap on the title.
public sealed record Highlight(int Start, int Length) : Decoration;

public sealed record WholeRow(RowLook Look) : Decoration;

public sealed record DecorationTapped(PaneId Pane, RowKey Row, DecoratorId By, string Text) : IEvent;

/// What one contributor makes of any item. Plain data like a view, equal when it means the same: so it can be seen to have changed, and nobody has to say so.
/// What it reads besides the item must be a part of it.
public abstract record Looks
{
    /// The items it treats differently from all others, if there are such. When only they change, only their rows are looked at.
    public ImmutableHashSet<ItemId> Marked { get; init; } = [];

    public bool DiffersOnlyInTheMarked(Looks other) => this with { Marked = [] } == other with { Marked = [] };

    public abstract IEnumerable<Decoration> Of(Item item);
}

/// The third contribution: what items look like in a pane.
public interface IDecorator
{
    Looks? In(PaneId pane);
}

/// A row says which item it is and is told what it looks like: at once, and again whenever that has changed. At most one part does this.
public interface IDecorations
{
    ISignedUp SignUp(PaneId pane, RowKey row, Action<IReadOnlyList<Decoration>> told);
}

/// Signed up until disposed.
public interface ISignedUp : IDisposable
{
    void Tap(Mark mark);
}
