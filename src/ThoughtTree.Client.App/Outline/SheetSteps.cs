using ThoughtTree.Client.App.Diagnostics;
using ThoughtTree.Client.App.Framework.Contracts;
using ThoughtTree.Domain.Graph;

namespace ThoughtTree.Client.App.Outline;

internal sealed class SheetSteps
{
    private readonly ScreenContext context;

    public SheetSteps(ScreenContext context) => this.context = context;

    public FeatureLog Log => this.context.Log;

    public TreeInMemory Tree => this.context.Tree;

    public void Open(Func<ItemId, ISheetOpened> open)
    {
        this.context.Show(null);
        var ended = this.context.State.End(this.context);
        this.context.Enter(ended.Selected is { } item ? new NamedSheetOpen(item, open(item)) : ended);
    }

    public void Close() => this.context.CloseSheet();

    public void TakeTheMessageAway() => this.context.Show(null);

    public void Show(ScreenMessage message) => this.context.Show(message);
}
