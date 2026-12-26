using AppStore.Shared.Features.Import;
using AppStore.Shared.Features.Outline;
using AppStore.Shared.Parts.Interaction;
using AppStore.Shared.Parts.Message;
using AppStore.Shared.Parts.Sheets;
using AppStore.Shared.Parts.Writing;
using AppStore.Shared.States;
using AppStore.Shared.Tree;

namespace AppStore.Shared.Display;

public sealed record RowView(ItemId Item, string Title, int Depth, bool Ticked, bool Focused, bool Writing, bool HasKeyboard);

public sealed record PaneView(PaneId Pane, IReadOnlyList<RowView> Rows, bool OffersArchive);

public sealed record CommandView(string Name, string Text, bool Available);

public sealed record ImportView(string Text, bool OffersCancel);

public sealed record BoardView(PaneView Left, PaneView Right, string? Message, SheetId? Sheet, ImportView? Import, int AskedCount);

/// The whole board of the own-store version: knows every feature and part, so only a composition root uses it.
public static class Displays
{
    public static string? Message(MessageState message) => message.Archived.Count switch
    {
        0 => null,
        1 => "Archived 1 thought",
        var count => $"Archived {count} thoughts",
    };

    public static BoardView Board(Tree.Tree tree, PaneState left, PaneState right, WritingState writing, MessageState message, ScreenState screen, ImportState import, KeyboardState? keyboard = null)
    {
        var sheet = SheetsDisplay.OpenSheet(screen, writing, tree);
        return new(
            OutlineDisplay.Rows(PaneId.Left, tree, left, writing, keyboard is not null && KeyboardDisplay.KeyboardIn(PaneId.Left, keyboard.Pane, sheet)),
            OutlineDisplay.Rows(PaneId.Right, tree, right, writing, keyboard is not null && KeyboardDisplay.KeyboardIn(PaneId.Right, keyboard.Pane, sheet)),
            Message(message),
            sheet,
            ImportDisplay.Progress(import),
            (import as AskingUser)?.Count ?? 0);
    }
}
