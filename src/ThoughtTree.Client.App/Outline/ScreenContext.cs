using Fluxor;
using ThoughtTree.Client.App.Diagnostics;
using ThoughtTree.Client.App.Focus;
using ThoughtTree.Client.App.Formatting;
using ThoughtTree.Client.App.General;
using ThoughtTree.Client.App.Import;
using ThoughtTree.Client.App.Markdown;
using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Client.App.Outline;

internal sealed class ScreenContext
{
    private readonly IDispatcher appStore;
    private readonly ISheetOverThePage sheet;
    private KeptState kept = Browsing.With(null);
    private ArrivedFile? waitingFile;

    public ScreenContext(TreeInMemory tree, Navigator navigator, FocusTrail focus, FeatureLog log, IDispatcher appStore, ISheetOverThePage sheet, IItemCommands commands)
    {
        this.Tree = tree;
        this.Navigator = navigator;
        this.Focus = focus;
        this.Log = log;
        this.appStore = appStore;
        this.sheet = sheet;
        this.Commands = commands;
    }

    public TreeInMemory Tree { get; }

    public Navigator Navigator { get; }

    public FocusTrail Focus { get; }

    public FeatureLog Log { get; }

    public IItemCommands Commands { get; }

    public ScreenState State => this.sheet.IsOpen() ? new Covered(this.kept, this.sheet) : this.kept;

    public ImportRun? Import { get; private set; }

    public ItemId? Root => this.Focus.Current?.Item;

    public bool IsOnFocusPage() => this.Root is not null;

    public void Show(ScreenMessage message) => this.appStore.Dispatch(new WorkEnded(message));

    public void Give(IUserCommand command) => this.appStore.Dispatch(command);

    public void TellThatTheUserActed() => this.appStore.Dispatch(new UserActed());

    public void Enter(ScreenState next)
    {
        this.kept = next.Kept;
        this.LetTheWaitingFileIn();
    }

    public void EndWhatIsBeneath() => this.Enter(this.kept.End(this));

    public void CloseSheet()
    {
        this.TellThatTheUserActed();
        this.Enter(this.State.CloseSheet(this));
    }

    public TitleText PlainTitleOf(ItemId item) => PlainTitles.Of(this.Tree.Tree.Get(item).Title);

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

    public void LetTheWaitingFileIn()
    {
        if (this.waitingFile is { } file && this.State.TakesASheet())
        {
            this.EndImport();
            this.kept = this.State.Open(file).Kept;
        }
    }
}
