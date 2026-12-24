using ThoughtTree.Client.App.Focus;
using ThoughtTree.Client.App.Import;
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

    public ImportRun? Import { get; private set; }

    public ArrivedFile? WaitingFile { get; private set; }

    public ItemId? Root => this.Focus.Current?.Item;

    public bool IsOnFocusPage() => this.Root is not null;

    public void Show(ScreenMessage? message) => this.Message = message;

    public IReadOnlyList<ItemMenuEntry> ImportEntries() => this.Import?.AddsItems() ?? false ? [] : [ItemMenuEntry.Import];

    public void Begin(ImportRun run)
    {
        this.Import?.Cancel();
        this.Import = run;
        this.WaitingFile = null;
    }

    public void Keep(ArrivedFile file)
    {
        this.WaitingFile = file;
        this.Import?.Enter(ImportPhase.Waiting);
    }

    public void EndRequest()
    {
        if (this.Import is { } run && !run.AddsItems())
        {
            run.Cancel();
            this.EndImport();
        }
    }

    public void EndImport()
    {
        this.Import = null;
        this.WaitingFile = null;
    }
}
