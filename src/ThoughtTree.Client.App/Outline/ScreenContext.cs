using Fluxor;
using ThoughtTree.Client.App.Diagnostics;
using ThoughtTree.Client.App.Export;
using ThoughtTree.Client.App.Focus;
using ThoughtTree.Client.App.Import;
using ThoughtTree.Domain.Export;
using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Client.App.Outline;

internal sealed class ScreenContext
{
    private ArrivedFile? waitingFile;

    public ScreenContext(TreeInMemory tree, Navigator navigator, FocusTrail focus, FeatureLog log, IState<PastExports> exports)
    {
        this.Tree = tree;
        this.Navigator = navigator;
        this.Focus = focus;
        this.Log = log;
        this.Exports = exports;
    }

    public TreeInMemory Tree { get; }

    public Navigator Navigator { get; }

    public FocusTrail Focus { get; }

    public FeatureLog Log { get; }

    public IState<PastExports> Exports { get; }

    public ScreenState State { get; private set; } = Browsing.With(null);

    public ScreenMessage? Message { get; private set; }

    public ImportRun? Import { get; private set; }

    public ItemId? Root => this.Focus.Current?.Item;

    public bool IsOnFocusPage() => this.Root is not null;

    public void Show(ScreenMessage? message)
    {
        this.Message = message;
        if (message is not null)
        {
            this.Log.Tell(MessageLines.Of(message));
        }
    }

    public void Enter(ScreenState next)
    {
        this.State = next;
        this.LetTheWaitingFileIn();
    }

    public void CloseSheet()
    {
        this.Show(null);
        this.Enter(this.State.CloseSheet(this));
    }

    public TitleText PlainTitleOf(ItemId item) => TitleText.PlainFrom(this.Tree.Tree.Get(item).Title);

    public bool IsAddingItems() => this.Import?.AddsItems() ?? false;

    public void Begin(ImportRun run)
    {
        this.Import?.Cancel();
        this.Import = run;
        this.waitingFile = null;
    }

    public void Keep(ArrivedFile file)
    {
        this.waitingFile = file;
        this.Import?.Enter(ImportPhase.Waiting);
        this.LetTheWaitingFileIn();
    }

    public void CancelImport()
    {
        this.Import?.Cancel();
        if (!this.IsAddingItems())
        {
            this.EndImport();
        }
    }

    public void EndRequest()
    {
        if (!this.IsAddingItems())
        {
            this.CancelImport();
        }
    }

    public void EndImport()
    {
        this.Import = null;
        this.waitingFile = null;
    }

    private void LetTheWaitingFileIn()
    {
        if (this.waitingFile is { } file && this.State.TakesASheet())
        {
            this.EndImport();
            this.State = this.State.Open(file);
        }
    }
}
