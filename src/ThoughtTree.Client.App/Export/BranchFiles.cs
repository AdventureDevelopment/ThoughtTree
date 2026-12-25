using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.App.Export;

public sealed class BranchFiles
{
    private readonly OutlineScreen screen;
    private readonly IReadableFiles files;

    public BranchFiles(OutlineScreen screen, IReadableFiles files)
    {
        this.screen = screen;
        this.files = files;
    }

    public async Task ExportAsync()
    {
        this.screen.Log.Did();
        if (this.screen.ExportSteps.Confirm() is { } prepared)
        {
            this.screen.ExportSteps.Finish(prepared, await this.files.SaveAsync(prepared.File));
        }
    }
}
