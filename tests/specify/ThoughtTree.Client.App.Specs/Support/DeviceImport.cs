using System.Text;
using ThoughtTree.Client.App.Capture;
using ThoughtTree.Client.App.Formatting;
using ThoughtTree.Client.App.Import;
using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.App.Specs.Support;

public sealed partial class Device
{
    private static readonly TimeSpan LongerThanASlice = TimeSpan.FromMilliseconds(60);

    private readonly FakeChosenFiles chosenFiles = new();
    private readonly FakeShownPicture picture = new();
    private Task running = Task.CompletedTask;

    public string? ImportSheet => this.screen.ImportSheet is { } sheet ? ImportSheetText.Of(sheet) : null;

    public ImportSheet OpenImportSheet => this.screen.ImportSheet ?? throw new InvalidOperationException("The import sheet is not open.");

    public ImportOffer ImportOffer => this.OpenImportSheet.Match(offer => offer, (offer, _) => offer, refusal => throw new InvalidOperationException($"The file was refused: {refusal.Reason}."));

    public ImportPhase? ImportPhase => this.screen.Import?.Phase;

    public string ImportProgress => $"{this.screen.Import?.Done.Value} of {this.screen.Import?.Total.Value}";

    public bool ShowsTheImportBand => this.screen.Import?.ShowsItself() ?? false;

    public static byte[] InWindows1252(string text) => CodePagesEncodingProvider.Instance.GetEncoding("windows-1252")!.GetBytes(text);

    public Task ChooseFileAsync(string target, string name, string content) => this.ChooseFileAsync(target, name, Encoding.UTF8.GetBytes(content));

    public Task ChooseFileAsync(string target, string name, byte[] content) => this.ChooseAsync(target, ChosenFile.Of(new ChosenFileName(name), content));

    public Task ChooseAsync(string target, ChosenFile file)
    {
        this.chosenFiles.Offer(file);
        this.SelectItem(target);
        return this.NewImport().ChooseAsync();
    }

    public async Task ImportFileAsync(string target, string name, string content)
    {
        await this.ChooseFileAsync(target, name, content);
        await this.ImportAsync();
    }

    public async Task ImportFileAndExpandAllAsync(string target, string name, string content)
    {
        await this.ImportFileAsync(target, name, content);
        this.ExpandAll();
    }

    public Task ImportAsync() => this.NewImport().ImportAsync();

    public Task ReadAgainAsync(TextEncoding encoding) => this.NewImport().ReadAgainAsync(encoding);

    public Device ChooseHeadings(HeadingChoice choice) => this.Do(() => this.screen.Show(this.OpenImportSheet.Choose(choice)));

    public Device UnfoldEncodings() => this.Do(() => this.screen.Show(this.OpenImportSheet.UnfoldEncodings()));

    public Device CancelImport() => this.Do(this.screen.CancelImport);

    public Device GoForwardToTheFileSheet() => this.ArriveAt(HistoryEntry.FileSheet);

    public Device OpenThePicker(string target)
    {
        this.chosenFiles.HoldThePicker();
        this.SelectItem(target);
        return this.OpenThePickerAgain();
    }

    public Device OpenThePickerAgain()
    {
        OneAfterTheOther(() => this.running = Task.WhenAll(this.running, this.NewImport().ChooseAsync()));
        return this;
    }

    public Device OpenThePickerFromTheSheet()
    {
        this.chosenFiles.HoldThePicker();
        return this.OpenThePickerAgain();
    }

    public Device AnswerTheFirstPicker(string name, string content) =>
        this.Do(() => OneAfterTheOther(() => this.chosenFiles.AnswerTheFirstPicker(ChosenFile.Of(new ChosenFileName(name), Encoding.UTF8.GetBytes(content)))));

    public Device CloseTheFirstPicker() => this.Do(() => OneAfterTheOther(() => this.chosenFiles.AnswerTheFirstPicker(ChosenFile.Closed)));

    public Device WhenThePageDraws(Action action) => this.Do(() => this.picture.WhenAsked(action));

    public Device StartASlowImport()
    {
        this.TakeSlowTurn(() => this.running = this.ImportAsync());
        return this;
    }

    public Device StartReadingASlowFile(string target, string name, string content)
    {
        this.TakeSlowTurn(() => this.running = this.ChooseFileAsync(target, name, content));
        return this;
    }

    public Device StartReadingAgainSlowly(TextEncoding encoding)
    {
        this.TakeSlowTurn(() => this.running = this.ReadAgainAsync(encoding));
        return this;
    }

    public Device LetItGoOn(int slices = 1)
    {
        for (var slice = 0; slice < slices; slice++)
        {
            this.TakeSlowTurn(() => this.clock.Advance(LongerThanASlice));
        }

        return this;
    }

    public async Task FinishItAsync()
    {
        while (!this.running.IsCompleted)
        {
            this.LetItGoOn();
        }

        await this.running;
    }

    public string StoredNoteOf(string title) => this.InFocus(title, () => this.Note) ?? "";

    public string FormattedNoteOf(string title) => this.InFocus(title, () => this.FormattedNote) ?? "";

    public IReadOnlyList<NoteBlock> NoteBlocksOf(string title) => this.InFocus(title, () => this.screen.Focus?.FormattedNote) ?? [];

    private static void OneAfterTheOther(Action action)
    {
        var context = SynchronizationContext.Current;
        SynchronizationContext.SetSynchronizationContext(null);
        try
        {
            action();
        }
        finally
        {
            SynchronizationContext.SetSynchronizationContext(context);
        }
    }

    private TRead? InFocus<TRead>(string title, Func<TRead?> read)
    {
        var shown = this.Focus(title).Done();
        var seen = read();
        shown.GoBack();
        return seen;
    }

    private void TakeSlowTurn(Action turn)
    {
        this.clock.AutoAdvanceAmount = LongerThanASlice;
        OneAfterTheOther(turn);
        this.clock.AutoAdvanceAmount = TimeSpan.Zero;
    }

    private FileImport NewImport() => new(this.screen, this.chosenFiles, new FakeTextDecoding(), this.picture, new FakeImportTexts(), this.clock);
}
