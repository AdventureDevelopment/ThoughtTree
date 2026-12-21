using Microsoft.Playwright;
using ThoughtTree.Client.App.Formatting;
using ThoughtTree.Client.Outline;

namespace ThoughtTree.Client.Specs.Support;

public sealed class PhoneNote
{
    private const string EditableContent = "[contenteditable=\"true\"]";

    private const string SelectOneBack = "Shift+ArrowLeft";

    private static readonly LocatorTapOptions AtTheStart = new() { Position = new Position { X = 1, Y = 4 }, Force = true };

    private const string AriaPressed = "aria-pressed";

    private const string ParentElement = "..";

    private readonly PageCore core;

    internal PhoneNote(PageCore core) => this.core = core;

    public async Task ShouldWriteTheNoteAsync(string note)
    {
        await Assertions.Expect(this.NoteContent()).ToBeFocusedAsync();
        (await this.core.LookUntilAsync(this.WrittenNoteAsync, note)).ShouldBe(note);
        await Assertions.Expect(this.core.Page.GetByTestId(TestIds.NoteToolbar)).ToBeVisibleAsync();
    }

    public async Task ShouldShowTheNoteAsync(string note)
    {
        await Assertions.Expect(this.core.Page.GetByTestId(TestIds.NoteReader)).ToHaveTextAsync(note);
        await Assertions.Expect(this.NoteContent()).Not.ToBeFocusedAsync();
        await Assertions.Expect(this.core.Page.GetByTestId(TestIds.BottomBar)).ToBeVisibleAsync();
    }

    public async Task WaitForTheToolbarAsync() => await Assertions.Expect(this.core.Page.GetByTestId(TestIds.NoteToolbar)).ToBeAttachedAsync();

    public async Task WatchTheToolbarAsync() =>
        await this.core.Page.EvaluateAsync(OutlinePageScripts.WatchTheNoteToolbar, new { toolbar = TestIds.NoteToolbar, title = TestIds.FocusTitleField });

    public async Task ShouldNeverHaveShownTheToolbarAtTheTopAsync() =>
        (await this.core.Page.EvaluateAsync<bool>(OutlinePageScripts.NoteToolbarShownAtTheTop)).ShouldBeFalse();

    public async Task<string> WrittenNoteAsync() => await this.core.Page.EvaluateAsync<string>(OutlinePageScripts.NoteText, new { note = TestIds.Note });

    public async Task SelectBackAsync(int characters)
    {
        for (var step = 0; step < characters; step++)
        {
            await this.core.PressAsync(SelectOneBack);
        }
    }

    public async Task TapToolAsync(FormattingCommand command) => await this.core.TapThenWaitForNextFrameAsync(this.Tool(command));

    public async Task TapMoreFormattingAsync() => await this.core.TapThenWaitForNextFrameAsync(this.core.Page.GetByTestId(TestIds.MoreFormatting));

    public async Task ShouldShowToolPressedAsync(FormattingCommand command) =>
        await Assertions.Expect(this.Tool(command)).ToHaveAttributeAsync(AriaPressed, Aria.True);

    public async Task ShouldShowTheSecondToolbarRowClosedAsync()
    {
        await Assertions.Expect(this.core.Page.GetByTestId(TestIds.MoreFormatting)).ToHaveAttributeAsync(PageCore.AriaExpanded, Aria.False);
        await Assertions.Expect(this.Tool(FormattingCommand.Bold)).ToBeVisibleAsync();
        await Assertions.Expect(this.Tool(FormattingCommand.Strikethrough)).ToBeHiddenAsync();
    }

    public async Task ShouldShowTheSecondToolbarRowOpenAsync()
    {
        await Assertions.Expect(this.core.Page.GetByTestId(TestIds.MoreFormatting)).ToHaveAttributeAsync(PageCore.AriaExpanded, Aria.True);
        await Assertions.Expect(this.Tool(FormattingCommand.Strikethrough)).ToBeVisibleAsync();
    }

    public async Task ShouldShowTheToolbarInOneRowAlignedWithTheNoteAsync()
    {
        await Assertions.Expect(this.core.Page.GetByTestId(TestIds.MoreFormatting)).ToBeHiddenAsync();
        await Assertions.Expect(this.Tool(FormattingCommand.Strikethrough)).ToBeVisibleAsync();
        var placement = await this.core.Page.EvaluateAsync<ToolbarPlacement>(OutlinePageScripts.ToolbarPlacement, new { toolbar = TestIds.NoteToolbar, column = TestIds.FocusContent });
        placement.RowsOfButtons.ShouldBe(1);
        placement.ToolbarWidth.ShouldBe(placement.ColumnWidth, PageCore.WholePixel);
        placement.ToolbarCentre.ShouldBe(placement.ColumnCentre, PageCore.WholePixel);
    }

    public async Task ShouldReadTheNoteAsAsync(params string[] structure) =>
        (await this.core.Page.EvaluateAsync<string[]>(OutlinePageScripts.ReadNoteStructure, new { reader = TestIds.NoteReader })).ShouldBe(structure);

    public async Task ShouldReadTheNoteElementsAsync(IReadOnlyList<string> elements) =>
        (await this.ReadNotePartsAsync()).Elements.ShouldBe(elements);

    public async Task ShouldReadTheNoteWordsAsync(IReadOnlyList<string> words)
    {
        var text = (await this.ReadNotePartsAsync()).Text;
        words.ShouldAllBe(word => text.Contains(word, StringComparison.Ordinal));
    }

    public async Task ShouldOfferScreenReadersOnlyTheReadNoteAsync(string tree) =>
        await Assertions.Expect(this.core.Page.GetByTestId(TestIds.Note).Locator(ParentElement)).ToMatchAriaSnapshotAsync(tree);

    public async Task ShouldFindTheReadNoteUnderATouchOnAsync(string text) =>
        (await this.core.Page.EvaluateAsync<bool>(OutlinePageScripts.ReaderTakesTouchOn, new { reader = TestIds.NoteReader, text })).ShouldBeTrue();

    public async Task ShouldOpenTheLinkInANewTabAsync(string name) => await PageCore.ShouldOpenInANewTabAsync(this.ReadLink(name));

    public async Task TapLinkAsync(string name) => await this.core.TapThenWaitForNextFrameAsync(this.ReadLink(name));

    public async Task TapTheReadNoteAtItsStartAsync() =>
        await this.core.TapThenWaitForNextFrameAsync(this.core.Page.GetByTestId(TestIds.NoteReader), AtTheStart);


    public async Task ActivateTheReadNoteAsAScreenReaderAsync()
    {
        await this.core.Page.GetByTestId(TestIds.NoteReader).EvaluateAsync(OutlinePageScripts.ActivateLikeAScreenReader);
        await this.core.WaitForNextFrameAsync();
    }

    public async Task ShouldShowTheEditorToScreenReadersAsync() =>
        await Assertions.Expect(this.core.Page.GetByTestId(TestIds.Note)).Not.ToHaveAttributeAsync(PageCore.AriaHidden, Aria.True);

    public async Task ShouldShowTheWrittenLinesAsync(params string[] lines) =>
        (await this.core.LookUntilAsync(this.WrittenLinesAsync, lines)).ShouldBe(lines);

    public async Task<IReadOnlyList<string>> StructuresThatDisagreeAsync(Func<string, Task> writeNote)
    {
        var disagreeing = new List<string>();
        foreach (var sample in MarkdownSamples.All)
        {
            await writeNote(sample);
            var structure = await this.core.Page.EvaluateAsync<NoteStructure>(OutlinePageScripts.ReadAndWrittenStructure, new { reader = TestIds.NoteReader, note = TestIds.Note });
            if (!structure.Read.SequenceEqual(structure.Written))
            {
                disagreeing.Add($"{sample}: read {string.Join(' ', structure.Read)}, written {string.Join(' ', structure.Written)}");
            }
        }

        return disagreeing;
    }

    internal async Task ShouldHaveTheKeyboardInTheNoteAsync() => await Assertions.Expect(this.NoteContent()).ToBeFocusedAsync();

    private async Task<string[]> WrittenLinesAsync() =>
        await this.core.Page.EvaluateAsync<string[]>(OutlinePageScripts.WrittenLines, new { note = TestIds.Note });

    private ILocator Tool(FormattingCommand command) => this.core.Page.GetByTestId(TestIds.NoteTool(command));

    private ILocator ReadLink(string name) => this.core.Page.GetByTestId(TestIds.NoteReader).GetByRole(AriaRole.Link, new() { Name = name, Exact = true });

    private ILocator NoteContent() => this.core.Page.GetByTestId(TestIds.Note).Locator(EditableContent);

    private async Task<ReadNoteParts> ReadNotePartsAsync() =>
        await this.core.Page.EvaluateAsync<ReadNoteParts>(OutlinePageScripts.ReadNoteParts, new { reader = TestIds.NoteReader });

    private sealed record ToolbarPlacement
    {
        public int RowsOfButtons { get; init; }

        public double ToolbarWidth { get; init; }

        public double ColumnWidth { get; init; }

        public double ToolbarCentre { get; init; }

        public double ColumnCentre { get; init; }
    }

    private sealed record NoteStructure
    {
        public string[] Read { get; init; } = [];

        public string[] Written { get; init; } = [];
    }
}
