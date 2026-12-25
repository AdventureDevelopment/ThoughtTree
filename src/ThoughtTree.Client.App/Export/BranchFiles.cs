using ThoughtTree.Client.App.Diagnostics;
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

    public void Choose(FormatChoice format) => this.Change(ExportLines.ChooseFormat, sheet => sheet.Choose(format));

    public void Tick() => this.Change(ExportLines.ConfirmWarning, sheet => sheet.Tick());

    public void Explain() => this.Change(ExportLines.ExplainWarning, sheet => sheet.Explain());

    public async Task ExportAsync()
    {
        this.screen.Log.Did(ExportLines.Save);
        if (this.screen.ExportSteps.Confirm() is { } prepared)
        {
            this.screen.ExportSteps.Finish(prepared, await this.files.SaveAsync(prepared.File));
        }
    }

    private void Change(LogLine action, Func<ExportSheet, ExportSheet> change)
    {
        this.screen.Log.Did(action);
        if (this.screen.ExportSheet is { } sheet)
        {
            this.screen.Show(change(sheet));
        }
    }
}
