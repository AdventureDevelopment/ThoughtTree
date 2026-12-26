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

/// The third contribution: what a row looks like. Asked when the row is drawn.
public interface IDecorator
{
    IEnumerable<Decoration> For(PaneId pane, Item item);
}

/// "New for these items": rows already drawn ask again. Without rows it means all of the pane.
public sealed record LooksChanged(PaneId Pane, IReadOnlyCollection<RowKey>? Rows) : IEvent;
