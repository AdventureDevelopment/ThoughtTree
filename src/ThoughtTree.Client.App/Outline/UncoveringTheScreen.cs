using Fluxor;
using ThoughtTree.Client.App.General;

namespace ThoughtTree.Client.App.Outline;

internal sealed class UncoveringTheScreen : Listener<ISheetDone>
{
    private readonly ICoveredScreen screen;

    public UncoveringTheScreen(ICoveredScreen screen, ListenerErrors errors)
        : base(errors) => this.screen = screen;

    protected override void Hear(ISheetDone heard, IDispatcher appStore) => this.screen.TheSheetIsGone();
}
