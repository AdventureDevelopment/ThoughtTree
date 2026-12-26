using System.Collections.Immutable;
using AppStore.Shared.States;
using AppStore.Shared.Tree;

namespace AppStore.Shared.Parts.Interaction;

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

public static class KeyboardDisplay
{
    /// While a sheet is open it has the keyboard; the place below it stays remembered, so closing needs no "go back".
    public static bool KeyboardIn(PaneId pane, PaneId keyboard, SheetId? openSheet) => openSheet is null && keyboard == pane;
}

/// Interaction, per screen: the pane the keyboard is in. Which row, that pane's focus says; a sheet on top is worked out.
public sealed record KeyboardState(PaneId Pane)
{
    public static readonly KeyboardState Start = new(PaneId.Left);
}
