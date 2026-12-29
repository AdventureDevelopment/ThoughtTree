using Microsoft.Playwright;
using ThoughtTree.Client.App.Formatting;
using ThoughtTree.Client.Outline;

namespace ThoughtTree.Client.Specs.Support;

public sealed class PhoneFocus
{
    private static readonly object FocusIds = new { title = TestIds.FocusTitle, note = TestIds.NoteReader, branch = TestIds.Branch, mark = TestIds.Mark };

    private readonly PageCore core;
    private readonly PhoneNote note;

    internal PhoneFocus(PageCore core, PhoneNote note)
    {
        this.core = core;
        this.note = note;
    }

    public async Task TapItemMenuAsync() => await this.core.TapThenWaitForNextFrameAsync(this.core.Page.GetByTestId(TestIds.ItemMenuButton));

    public ILocator ItemMenuEntryNamed(string name) => this.core.Page.GetByTestId(TestIds.ItemMenu).GetByRole(AriaRole.Menuitem, new() { Name = name, Exact = true });

    public async Task ChooseInItemMenuAsync(string textKey) => await this.core.TapThenWaitForNextFrameAsync(this.ItemMenuEntry(textKey));

    public async Task ChooseFocusInItemMenuAsync()
    {
        await this.ChooseInItemMenuAsync(OutlineTexts.Focus);
        await this.note.ShouldHaveTheKeyboardInTheNoteAsync();
    }

    public async Task FocusOnAsync(string title)
    {
        await this.core.SelectAsync(title);
        await this.TapItemMenuAsync();
        await this.ChooseFocusInItemMenuAsync();
        await this.ShouldShowFocusOnAsync(title);
        await this.note.WaitUntilTheToolbarHasItsPlaceAsync();
    }

    public async Task TapTheEmptyTopOfThePageAsync() =>
        await this.core.TapThenWaitForNextFrameAsync(this.core.Page.GetByTestId(TestIds.FocusContent), new LocatorTapOptions { Position = new Position { X = 2, Y = 2 } });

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

    public async Task ShouldFocusItemMenuEntryAsync(string textKey) => await Assertions.Expect(this.ItemMenuEntry(textKey)).ToBeFocusedAsync();

    public async Task ShouldOpenInANewTabFromTheItemMenuAsync(string address)
    {
        var entry = this.ItemMenuEntry(OutlineTexts.OpenLink);
        await Assertions.Expect(entry).ToHaveAttributeAsync("href", address);
        await PageCore.ShouldOpenInANewTabAsync(entry);
    }

    public async Task ShouldShowTheTitleFormattedAsync(params string[] elements)
    {
        var reader = this.core.Page.GetByTestId(TestIds.FocusTitleReader);
        await Assertions.Expect(reader).ToBeVisibleAsync();
        await Assertions.Expect(reader).ToHaveAttributeAsync(PageCore.AriaHidden, Aria.True);
        (await reader.EvaluateAsync<string[]>(OutlinePageScripts.ElementsInside)).ShouldBe(elements);
    }

    public async Task ShouldShowTheTitleOnLinesAsync(int lines) =>
        (await this.core.LookUntilAsync(
            async () => (await this.core.Page.GetByTestId(TestIds.FocusTitleField).EvaluateAsync<LinesShown>(OutlinePageScripts.LinesOf)).Lines,
            lines)).ShouldBe(lines);

    public async Task ShouldHideTheFormattedTitleAsync() => await Assertions.Expect(this.core.Page.GetByTestId(TestIds.FocusTitleReader)).ToBeHiddenAsync();

    public async Task ShouldShowItemMenuClosedAsync() =>
        await Assertions.Expect(this.core.Page.GetByTestId(TestIds.ItemMenu)).ToHaveCountAsync(0);

    public async Task ShouldShowFocusOnAsync(string title) =>
        await Assertions.Expect(this.core.Page.GetByTestId(TestIds.FocusTitle)).ToHaveValueAsync(title);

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

    private ILocator ItemMenuEntry(string textKey) => this.ItemMenuEntryNamed(Texts.In(this.core.Language, textKey));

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

    private sealed record StartsOfFocus
    {
        public double TitleStart { get; init; }

        public double NoteStart { get; init; }

        public double BranchMarkStart { get; init; }
    }
}
