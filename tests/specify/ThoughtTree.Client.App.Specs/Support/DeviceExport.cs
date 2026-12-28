using Fluxor;
using ThoughtTree.Client.App.Capture;
using ThoughtTree.Client.App.Export;
using ThoughtTree.Client.App.Parts.Sheets;
using ThoughtTree.Testing.Outline;

namespace ThoughtTree.Client.App.Specs.Support;

public sealed partial class Device
{
    private readonly FakeReadableFiles files = new();
    private readonly List<string> printedEvents = [];

    public ExportSheet? ExportSheet => this.app.Get<ExportDisplay>().Sheet;

    public IReadOnlyList<string> SavedFiles => this.files.Names;

    public string SavedText => this.files.Contents.Single();

    public IReadOnlyList<string> PrintedEvents => this.printedEvents;

    public Device PrintWhatHappens() =>
        this.Do(() => this.app.Get<IDispatcher>().ActionDispatched += (_, dispatched) => this.printedEvents.Add($"{dispatched.Action}"));

    public Device OpenExport(string title)
    {
        this.SelectItem(title).OpenItemMenu();
        return this.Do(() => ExportInTheItemMenu.Choose(this.screen));
    }

    public Device OpenExportOfTheSelection() => this.Do(() => ExportInTheItemMenu.Choose(this.screen));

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

    public Task ExportAsync()
    {
        this.Do(() => InPlace.Run(() => this.app.Give(new SaveExport())));
        return this.files.TakeTheStartedSave();
    }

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

    public Device FinishTheHeldSave() => this.Do(() => InPlace.Run(this.files.FinishTheHeld));
}
