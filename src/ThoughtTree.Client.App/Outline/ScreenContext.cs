using ThoughtTree.Client.App.Focus;
using ThoughtTree.Domain.Outline;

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

    public ScreenMessage? Message { get; private set; }

    public ItemId? Root => this.Focus.Current?.Item;

    public bool IsOnFocusPage() => this.Root is not null;

    public void Show(ScreenMessage? message) => this.Message = message;
}
