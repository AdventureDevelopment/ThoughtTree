using AppStore.Shared.Parts.Interaction;
using AppStore.Shared.Parts.Writing;
using AppStore.Shared.States;

namespace AppStore.Shared.Display;

/// The rows of the own-store version, with tick, focus and draft in one.
public static class OutlineDisplay
{
    public static PaneView Rows(PaneId id, Tree.Tree tree, PaneState pane, WritingState writing, bool keyboardHere = false)
    {
        var rows = new List<RowView>();
        foreach (var (item, depth) in tree.Outline())
        {
            var draft = writing.Draft is { } open && open.Pane == id && open.Item == item.Id ? open : null;
            rows.Add(new RowView(item.Id, draft?.Text ?? item.Title, depth, pane.Ticked.Contains(item.Id), pane.Focused == item.Id, draft is not null, keyboardHere && pane.Focused == item.Id));
        }

        return new PaneView(id, rows, !pane.Ticked.IsEmpty);
    }
}
