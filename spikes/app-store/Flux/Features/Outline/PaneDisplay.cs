using AppStore.Flux.General;
using AppStore.Flux.Parts.Interaction;
using AppStore.Shared.Display;
using AppStore.Shared.Features.Outline;
using AppStore.Shared.Parts.Interaction;
using AppStore.Shared.Parts.Sheets;
using AppStore.Shared.Parts.Writing;
using AppStore.Shared.States;

namespace AppStore.Flux.Features.Outline;

public static class PaneDisplay
{
    public static PaneView Of(PaneId pane, TreeState tree, PanesState panes, WritingState writing, ScreenState screen)
    {
        var sheet = SheetsDisplay.OpenSheet(screen, writing, tree.Tree);
        return OutlineDisplay.Rows(pane, tree.Tree, panes.Of(pane), writing, KeyboardDisplay.KeyboardIn(pane, panes.Keyboard, sheet));
    }
}
