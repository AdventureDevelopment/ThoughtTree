using Microsoft.Playwright;
using ThoughtTree.Client.App.Outline;
using ThoughtTree.Client.Outline;

namespace ThoughtTree.Client.Specs.Support;

public sealed partial class Phone
{
    private const string AriaExpanded = "aria-expanded";
    private const double MinimumTapArea = 24;

    public async Task TapArrowOfAsync(string title) => await this.OwnNode(title).GetByTestId(TestIds.BranchArrow).TapAsync();

    public async Task TapThroughAsync(string title) => await this.TitleLocator(title).TapAsync(new() { Force = true });

    public async Task TapMoreAsync() => await this.page.GetByTestId(TestIds.More).TapAsync();

    public async Task ChooseInMoreAsync(string textKey) => await this.MenuEntry(textKey).TapAsync();

    public async Task ShouldOfferArrowAsync(string title, string textKey) =>
        await Assertions.Expect(this.OwnNode(title).GetByRole(AriaRole.Button, new() { Name = Texts.Of(textKey), Exact = true })).ToBeVisibleAsync();

    public async Task ShouldShowDotAndNoArrowAsync(string title)
    {
        await Assertions.Expect(this.OwnNode(title).GetByTestId(TestIds.BranchDot)).ToBeVisibleAsync();
        await Assertions.Expect(this.OwnNode(title).GetByTestId(TestIds.BranchArrow)).ToHaveCountAsync(0);
    }

    public async Task ShouldShowMarksOfOneSizeAsync(params string[] titles)
    {
        var boxes = new List<LocatorBoundingBoxResult>();
        foreach (var title in titles)
        {
            boxes.Add(await this.Mark(title).BoundingBoxAsync() ?? throw new InvalidOperationException($"The line '{title}' shows no mark."));
        }

        boxes.ShouldAllBe(box => Math.Abs(box.Width - boxes[0].Width) <= SubPixel && Math.Abs(box.Height - boxes[0].Height) <= SubPixel);
    }

    public async Task ShouldShowMarkColumnOfItsTokenWidthAsync(string title)
    {
        var column = await this.MarkColumnAsync(title);
        column.Width.ShouldBe(column.Column, SubPixel);
    }

    public async Task ShouldOfferArrowTapAreaOverTheFullRowAsync(string title)
    {
        await Assertions.Expect(this.OwnNode(title).GetByTestId(TestIds.BranchArrow)).ToBeVisibleAsync();
        var column = await this.MarkColumnAsync(title);
        column.Width.ShouldBeGreaterThanOrEqualTo(MinimumTapArea);
        column.Height.ShouldBeGreaterThanOrEqualTo(MinimumTapArea);
        column.Height.ShouldBe(column.RowHeight, SubPixel);
    }

    public async Task ShouldStartChildMarkUnderParentTitleAsync(string parent, string child)
    {
        var place = await this.page.EvaluateAsync<ChildMarkPlace>(OutlinePageScripts.ChildMarkUnderParentTitle, new { ids = PageIds, mark = TestIds.BranchMark, parent, child });
        place.MarkStart.ShouldBe(place.TextStart, 1);
    }

    public async Task ShouldDrawMarkInTheLeafColourAsync(string title)
    {
        var colours = await this.Mark(title).EvaluateAsync<MarkColours>(OutlinePageScripts.MarkColours);
        colours.Fill.ShouldBe(colours.Leaf);
    }

    public async Task ShouldShowMoreEntriesWithMarksLikeTheLineAsync(string title)
    {
        var lineMark = await this.Mark(title).BoundingBoxAsync() ?? throw new InvalidOperationException($"The line '{title}' shows no mark.");
        var entryMarks = this.page.GetByTestId(TestIds.MoreMenu).GetByTestId(TestIds.BranchMark);
        await Assertions.Expect(entryMarks).ToHaveCountAsync(OutlineScreen.MoreEntries.Count);
        foreach (var entryMark in await entryMarks.AllAsync())
        {
            var box = await entryMark.BoundingBoxAsync() ?? throw new InvalidOperationException("A More entry shows no mark.");
            box.Width.ShouldBe(lineMark.Width, SubPixel);
            box.Height.ShouldBe(lineMark.Height, SubPixel);
        }
    }

    public async Task ShouldShowInsideCountAsync(string title, string count) =>
        await Assertions.Expect(this.OwnNode(title).GetByTestId(TestIds.InsideCount)).ToHaveTextAsync(count);

    public async Task ShouldShowInsideCountRightAfterTheTitleAsync(string title)
    {
        var place = await this.InsideCountPlaceAsync(title);
        place.CountStart.ShouldBe(place.TitleEnd, SubPixel);
        place.CountEnd.ShouldBeLessThan(place.RowEnd - SubPixel);
    }

    public async Task ShouldShowInsideCountAtTheEndOfTheRowAsync(string title)
    {
        var place = await this.InsideCountPlaceAsync(title);
        place.CountEnd.ShouldBe(place.RowEnd, SubPixel);
    }

    public async Task ShouldShowNoInsideCountAsync(string title) =>
        await Assertions.Expect(this.OwnNode(title).GetByTestId(TestIds.InsideCount)).ToHaveCountAsync(0);

    public async Task ShouldAnnounceCollapsedAsync(string title) =>
        await Assertions.Expect(this.Line(title)).ToHaveAttributeAsync(AriaExpanded, "false");

    public async Task ShouldAnnounceExpandedAsync(string title) =>
        await Assertions.Expect(this.Line(title)).ToHaveAttributeAsync(AriaExpanded, "true");

    public async Task ShouldFocusMenuEntryAsync(string textKey) => await Assertions.Expect(this.MenuEntry(textKey)).ToBeFocusedAsync();

    public async Task ShouldShowMoreClosedAsync()
    {
        await Assertions.Expect(this.page.GetByRole(AriaRole.Menu)).ToHaveCountAsync(0);
        await Assertions.Expect(this.page.GetByTestId(TestIds.More)).ToHaveAttributeAsync(AriaExpanded, "false");
    }

    public async Task ShouldShowMoreInTheBarsColourWithAStrongBorderAsync()
    {
        var look = await this.MoreMenuLookAsync();
        look.Background.ShouldBe(look.BarBackground);
        look.Border.ShouldBe(look.StrongDivider);
    }

    public async Task ShouldShowMoreFloatingAboveTheBarAsync() => (await this.MoreMenuLookAsync()).Gap.ShouldBeGreaterThan(SubPixel);

    public async Task PreferReducedMotionAsync() => await this.page.EmulateMediaAsync(new() { ReducedMotion = ReducedMotion.Reduce });

    public async Task ShouldShowMorePressedAsync()
    {
        var more = this.page.GetByTestId(TestIds.More);
        await Assertions.Expect(more).ToHaveAttributeAsync(AriaExpanded, "true");
        var look = await more.EvaluateAsync<MoreButtonLook>(OutlinePageScripts.MoreButtonLook);
        look.Background.ShouldBe(look.Selection);
    }

    public async Task ShouldOpenMoreWithMotionAsync() =>
        (await this.page.GetByTestId(TestIds.MoreMenu).EvaluateAsync<string>(OutlinePageScripts.AnimationName)).ShouldNotBe(NoStyle);

    public async Task ShouldOpenMoreWithoutMotionAsync() =>
        (await this.page.GetByTestId(TestIds.MoreMenu).EvaluateAsync<string>(OutlinePageScripts.AnimationName)).ShouldBe(NoStyle);

    public async Task ShouldShowMoreEntriesOneTouchTargetHighWithLabelsAtTheStartAsync()
    {
        var entries = await this.page.GetByTestId(TestIds.MoreMenu).EvaluateAsync<MenuEntryBox[]>(OutlinePageScripts.MenuEntryBoxes);
        entries.ShouldNotBeEmpty();
        entries.ShouldAllBe(entry => entry.Height >= entry.TouchTarget - SubPixel && entry.LabelStart < entry.LabelEnd);
        entries.ShouldAllBe(entry => Math.Abs(entry.LabelStart - entries[0].LabelStart) <= SubPixel);
    }

    public async Task ShouldFocusMoreAsync() => await Assertions.Expect(this.page.GetByTestId(TestIds.More)).ToBeFocusedAsync();

    private ILocator Line(string title) =>
        this.page.GetByRole(AriaRole.Tree).GetByRole(AriaRole.Treeitem, new() { Name = title, Exact = true });

    private ILocator OwnNode(string title) => this.Line(title).GetByTestId(TestIds.Node).First;

    private async Task<MoreMenuLook> MoreMenuLookAsync() =>
        await this.page.EvaluateAsync<MoreMenuLook>(OutlinePageScripts.MoreMenuLook, new { menu = TestIds.MoreMenu, bar = TestIds.BottomBar });

    private async Task<InsideCountPlace> InsideCountPlaceAsync(string title) =>
        await this.page.EvaluateAsync<InsideCountPlace>(OutlinePageScripts.InsideCountPlace, new { ids = PageIds, count = TestIds.InsideCount, title });

    private async Task<MarkColumn> MarkColumnAsync(string title) =>
        await this.OwnNode(title).EvaluateAsync<MarkColumn>(OutlinePageScripts.MarkColumn);

    private ILocator Mark(string title) => this.OwnNode(title).GetByTestId(TestIds.BranchMark);

    private ILocator MenuEntry(string textKey) =>
        this.page.GetByRole(AriaRole.Menu).GetByRole(AriaRole.Menuitem, new() { Name = Texts.Of(textKey), Exact = true });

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

        public double LabelStart { get; init; }

        public double LabelEnd { get; init; }
    }

    private sealed record InsideCountPlace
    {
        public double TitleEnd { get; init; }

        public double CountStart { get; init; }

        public double CountEnd { get; init; }

        public double RowEnd { get; init; }
    }

    private sealed record ChildMarkPlace
    {
        public double TextStart { get; init; }

        public double MarkStart { get; init; }
    }

    private sealed record MarkColumn
    {
        public double Column { get; init; }

        public double Width { get; init; }

        public double Height { get; init; }

        public double RowHeight { get; init; }
    }

    private sealed record MarkColours
    {
        public string Fill { get; init; } = "";

        public string Leaf { get; init; } = "";
    }
}
