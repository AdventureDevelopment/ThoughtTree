using System.Collections.Immutable;
using AppStore.Shared.Parts.Writing;
using AppStore.Shared.States;

namespace AppStore.Shared.Parts.Sheets;

public static class SheetsDisplay
{
    /// A waiting sheet opens as soon as nobody writes: worked out, so no slice has to open it.
    public static SheetId? OpenSheet(ScreenState screen, WritingState writing, Tree.Tree tree) =>
        screen.Sheets.IsEmpty || WritingDisplay.IsWriting(writing, tree) ? null : screen.Sheets[0];
}

/// Interaction, the part that exists once per screen: the sheets that wait for their turn, the first one next.
public sealed record ScreenState(ImmutableList<SheetId> Sheets)
{
    public static readonly ScreenState Start = new([]);
}
