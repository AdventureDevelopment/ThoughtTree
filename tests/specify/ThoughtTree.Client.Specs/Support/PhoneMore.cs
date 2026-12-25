using Microsoft.Playwright;
using ThoughtTree.Client.App.Outline;
using ThoughtTree.Client.Diagnostics;
using ThoughtTree.Client.Outline;

namespace ThoughtTree.Client.Specs.Support;

public sealed class PhoneMore
{
    private readonly PageCore core;

    internal PhoneMore(PageCore core) => this.core = core;

    public async Task TapMoreAsync() => await this.core.TapThenWaitForNextFrameAsync(this.core.Page.GetByTestId(TestIds.More));

    public async Task ChooseInMoreAsync(string textKey) => await this.core.TapThenWaitForNextFrameAsync(this.MenuEntry(textKey));

    public async Task ShouldShowMoreEntriesWithMarksLikeTheLineAsync(string title)
    {
        var lineMark = await this.core.Mark(title).BoundingBoxAsync() ?? throw new InvalidOperationException($"The line '{title}' shows no mark.");
        var entryMarks = this.core.Page.GetByTestId(TestIds.MoreMenu).GetByTestId(TestIds.Mark);
        await Assertions.Expect(entryMarks).ToHaveCountAsync(MoreEntries.All.Count);
        foreach (var entryMark in await entryMarks.AllAsync())
        {
            var box = await entryMark.BoundingBoxAsync() ?? throw new InvalidOperationException("A More entry shows no mark.");
            box.Width.ShouldBe(lineMark.Width, PageCore.SubPixel);
            box.Height.ShouldBe(lineMark.Height, PageCore.SubPixel);
        }
    }

    public async Task ShouldFocusMenuEntryAsync(string textKey) => await Assertions.Expect(this.MenuEntry(textKey)).ToBeFocusedAsync();

    public async Task ShouldShowMoreClosedAsync()
    {
        await Assertions.Expect(this.core.Page.GetByRole(AriaRole.Menu)).ToHaveCountAsync(0);
        await Assertions.Expect(this.core.Page.GetByTestId(TestIds.More)).ToHaveAttributeAsync(PageCore.AriaExpanded, Aria.False);
    }

    public async Task ShouldShowMoreInTheBarsColourWithAStrongBorderAsync()
    {
        var look = await this.MoreMenuLookAsync();
        look.Background.ShouldBe(look.BarBackground);
        look.Border.ShouldBe(look.StrongDivider);
    }

    public async Task ShouldShowMoreFloatingAboveTheBarAsync() => (await this.MoreMenuLookAsync()).Gap.ShouldBeGreaterThan(PageCore.SubPixel);

    public async Task PreferReducedMotionAsync() => await this.core.Page.EmulateMediaAsync(new() { ReducedMotion = ReducedMotion.Reduce });

    public async Task ShouldShowMorePressedAsync()
    {
        var more = this.core.Page.GetByTestId(TestIds.More);
        await Assertions.Expect(more).ToHaveAttributeAsync(PageCore.AriaExpanded, Aria.True);
        var look = await more.EvaluateAsync<MoreButtonLook>(OutlinePageScripts.MoreButtonLook);
        look.Background.ShouldBe(look.Selection);
    }

    public async Task ShouldOpenMoreWithMotionAsync() =>
        (await this.core.Page.GetByTestId(TestIds.MoreMenu).EvaluateAsync<string>(OutlinePageScripts.AnimationName)).ShouldNotBe(PageCore.NoStyle);

    public async Task ShouldOpenMoreWithoutMotionAsync() =>
        (await this.core.Page.GetByTestId(TestIds.MoreMenu).EvaluateAsync<string>(OutlinePageScripts.AnimationName)).ShouldBe(PageCore.NoStyle);

    public async Task ShouldShowMoreEntriesOneTouchTargetHighWithLabelsAtTheStartAsync()
    {
        var entries = await this.core.Page.GetByTestId(TestIds.MoreMenu).EvaluateAsync<MenuEntryBox[]>(OutlinePageScripts.MenuEntryBoxes);
        entries.ShouldNotBeEmpty();
        entries.ShouldAllBe(entry => entry.Height >= entry.TouchTarget - PageCore.SubPixel && entry.GapBeforeLabel < entry.GapAfterLabel);
        entries.ShouldAllBe(entry => Math.Abs(entry.GapBeforeLabel - entries[0].GapBeforeLabel) <= PageCore.SubPixel);
    }

    public async Task ShouldFocusMoreAsync() => await Assertions.Expect(this.core.Page.GetByTestId(TestIds.More)).ToBeFocusedAsync();

    public async Task ChooseAppLogAsync() =>
        await this.core.TapThenWaitForNextFrameAsync(this.core.Page.GetByRole(AriaRole.Menuitem, new() { Name = Texts.OfAppLog(this.core.Language, AppLogTexts.AppLog), Exact = true }));

    private async Task<MoreMenuLook> MoreMenuLookAsync() =>
        await this.core.Page.EvaluateAsync<MoreMenuLook>(OutlinePageScripts.MoreMenuLook, new { menu = TestIds.MoreMenu, bar = TestIds.BottomBar });

    private ILocator MenuEntry(string textKey) =>
        this.core.Page.GetByRole(AriaRole.Menu).GetByRole(AriaRole.Menuitem, new() { Name = Texts.Of(textKey), Exact = true });

    private sealed record MoreMenuLook
    {
        public string Border { get; init; } = "";

        public string StrongDivider { get; init; } = "";

        public string Background { get; init; } = "";

        public string BarBackground { get; init; } = "";

        public double Gap { get; init; }
    }

    private sealed record MoreButtonLook
    {
        public string Background { get; init; } = "";

        public string Selection { get; init; } = "";
    }

    private sealed record MenuEntryBox
    {
        public double Height { get; init; }

        public double TouchTarget { get; init; }

        public double GapBeforeLabel { get; init; }

        public double GapAfterLabel { get; init; }
    }
}
