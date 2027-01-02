using ThoughtTree.Client.App.Diagnostics;
using ThoughtTree.Client.App.Framework.Contracts;
using ThoughtTree.Domain.Graph;

namespace ThoughtTree.Client.App.Outline;

internal sealed class SheetSteps
{
    private readonly ScreenContext context;
    private readonly Action drawAgain;

    public SheetSteps(ScreenContext context, Action drawAgain)
    {
        this.context = context;
        this.drawAgain = drawAgain;
    }

    public FeatureLog Log => this.context.Log;

    public TreeInMemory Tree => this.context.Tree;

    public void Open(Func<ItemId, ISheetOpened> open)
    {
        this.context.Show(null);
        var ended = this.context.State.End(this.context);
        this.context.Enter(ended.Selected is { } item ? new NamedSheetOpen(item, open(item)) : ended);
    }

    public void Close()
    {
        this.context.CloseSheet();
        this.drawAgain();
    }

    public void TakeTheMessageAway()
    {
        this.context.Show(null);
        this.drawAgain();
    }

    public void Show(ScreenMessage message)
    {
        this.context.Show(message);
        this.drawAgain();
    }
}
