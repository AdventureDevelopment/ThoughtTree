using AppStore.Shared.Display;
using AppStore.Shared.Parts.Interaction;
using AppStore.Shared.Parts.Writing;
using AppStore.Shared.States;

namespace AppStore.Shared.Features.Outline;

/// Display alone may read what a cross-cutting part holds: the tick, the focus and the draft of the title.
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
