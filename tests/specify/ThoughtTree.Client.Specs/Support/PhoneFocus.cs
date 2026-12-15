using Microsoft.Playwright;
using ThoughtTree.Client.App.Formatting;
using ThoughtTree.Client.Outline;

namespace ThoughtTree.Client.Specs.Support;

public sealed class PhoneFocus
{
    private static readonly object FocusIds = new { title = TestIds.FocusTitle, note = TestIds.NoteReader, branch = TestIds.Branch, mark = TestIds.Mark };

    private const string EditableContent = "[contenteditable=\"true\"]";

    private const string SelectOneBack = "Shift+ArrowLeft";

    private const string AriaPressed = "aria-pressed";

    private const string AriaHidden = "aria-hidden";

    private const string ParentElement = "..";

    private readonly PageCore core;

    internal PhoneFocus(PageCore core) => this.core = core;

    public async Task TapItemMenuAsync() => await this.core.TapThenWaitForNextFrameAsync(this.core.Page.GetByTestId(TestIds.ItemMenuButton));

    public async Task ChooseInItemMenuAsync(string textKey) => await this.core.TapThenWaitForNextFrameAsync(this.ItemMenuEntry(textKey));

    public async Task ChooseFocusInItemMenuAsync()
    {
        await this.ChooseInItemMenuAsync(OutlineTexts.Focus);
        await Assertions.Expect(this.NoteContent()).ToBeFocusedAsync();
    }

    public async Task FocusOnAsync(string title)
    {
        await this.core.SelectAsync(title);
        await this.TapItemMenuAsync();
        await this.ChooseFocusInItemMenuAsync();
        await this.ShouldShowFocusOnAsync(title);
    }

    public async Task TapFocusTitleAsync() => await this.core.TapThenWaitForNextFrameAsync(this.core.Page.GetByTestId(TestIds.FocusTitle));

    public async Task ShouldStartTitleAndNoteAboveTheMarksOfTheBranchAsync()
    {
        var starts = await this.core.Page.EvaluateAsync<StartsOfFocus>(OutlinePageScripts.StartsOfFocus, FocusIds);
        starts.TitleStart.ShouldBe(starts.BranchMarkStart, PageCore.WholePixel);
        starts.NoteStart.ShouldBe(starts.BranchMarkStart, PageCore.WholePixel);
    }

    public async Task ShouldShowItemMenuWithTheKeyboardOnFocusAsync()
    {
        await Assertions.Expect(this.core.Page.GetByTestId(TestIds.ItemMenuButton)).ToHaveAttributeAsync(PageCore.AriaExpanded, Aria.True);
        await Assertions.Expect(this.ItemMenuEntry(OutlineTexts.Focus)).ToBeFocusedAsync();
    }

    public async Task ShouldShowNoRingOnTheFocusEntryAsync() =>
        (await this.ItemMenuEntry(OutlineTexts.Focus).EvaluateAsync<bool>(OutlinePageScripts.ShowsFocusRing)).ShouldBeFalse();

    public async Task ShouldShowARingOnTheFocusEntryAsync() =>
        (await this.ItemMenuEntry(OutlineTexts.Focus).EvaluateAsync<bool>(OutlinePageScripts.ShowsFocusRing)).ShouldBeTrue();

    public async Task ShouldShowItemMenuClosedAsync() =>
        await Assertions.Expect(this.core.Page.GetByTestId(TestIds.ItemMenu)).ToHaveCountAsync(0);

    public async Task ShouldShowFocusOnAsync(string title) =>
        await Assertions.Expect(this.core.Page.GetByTestId(TestIds.FocusTitle)).ToHaveValueAsync(title);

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

    public async Task<string> WrittenNoteAsync() => await this.core.Page.EvaluateAsync<string>(OutlinePageScripts.NoteText, new { note = TestIds.Note });

    public async Task ShouldHaveTheKeyboardOnBackAsync() => await Assertions.Expect(this.core.Page.GetByTestId(TestIds.Back)).ToBeFocusedAsync();

    public async Task ShouldHaveTheKeyboardOnBackWithoutRingAsync()
    {
        await this.ShouldHaveTheKeyboardOnBackAsync();
        (await this.core.Page.GetByTestId(TestIds.Back).EvaluateAsync<bool>(OutlinePageScripts.ShowsFocusRing)).ShouldBeFalse();
    }

    public async Task ShouldShowUntitledFocusTitleAsync()
    {
        var title = this.core.Page.GetByTestId(TestIds.FocusTitle);
        await Assertions.Expect(title).ToHaveValueAsync("");
        await Assertions.Expect(title).ToHaveAttributeAsync("placeholder", Texts.In(this.core.Language, OutlineTexts.Untitled));
    }

    public async Task ShouldAskAboutHeadingsAsync() =>
        await Assertions.Expect(this.core.Page.GetByRole(AriaRole.Dialog)).ToContainTextAsync(Texts.In(this.core.Language, OutlineTexts.TurnHeadingsIntoThoughts));

    public async Task ShouldShowOutlineScrolledToAsync(double offset) =>
        (await this.core.LookUntilAsync(this.core.OutlineScrollOffsetAsync, offset)).ShouldBe(offset, PageCore.SubPixel);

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

    public async Task ShouldSitCentredInABorderedColumnAsync()
    {
        var column = await this.FocusColumnAsync();
        column.Content.Left.ShouldBeGreaterThan(column.Page.Left + column.DividerWidth);
        (column.Content.Left - column.Page.Left).ShouldBe(column.Page.Right - column.Content.Right, PageCore.WholePixel);
        column.Branch.Left.ShouldBe(column.Content.Left, PageCore.WholePixel);
        column.Branch.Right.ShouldBe(column.Content.Right, PageCore.WholePixel);
        column.ShouldDrawTheColumnBordersOf(column.Content);
        column.ShouldDrawTheColumnBordersOf(column.Branch);
    }

    public async Task ShouldShowTheNoteToolbarInTheColumnAsync()
    {
        var column = await this.FocusColumnAsync();
        var toolbar = column.Toolbar.ShouldNotBeNull();
        toolbar.Left.ShouldBe(column.Content.Left, PageCore.WholePixel);
        toolbar.Right.ShouldBe(column.Content.Right, PageCore.WholePixel);
        column.ShouldDrawTheColumnBordersOf(toolbar);
    }

    public async Task ShouldShowTheCaptureButtonInTheColumnsCornerAsync()
    {
        var column = await this.FocusColumnAsync();
        var capture = column.Capture.ShouldNotBeNull();
        var gapAtTheEnd = column.Content.Right - capture.Right;
        gapAtTheEnd.ShouldBeInRange(-PageCore.SubPixel, capture.Right - capture.Left);
    }

    public async Task ShouldFillTheScreenWithoutColumnBordersAsync()
    {
        var column = await this.FocusColumnAsync();
        column.Content.Left.ShouldBe(column.Page.Left, PageCore.WholePixel);
        column.Branch.Right.ShouldBe(column.Page.Right, PageCore.WholePixel);
        column.Content.BorderWidths.ShouldAllBe(width => width == 0);
        column.Branch.BorderWidths.ShouldAllBe(width => width == 0);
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

    public async Task ShouldOpenTheLinkInANewTabAsync(string name)
    {
        var link = this.ReadLink(name);
        await Assertions.Expect(link).ToHaveAttributeAsync("target", "_blank");
        await Assertions.Expect(link).ToHaveAttributeAsync("rel", "noopener noreferrer");
    }

    public async Task TapLinkAsync(string name) => await this.core.TapThenWaitForNextFrameAsync(this.ReadLink(name));

    public async Task TapTheReadNoteAtItsStartAsync() =>
        await this.core.TapThenWaitForNextFrameAsync(this.core.Page.GetByTestId(TestIds.NoteReader), new LocatorTapOptions { Position = new Position { X = 1, Y = 4 }, Force = true });

    public async Task ActivateTheReadNoteAsAScreenReaderAsync()
    {
        await this.core.Page.GetByTestId(TestIds.NoteReader).EvaluateAsync(OutlinePageScripts.ActivateLikeAScreenReader);
        await this.core.WaitForNextFrameAsync();
    }

    public async Task ShouldShowTheEditorToScreenReadersAsync() =>
        await Assertions.Expect(this.core.Page.GetByTestId(TestIds.Note)).Not.ToHaveAttributeAsync(AriaHidden, Aria.True);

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

    public async Task RecordPolicyViolationsAsync() => await this.core.Page.EvaluateAsync(OutlinePageScripts.RecordPolicyViolations);

    public async Task ShouldHaveOnlyTheStaticStylesAsync()
    {
        var styles = await this.core.Page.EvaluateAsync<PageStyles>(OutlinePageScripts.PageStyles);
        styles.ShouldSatisfyAllConditions(
            () => styles.Violations.ShouldBeEmpty(),
            () => styles.StyleElements.ShouldBeEmpty(),
            () => styles.AdoptedSheets.ShouldBeEmpty(),
            () => styles.UnlistedSheets.ShouldBeEmpty(),
            () => styles.MissingRules.ShouldBeEmpty(),
            () => styles.RecordedModules.ShouldBeGreaterThan(0));
    }

    private async Task<string[]> WrittenLinesAsync() =>
        await this.core.Page.EvaluateAsync<string[]>(OutlinePageScripts.WrittenLines, new { note = TestIds.Note });

    private ILocator Tool(FormattingCommand command) => this.core.Page.GetByTestId(TestIds.NoteTool(command));

    private ILocator ReadLink(string name) => this.core.Page.GetByTestId(TestIds.NoteReader).GetByRole(AriaRole.Link, new() { Name = name, Exact = true });

    private ILocator NoteContent() => this.core.Page.GetByTestId(TestIds.Note).Locator(EditableContent);

    private ILocator ItemMenuEntry(string textKey) =>
        this.core.Page.GetByTestId(TestIds.ItemMenu).GetByRole(AriaRole.Menuitem, new() { Name = Texts.In(this.core.Language, textKey), Exact = true });

    private async Task<FocusColumn> FocusColumnAsync() =>
        await this.core.Page.EvaluateAsync<FocusColumn>(
            OutlinePageScripts.FocusColumn,
            new { page = TestIds.FocusPage, content = TestIds.FocusContent, branch = TestIds.Branch, toolbar = TestIds.NoteToolbar, capture = TestIds.CaptureButton });

    private sealed record FocusColumn
    {
        public Sides Page { get; init; } = new();

        public Sides Content { get; init; } = new();

        public Sides Branch { get; init; } = new();

        public Sides? Toolbar { get; init; }

        public Sides? Capture { get; init; }

        public double DividerWidth { get; init; }

        public string DividerColour { get; init; } = string.Empty;

        public void ShouldDrawTheColumnBordersOf(Sides part)
        {
            part.BorderWidths.ShouldAllBe(width => Math.Abs(width - this.DividerWidth) < PageCore.SubPixel);
            part.BorderColours.ShouldAllBe(colour => colour == this.DividerColour);
        }
    }

    private sealed record Sides
    {
        public double Left { get; init; }

        public double Right { get; init; }

        public double[] BorderWidths { get; init; } = [];

        public string[] BorderColours { get; init; } = [];
    }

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

    private sealed record PageStyles
    {
        public string[] Violations { get; init; } = [];

        public string[] StyleElements { get; init; } = [];

        public string[] AdoptedSheets { get; init; } = [];

        public string[] UnlistedSheets { get; init; } = [];

        public string[] MissingRules { get; init; } = [];

        public int RecordedModules { get; init; }
    }

    private sealed record StartsOfFocus
    {
        public double TitleStart { get; init; }

        public double NoteStart { get; init; }

        public double BranchMarkStart { get; init; }
    }

    private async Task<ReadNoteParts> ReadNotePartsAsync() =>
        await this.core.Page.EvaluateAsync<ReadNoteParts>(OutlinePageScripts.ReadNoteParts, new { reader = TestIds.NoteReader });
}
