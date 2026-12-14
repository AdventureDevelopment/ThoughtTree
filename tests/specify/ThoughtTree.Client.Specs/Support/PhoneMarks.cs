using Microsoft.Playwright;
using ThoughtTree.Client.App.Outline;
using ThoughtTree.Client.Outline;

namespace ThoughtTree.Client.Specs.Support;

public sealed class PhoneMarks
{
    private readonly PageCore core;

    internal PhoneMarks(PageCore core) => this.core = core;

    public async Task TapArrowOfAsync(string title) => await this.core.TapThenWaitForNextFrameAsync(this.core.OwnNode(title).GetByTestId(TestIds.MarkArrow));

    public async Task TapThroughAsync(string title) => await this.core.TapThenWaitForNextFrameAsync(this.core.TitleLocator(title), new() { Force = true });

    public async Task ShouldOfferArrowAsync(string title, string textKey) =>
        await Assertions.Expect(this.core.OwnNode(title).GetByRole(AriaRole.Button, new() { Name = Texts.Of(textKey), Exact = true })).ToBeVisibleAsync();

    public async Task ShouldShowDotAndNoArrowAsync(string title)
    {
        await Assertions.Expect(this.core.OwnNode(title).GetByTestId(TestIds.MarkDot)).ToBeVisibleAsync();
        await Assertions.Expect(this.core.OwnNode(title).GetByTestId(TestIds.MarkArrow)).ToHaveCountAsync(0);
    }

    public async Task ShouldShowMarksOfOneSizeAsync(params string[] titles)
    {
        var boxes = new List<LocatorBoundingBoxResult>();
        foreach (var title in titles)
        {
            boxes.Add(await this.core.Mark(title).BoundingBoxAsync() ?? throw new InvalidOperationException($"The line '{title}' shows no mark."));
        }

        boxes.ShouldAllBe(box => Math.Abs(box.Width - boxes[0].Width) <= PageCore.SubPixel && Math.Abs(box.Height - boxes[0].Height) <= PageCore.SubPixel);
    }

    public async Task ShouldShowMarkColumnOfItsTokenWidthAsync(string title)
    {
        var column = await this.MarkColumnAsync(title);
        column.Width.ShouldBe(column.Column, PageCore.SubPixel);
    }

    public async Task ShouldOfferArrowTapAreaOverTheFullRowAsync(string title)
    {
        await Assertions.Expect(this.core.OwnNode(title).GetByTestId(TestIds.MarkArrow)).ToBeVisibleAsync();
        var column = await this.MarkColumnAsync(title);
        column.Width.ShouldBeGreaterThanOrEqualTo(Accessibility.SmallestTarget);
        column.Height.ShouldBeGreaterThanOrEqualTo(Accessibility.SmallestTarget);
        column.Height.ShouldBe(column.RowHeight, PageCore.SubPixel);
    }

    public async Task ShouldStartChildMarkUnderParentTitleAsync(string parent, string child)
    {
        var place = await this.core.Page.EvaluateAsync<ChildMarkPlace>(OutlinePageScripts.ChildMarkUnderParentTitle, new { ids = PageCore.OutlineIds, mark = TestIds.Mark, parent, child });
        place.MarkStart.ShouldBe(place.TextStart, PageCore.WholePixel);
    }

    public async Task ShouldCentreMarkOnTheFirstLineOfTitleAsync(string title) =>
        await this.ShouldCentreOnTheFirstLineOfTitleAsync(TestIds.Mark, title);

    public async Task ShouldCentreItemMenuButtonOnTheFirstLineOfTitleAsync(string title) =>
        await this.ShouldCentreOnTheFirstLineOfTitleAsync(TestIds.ItemMenuButton, title);

    public async Task ShouldDrawMarkInTheLeafColourAsync(string title)
    {
        var colours = await this.core.Mark(title).EvaluateAsync<MarkColours>(OutlinePageScripts.MarkColours);
        colours.Fill.ShouldBe(colours.Leaf);
    }

    public async Task ShouldShowInsideCountAsync(string title, string count) =>
        await Assertions.Expect(this.core.OwnNode(title).GetByTestId(TestIds.InsideCount)).ToHaveTextAsync(count);

    public async Task ShouldShowInsideCountRightAfterTheTitleAsync(string title)
    {
        var place = await this.InsideCountPlaceAsync(title);
        place.CountStart.ShouldBe(place.TitleEnd, PageCore.SubPixel);
        place.CountEnd.ShouldBeLessThan(place.RowEnd - PageCore.SubPixel);
    }

    public async Task ShouldShowInsideCountAtTheEndOfTheRowAsync(string title)
    {
        var place = await this.InsideCountPlaceAsync(title);
        place.CountEnd.ShouldBe(place.RowEnd, PageCore.SubPixel);
    }

    public async Task ShouldShowNoInsideCountAsync(string title) =>
        await Assertions.Expect(this.core.OwnNode(title).GetByTestId(TestIds.InsideCount)).ToHaveCountAsync(0);

    public async Task ShouldAnnounceCollapsedAsync(string title) =>
        await Assertions.Expect(this.core.Line(title)).ToHaveAttributeAsync(PageCore.AriaExpanded, Aria.False);

    public async Task ShouldAnnounceExpandedAsync(string title) =>
        await Assertions.Expect(this.core.Line(title)).ToHaveAttributeAsync(PageCore.AriaExpanded, Aria.True);

    private async Task<InsideCountPlace> InsideCountPlaceAsync(string title) =>
        await this.core.Page.EvaluateAsync<InsideCountPlace>(OutlinePageScripts.InsideCountPlace, new { ids = PageCore.OutlineIds, count = TestIds.InsideCount, menuButton = TestIds.ItemMenuButton, title });

    private async Task<MarkColumn> MarkColumnAsync(string title) =>
        await this.core.OwnNode(title).EvaluateAsync<MarkColumn>(OutlinePageScripts.MarkColumn);

    private async Task ShouldCentreOnTheFirstLineOfTitleAsync(string part, string title)
    {
        var place = await this.core.Page.EvaluateAsync<PartAndFirstLine>(OutlinePageScripts.PartAndFirstLine, new { ids = PageCore.OutlineIds, part, title });
        place.PartMiddle.ShouldBe(place.FirstLineMiddle, PageCore.WholePixel);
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

    private sealed record PartAndFirstLine
    {
        public double PartMiddle { get; init; }

        public double FirstLineMiddle { get; init; }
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
