using Fluxor;
using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.App.Export;

public sealed class BranchFiles
{
    private readonly IState<ChosenExport> chosen;
    private readonly ExportDisplay display;
    private readonly TreeInMemory tree;
    private readonly OutlineScreen screen;
    private readonly IDispatcher appStore;
    private readonly IReadableFiles files;

    internal BranchFiles(IState<ChosenExport> chosen, ExportDisplay display, TreeInMemory tree, OutlineScreen screen, IDispatcher appStore, IReadableFiles files)
    {
        this.chosen = chosen;
        this.display = display;
        this.tree = tree;
        this.screen = screen;
        this.appStore = appStore;
        this.files = files;
    }

    public async Task ExportAsync()
    {
        this.screen.Log.Did(ExportLines.Save);
        if (this.Confirm() is { } prepared)
        {
            this.screen.Show(BranchExport.Finish(prepared, await this.files.SaveAsync(prepared.File), this.tree));
        }
    }

    private PreparedExport? Confirm()
    {
        if (this.chosen.Value.Choice is not { } choice || this.display.Sheet?.MayExport() is not true)
        {
            return null;
        }

        var prepared = BranchExport.Prepare(choice, this.tree);
        this.appStore.Dispatch(new ExportSheetDone());
        return prepared;
    }
}
