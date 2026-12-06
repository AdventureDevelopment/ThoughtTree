using Microsoft.Playwright;
using ThoughtTree.Client.Outline;

namespace ThoughtTree.Client.Specs.Support;

public sealed partial class Phone
{
    private const string AriaExpanded = "aria-expanded";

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

    public async Task ShouldDrawMarkInMutedTextAsync(string title)
    {
        var colours = await this.Mark(title).EvaluateAsync<MarkColours>(OutlinePageScripts.MarkColours);
        colours.Fill.ShouldBe(colours.Muted);
    }

    public async Task ShouldShowInsideCountAsync(string title, string count) =>
        await Assertions.Expect(this.OwnNode(title).GetByTestId(TestIds.InsideCount)).ToHaveTextAsync(count);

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

    public async Task ShouldFocusMoreAsync() => await Assertions.Expect(this.page.GetByTestId(TestIds.More)).ToBeFocusedAsync();

    private ILocator Line(string title) =>
        this.page.GetByRole(AriaRole.Tree).GetByRole(AriaRole.Treeitem, new() { Name = title, Exact = true });

    private ILocator OwnNode(string title) => this.Line(title).GetByTestId(TestIds.Node).First;

    private async Task<MoreMenuLook> MoreMenuLookAsync() =>
        await this.page.EvaluateAsync<MoreMenuLook>(OutlinePageScripts.MoreMenuLook, new { menu = TestIds.MoreMenu, bar = TestIds.BottomBar });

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

    private sealed record MarkColours
    {
        public string Fill { get; init; } = "";

        public string Muted { get; init; } = "";
    }
}
