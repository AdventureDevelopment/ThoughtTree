using Microsoft.Playwright;
using ThoughtTree.Client.Outline;

namespace ThoughtTree.Client.Specs.Support;

public sealed class PhoneFocus
{
    private static readonly object FocusIds = new { title = TestIds.FocusTitle, note = TestIds.Note, branch = TestIds.Branch, mark = TestIds.Mark };

    private readonly PageCore core;

    internal PhoneFocus(PageCore core) => this.core = core;

    public async Task TapItemMenuAsync() => await this.core.TapThenWaitForNextFrameAsync(this.core.Page.GetByTestId(TestIds.ItemMenuButton));

    public async Task ChooseInItemMenuAsync(string textKey) => await this.core.TapThenWaitForNextFrameAsync(this.ItemMenuEntry(textKey));

    public async Task FocusOnAsync(string title)
    {
        await this.core.SelectAsync(title);
        await this.TapItemMenuAsync();
        await this.ChooseInItemMenuAsync(OutlineTexts.Focus);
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
        await Assertions.Expect(this.Note()).ToBeFocusedAsync();
        await Assertions.Expect(this.Note()).ToHaveValueAsync(note);
        await Assertions.Expect(this.core.Page.GetByTestId(TestIds.NoteToolbar)).ToBeVisibleAsync();
    }

    public async Task ShouldShowTheNoteAsync(string note)
    {
        await Assertions.Expect(this.Note()).ToHaveValueAsync(note);
        await Assertions.Expect(this.Note()).Not.ToBeFocusedAsync();
        await Assertions.Expect(this.core.Page.GetByTestId(TestIds.BottomBar)).ToBeVisibleAsync();
    }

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

    private ILocator Note() => this.core.Page.GetByTestId(TestIds.Note);

    private ILocator ItemMenuEntry(string textKey) =>
        this.core.Page.GetByTestId(TestIds.ItemMenu).GetByRole(AriaRole.Menuitem, new() { Name = Texts.In(this.core.Language, textKey), Exact = true });

    private sealed record StartsOfFocus
    {
        public double TitleStart { get; init; }

        public double NoteStart { get; init; }

        public double BranchMarkStart { get; init; }
    }
}
