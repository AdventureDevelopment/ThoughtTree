using System.Collections.Immutable;
using AppStore.Shared.Tree;

namespace AppStore.Shared.States;

public enum PaneId
{
    Left,
    Right,
}

/// Interaction, the part that exists once per pane.
public sealed record PaneState(ItemId? Focused, ImmutableHashSet<ItemId> Ticked)
{
    public static readonly PaneState Start = new(null, []);

    public PaneState Toggle(ItemId item) =>
        this with { Ticked = this.Ticked.Contains(item) ? this.Ticked.Remove(item) : this.Ticked.Add(item) };

    /// The one rule for an item that is gone, used for an event and for "rehydrate" alike.
    public PaneState Fitting(Tree.Tree tree)
    {
        var focused = this.Focused is { } item && tree.Shows(item) ? this.Focused : null;
        var gone = this.Ticked.Where(ticked => !tree.Shows(ticked)).ToList();
        return focused == this.Focused && gone.Count == 0
            ? this
            : new PaneState(focused, this.Ticked.Except(gone));
    }
}

/// A name a feature gives its sheet. The interaction passes it on and never reads it.
public readonly record struct SheetId(string Value);

/// Interaction, the part that exists once per screen: the sheets that wait for their turn, the first one next.
public sealed record ScreenState(ImmutableList<SheetId> Sheets)
{
    public static readonly ScreenState Start = new([]);
}

/// Interaction, per screen: the pane the keyboard is in. Which row, that pane's focus says; a sheet on top is worked out.
public sealed record KeyboardState(PaneId Pane)
{
    public static readonly KeyboardState Start = new(PaneId.Left);
}

public sealed record Draft(PaneId Pane, ItemId Item, string Text);

public sealed record WritingState(Draft? Draft)
{
    public static readonly WritingState Start = new((Draft?)null);
}

public sealed record MessageState(ImmutableList<ItemId> Archived)
{
    public static readonly MessageState None = new([]);
}

/// The step the import is at. The saga reads it, the display shows it.
public abstract record ImportState
{
    public static readonly ImportState Idle = new NoImport();
}

public sealed record NoImport : ImportState;

public sealed record ReadingFile(ActionId Run) : ImportState;

public sealed record AskingUser(ActionId Run, int Count) : ImportState;

public sealed record Preparing(ActionId Run, int Count, int TreeVersion, ImmutableList<Created> Prepared) : ImportState;

public sealed record HangingIn(ActionId Run, int Count, int TreeVersion, ImmutableList<Created> Prepared) : ImportState;
