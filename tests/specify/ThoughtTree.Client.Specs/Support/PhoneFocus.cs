using Microsoft.Playwright;
using ThoughtTree.Client.Outline;

namespace ThoughtTree.Client.Specs.Support;

public sealed partial class Phone
{
    private const string BlankPage = "about:blank";

    private static readonly string[] ClipboardPermissions = ["clipboard-read", "clipboard-write"];

    private static readonly object FocusIds = new { title = TestIds.FocusTitle, note = TestIds.Note, branch = TestIds.Branch, mark = TestIds.Mark };

    public async Task SelectAsync(string title)
    {
        var selectedLine = this.page.GetByRole(AriaRole.Tree).GetByRole(AriaRole.Treeitem, new() { Name = title, Exact = true, Selected = true });
        if (await selectedLine.CountAsync() == 0)
        {
            await this.TapAsync(title);
        }

        await this.ShouldSelectAndFocusAsync(title);
    }

    public async Task TapItemMenuAsync() => await this.TapThenWaitForNextFrameAsync(this.page.GetByTestId(TestIds.ItemMenuButton));

    public async Task ChooseInItemMenuAsync(string textKey) => await this.TapThenWaitForNextFrameAsync(this.ItemMenuEntry(textKey));

    public async Task FocusOnAsync(string title)
    {
        await this.SelectAsync(title);
        await this.TapItemMenuAsync();
        await this.ChooseInItemMenuAsync(OutlineTexts.Focus);
        await this.ShouldShowFocusOnAsync(title);
    }

    public async Task TapFocusTitleAsync() => await this.TapThenWaitForNextFrameAsync(this.page.GetByTestId(TestIds.FocusTitle));

    public async Task ShouldStartTitleAndNoteAboveTheMarksOfTheBranchAsync()
    {
        var starts = await this.page.EvaluateAsync<StartsOfFocus>(OutlinePageScripts.StartsOfFocus, FocusIds);
        starts.TitleStart.ShouldBe(starts.BranchMarkStart, WholePixel);
        starts.NoteStart.ShouldBe(starts.BranchMarkStart, WholePixel);
    }

    public async Task GoBackInTheBrowserAsync() => await this.page.GoBackAsync();

    public async Task GoForwardInTheBrowserAsync() => await this.page.GoForwardAsync();

    public async Task ReloadAsync()
    {
        await this.page.ReloadAsync();
        await this.page.GetByTestId(TestIds.Outline).WaitForAsync();
    }

    public async Task PasteAsync(string text)
    {
        await this.page.Context.GrantPermissionsAsync(ClipboardPermissions);
        await this.page.EvaluateAsync(OutlinePageScripts.WriteClipboard, text);
        await this.PressAsync("ControlOrMeta+V");
    }

    public async Task ScrollTheOutlineToTheEndAsync() =>
        await this.page.GetByTestId(TestIds.Outline).EvaluateAsync(OutlinePageScripts.ScrollToTheEnd);

    public async Task<double> OutlineScrollOffsetAsync() =>
        await this.page.GetByTestId(TestIds.Outline).EvaluateAsync<double>(OutlinePageScripts.ScrollOffset);

    public async Task ShouldShowItemMenuWithTheKeyboardOnFocusAsync()
    {
        await Assertions.Expect(this.page.GetByTestId(TestIds.ItemMenuButton)).ToHaveAttributeAsync(AriaExpanded, Aria.True);
        await Assertions.Expect(this.ItemMenuEntry(OutlineTexts.Focus)).ToBeFocusedAsync();
    }

    public async Task ShouldShowNoRingOnTheFocusEntryAsync() =>
        (await this.ItemMenuEntry(OutlineTexts.Focus).EvaluateAsync<bool>(OutlinePageScripts.ShowsFocusRing)).ShouldBeFalse();

    public async Task ShouldShowARingOnTheFocusEntryAsync() =>
        (await this.ItemMenuEntry(OutlineTexts.Focus).EvaluateAsync<bool>(OutlinePageScripts.ShowsFocusRing)).ShouldBeTrue();

    public async Task ShouldShowItemMenuClosedAsync() =>
        await Assertions.Expect(this.page.GetByTestId(TestIds.ItemMenu)).ToHaveCountAsync(0);

    public async Task ShouldShowNoAppAsync() => await Assertions.Expect(this.page).ToHaveURLAsync(BlankPage);

    public async Task ShouldShowFocusOnAsync(string title) =>
        await Assertions.Expect(this.page.GetByTestId(TestIds.FocusTitle)).ToHaveValueAsync(title);

    public async Task ShouldWriteTheNoteAsync(string note)
    {
        await Assertions.Expect(this.Note()).ToBeFocusedAsync();
        await Assertions.Expect(this.Note()).ToHaveValueAsync(note);
        await Assertions.Expect(this.page.GetByTestId(TestIds.NoteToolbar)).ToBeVisibleAsync();
    }

    public async Task ShouldShowTheNoteAsync(string note)
    {
        await Assertions.Expect(this.Note()).ToHaveValueAsync(note);
        await Assertions.Expect(this.Note()).Not.ToBeFocusedAsync();
        await Assertions.Expect(this.page.GetByTestId(TestIds.BottomBar)).ToBeVisibleAsync();
    }

    public async Task ShouldShowTheOutlineAsync() => await Assertions.Expect(this.page.GetByTestId(TestIds.Outline)).ToBeVisibleAsync();

    public async Task ShouldHaveTheKeyboardOnBackAsync() => await Assertions.Expect(this.page.GetByTestId(TestIds.Back)).ToBeFocusedAsync();

    public async Task ShouldHaveTheKeyboardOnBackWithoutRingAsync()
    {
        await this.ShouldHaveTheKeyboardOnBackAsync();
        (await this.page.GetByTestId(TestIds.Back).EvaluateAsync<bool>(OutlinePageScripts.ShowsFocusRing)).ShouldBeFalse();
    }

    public async Task ShouldShowUntitledFocusTitleAsync()
    {
        var title = this.page.GetByTestId(TestIds.FocusTitle);
        await Assertions.Expect(title).ToHaveValueAsync("");
        await Assertions.Expect(title).ToHaveAttributeAsync("placeholder", Texts.In(this.language, OutlineTexts.Untitled));
    }

    public async Task ShouldAskAboutHeadingsAsync() =>
        await Assertions.Expect(this.page.GetByRole(AriaRole.Dialog)).ToContainTextAsync(Texts.In(this.language, OutlineTexts.TurnHeadingsIntoThoughts));

    public async Task ShouldShowOutlineScrolledToAsync(double offset) =>
        (await this.LookUntilAsync(this.OutlineScrollOffsetAsync, offset)).ShouldBe(offset, SubPixel);

    private ILocator Note() => this.page.GetByTestId(TestIds.Note);

    private ILocator ItemMenuEntry(string textKey) =>
        this.page.GetByTestId(TestIds.ItemMenu).GetByRole(AriaRole.Menuitem, new() { Name = Texts.In(this.language, textKey), Exact = true });

    private sealed record StartsOfFocus
    {
        public double TitleStart { get; init; }

        public double NoteStart { get; init; }

        public double BranchMarkStart { get; init; }
    }
}
