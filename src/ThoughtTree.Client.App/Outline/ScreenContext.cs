using ThoughtTree.Client.App.Capture;
using ThoughtTree.Client.App.Focus;

namespace ThoughtTree.Client.App.Outline;

internal sealed class ScreenContext
{
    public ScreenContext(TreeInMemory tree, Navigator navigator, FocusTrail focus)
    {
        this.Tree = tree;
        this.Navigator = navigator;
        this.Focus = focus;
    }

    public TreeInMemory Tree { get; }

    public Navigator Navigator { get; }

    public FocusTrail Focus { get; }

    public CaptureMessage? Message { get; private set; }

    public void Show(CaptureMessage? message) => this.Message = message;
}
