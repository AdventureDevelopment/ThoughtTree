using AppStore.Shared.States;
using AppStore.Shared.Tree;

namespace AppStore.Shared.Display;

public sealed record RowView(ItemId Item, string Title, int Depth, bool Ticked, bool Focused, bool Writing, bool HasKeyboard);

public sealed record PaneView(PaneId Pane, IReadOnlyList<RowView> Rows, bool OffersArchive);

public sealed record ImportView(string Text, bool OffersCancel);

public sealed record BoardView(PaneView Left, PaneView Right, string? Message, SheetId? Sheet, ImportView? Import, int AskedCount);

/// Worked out from the state on every change; remembers nothing.
public static class Displays
{
    public static PaneView Pane(PaneId id, Tree.Tree tree, PaneState pane, WritingState writing, bool keyboardHere = false)
    {
        var rows = new List<RowView>();
        foreach (var (item, depth) in tree.Outline())
        {
            var draft = writing.Draft is { } open && open.Pane == id && open.Item == item.Id ? open : null;
            rows.Add(new RowView(item.Id, draft?.Text ?? item.Title, depth, pane.Ticked.Contains(item.Id), pane.Focused == item.Id, draft is not null, keyboardHere && pane.Focused == item.Id));
        }

        return new PaneView(id, rows, !pane.Ticked.IsEmpty);
    }

    public static string? Message(MessageState message) => message.Archived.Count switch
    {
        0 => null,
        1 => "Archived 1 thought",
        var count => $"Archived {count} thoughts",
    };

    public static bool IsWriting(WritingState writing, Tree.Tree tree) =>
        writing.Draft is { } draft && tree.Shows(draft.Item);

    /// A waiting sheet opens as soon as nobody writes: worked out, so no slice has to open it.
    public static SheetId? OpenSheet(ScreenState screen, WritingState writing, Tree.Tree tree) =>
        screen.Sheets.IsEmpty || IsWriting(writing, tree) ? null : screen.Sheets[0];

    public static ImportView? Import(ImportState import) => import switch
    {
        ReadingFile => new ImportView("Reading the file", true),
        Preparing step => new ImportView($"Preparing {step.Prepared.Count:N0} of {step.Count:N0}", true),
        HangingIn => new ImportView("Adding to the tree", false),
        _ => null,
    };

    /// While a sheet is open it has the keyboard; the place below it stays remembered, so closing needs no "go back".
    public static bool KeyboardIn(PaneId pane, KeyboardState keyboard, SheetId? openSheet) => openSheet is null && keyboard.Pane == pane;

    public static BoardView Board(Tree.Tree tree, PaneState left, PaneState right, WritingState writing, MessageState message, ScreenState screen, ImportState import, KeyboardState? keyboard = null)
    {
        var sheet = OpenSheet(screen, writing, tree);
        return new(
            Pane(PaneId.Left, tree, left, writing, keyboard is not null && KeyboardIn(PaneId.Left, keyboard, sheet)),
            Pane(PaneId.Right, tree, right, writing, keyboard is not null && KeyboardIn(PaneId.Right, keyboard, sheet)),
            Message(message),
            sheet,
            Import(import),
            (import as AskingUser)?.Count ?? 0);
    }
}
