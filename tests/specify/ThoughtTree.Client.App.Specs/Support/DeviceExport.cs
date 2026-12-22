using ThoughtTree.Client.App.Capture;
using ThoughtTree.Client.App.Export;

namespace ThoughtTree.Client.App.Specs.Support;

public sealed partial class Device
{
    private readonly FakeReadableFiles files = new();

    public ExportSheet? ExportSheet => this.screen.ExportSheet;

    public IReadOnlyList<string> SavedFiles => this.files.Names;

    public string SavedText => this.files.Contents.Single();

    public Device OpenExport(string title)
    {
        this.SelectItem(title).OpenItemMenu();
        return this.Do(this.screen.OpenExport);
    }

    public Device OpenExportOfTheSelection() => this.Do(this.screen.OpenExport);

    public Device LinkInTheNoteOf(string title, string linked)
    {
        var target = this.NodeTitled(linked).Key;
        return this.Focus(title).TypeInNote($"See [](item:{target}).").GoBack();
    }

    public Device ChooseFormat(FormatChoice format) => this.Do(() => this.screen.Show(this.OpenExportSheet().Choose(format)));

    public Device TickTheWarning() => this.Do(() => this.screen.Show(this.OpenExportSheet().Tick()));

    public Device AskWhatThisMeans() => this.Do(() => this.screen.Show(this.OpenExportSheet().Explain()));

    public Device CloseTheSheet() => this.Do(this.screen.CloseSheet);

    public Device GoForwardToTheExportSheet() => this.ArriveAt(HistoryEntry.ExportSheet);

    public async Task ExportAsync() => await new BranchFiles(this.screen, this.files).ExportAsync();

    public async Task ExportAsync(string title)
    {
        this.OpenExport(title);
        if (this.OpenExportSheet().Warning == ExportWarning.FullUnread)
        {
            this.TickTheWarning();
        }

        await this.ExportAsync();
    }

    public Device RefuseToSave() => this.Do(this.files.Refuse);

    public Device HoldTheNextSave() => this.Do(this.files.HoldTheNext);

    public Device FinishTheHeldSave() => this.Do(this.files.FinishTheHeld);

    private ExportSheet OpenExportSheet() => this.screen.ExportSheet ?? throw new InvalidOperationException("The export sheet is not open.");
}
