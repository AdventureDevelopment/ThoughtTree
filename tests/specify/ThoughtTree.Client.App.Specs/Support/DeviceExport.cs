using ThoughtTree.Client.App.Capture;
using ThoughtTree.Client.App.Export;
using ThoughtTree.Client.App.Parts.Sheets;

namespace ThoughtTree.Client.App.Specs.Support;

public sealed partial class Device
{
    private readonly FakeReadableFiles files = new();

    public ExportSheet? ExportSheet => this.app.Get<ExportDisplay>().Sheet;

    public IReadOnlyList<string> SavedFiles => this.files.Names;

    public string SavedText => this.files.Contents.Single();

    public Device OpenExport(string title)
    {
        this.SelectItem(title).OpenItemMenu();
        return this.Do(this.screen.StartExport);
    }

    public Device OpenExportOfTheSelection() => this.Do(this.screen.StartExport);

    public Device LinkInTheNoteOf(string title, string linked)
    {
        var target = this.NodeTitled(linked).Key;
        return this.Focus(title).TypeInNote($"See [](item:{target}).").GoBack();
    }

    public Device ChooseFormat(FormatChoice format) => this.Do(() => this.app.Give(new ChooseFormat(format)));

    public Device TickTheWarning() => this.Do(() => this.app.Give(new ConfirmWarning()));

    public Device AskWhatThisMeans() => this.Do(() => this.app.Give(new ExplainWarning()));

    public Device CloseTheSheet() => this.Do(() =>
    {
        if (this.ExportSheet is null)
        {
            this.screen.CloseSheet();
        }
        else
        {
            this.app.Give(new CloseSheet(ExportParts.Sheet));
        }
    });

    public Device GoForwardToTheExportSheet() => this.ArriveAt(HistoryEntry.PageSheet);

    public async Task ExportAsync() => await this.app.Get<BranchFiles>().ExportAsync();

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
}
