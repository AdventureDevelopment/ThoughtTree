using ThoughtTree.Client.App.Capture;
using ThoughtTree.Client.App.Export;
using ThoughtTree.Domain.Export;

namespace ThoughtTree.Client.App.Specs.Support;

public sealed partial class Device
{
    private readonly FakeReadableFiles files = new();
    private ExportDisplay? exportDisplay;

    public ExportSheet? ExportSheet => (this.exportDisplay ??= new ExportDisplay(this.screen)).SheetOf(this.features.StateOf<ChosenExport>().Value);

    public IReadOnlyList<string> SavedFiles => this.files.Names;

    public string SavedText => this.files.Contents.Single();

    public Device OpenExport(string title)
    {
        this.SelectItem(title).OpenItemMenu();
        return this.OpenExportOfTheSelection();
    }

    public Device OpenExportOfTheSelection() => this.Do(this.NewExport().Open);

    public Device LinkInTheNoteOf(string title, string linked)
    {
        var target = this.NodeTitled(linked).Key;
        return this.Focus(title).TypeInNote($"See [](item:{target}).").GoBack();
    }

    public Device ChooseFormat(FormatChoice format) => this.Do(() => this.NewExport().Choose(format));

    public Device TickTheWarning() => this.Do(this.NewExport().Tick);

    public Device AskWhatThisMeans() => this.Do(this.NewExport().Explain);

    public Device CloseTheSheet() => this.Do(this.screen.CloseSheet);

    public Device GoForwardToTheExportSheet() => this.ArriveAt(HistoryEntry.PageSheet);

    public async Task ExportAsync() => await this.NewExport().ExportAsync();

    public async Task ExportAsync(string title)
    {
        this.OpenExport(title);
        if (this.ExportSheet is { Warning: ExportWarning.FullUnread })
        {
            this.TickTheWarning();
        }

        await this.ExportAsync();
    }

    public Device RefuseToSave() => this.Do(this.files.Refuse);

    public Device HoldTheNextSave() => this.Do(this.files.HoldTheNext);

    public Device FinishTheHeldSave() => this.Do(this.files.FinishTheHeld);

    private BranchFiles NewExport() => new(this.screen, this.features.AppEvents, this.features.StateOf<ChosenExport>(), this.features.StateOf<PastExports>(), this.files);
}
