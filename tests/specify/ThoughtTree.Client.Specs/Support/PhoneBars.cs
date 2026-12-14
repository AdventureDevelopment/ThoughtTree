using Microsoft.Playwright;
using ThoughtTree.Client.Outline;

namespace ThoughtTree.Client.Specs.Support;

public sealed class PhoneBars
{
    public const string EmptySlot = "empty";

    private const double QuarterPixel = 0.25;

    private const double SameWidth = 0.5;

    private const double NonTextContrast = 3;

    public static string FreeFor(ReservedFor action) => $"free for {action}";

    public static string Holding(string textKey) => Texts.Of(textKey);

    private readonly PageCore core;

    internal PhoneBars(PageCore core) => this.core = core;

    public async Task BarShouldBeOneTouchTargetHighAsync(string bar, string touchTargetToken)
    {
        var height = await this.core.Page.EvaluateAsync<BarHeight>(OutlinePageScripts.HeightOfBar, new { bar, touchTarget = touchTargetToken });
        height.Shown.ShouldBeLessThanOrEqualTo(height.TouchTargetWithDivider + PageCore.SubPixel);
    }

    public async Task BarShouldShowEqualSlotsThenEndButtonAsync(string bar, params string[] slots)
    {
        var shown = await this.SlotsOfAsync(bar);
        shown.Select(slot => slot.Name).ShouldBe(slots);
        var widths = shown.SkipLast(1).Select(slot => slot.Width).ToList();
        widths.ShouldAllBe(width => Math.Abs(width - widths[0]) < SameWidth);
    }

    public async Task EndButtonShouldSitWholeAtTheThumbsEndAsync(string bar)
    {
        var endButton = await this.core.Page.EvaluateAsync<EndButton>(OutlinePageScripts.EndButtonOfBar, bar);
        endButton.Gap.ShouldBe(0, PageCore.SubPixel);
        endButton.IsWhole.ShouldBeTrue();
    }

    public async Task BarShouldFitWithoutScrollingAsync(string bar)
    {
        var overflow = await this.core.Page.EvaluateAsync<SidewaysOverflow>(OutlinePageScripts.SidewaysOverflow, bar);
        overflow.Page.ShouldBe(0, PageCore.SubPixel);
        overflow.Bar.ShouldBe(0, PageCore.SubPixel);
    }

    public async Task AddHereIconShouldBeAtLeastItsTokenSizeAsync()
    {
        var icon = await this.AddHereIconAsync();
        icon.Size.ShouldBeGreaterThanOrEqualTo(icon.TokenSize - PageCore.SubPixel);
        icon.IsInside.ShouldBeTrue();
    }

    public async Task AddHereIconShouldBeAnIconOfItsTokenSizeAsync()
    {
        var icon = await this.AddHereIconAsync();
        icon.Size.ShouldBeGreaterThanOrEqualTo(icon.TokenSize - PageCore.SubPixel);
        icon.Stroke.ShouldBe(await this.StemOfTitleTextAsync(), QuarterPixel);
        icon.IsInside.ShouldBeTrue();
    }

    public async Task EveryBarIconShouldMatchThePlusAsync(string bar)
    {
        var icons = await this.core.Page.EvaluateAsync<IconBox[]>(OutlinePageScripts.IconsOfBar, new { bar, iconId = TestIds.BarIcon });
        icons.ShouldNotBeEmpty();
        icons.ShouldAllBe(icon => icon.IsIcon);
        icons.ShouldAllBe(icon => Math.Abs(icon.Width - icon.TokenSize) < PageCore.SubPixel && Math.Abs(icon.Height - icon.TokenSize) < PageCore.SubPixel);
        var stem = await this.StemOfTitleTextAsync();
        icons.ShouldAllBe(icon => Math.Abs(icon.Stroke - icon.TokenStroke) < PageCore.SubPixel && Math.Abs(icon.Stroke - stem) <= QuarterPixel);
        icons.ShouldAllBe(icon => Math.Abs(icon.Middle - icons[0].Middle) < PageCore.SubPixel);
    }

    public async Task EveryBarIconShouldBeDrawnInAsync(string bar, string colourToken) =>
        await this.EveryIconShouldBeDrawnInAsync(bar, bar, colourToken);

    public async Task IconOfMoreShouldBeDrawnInAsync(string colourToken) =>
        await this.EveryIconShouldBeDrawnInAsync(TestIds.BottomBar, TestIds.More, colourToken);

    public async Task AddHereLabelShouldStayOnOneLineAndWholeAsync()
    {
        var label = await this.core.Page.EvaluateAsync<LabelInBar>(
            OutlinePageScripts.LabelInItsBar,
            new { labelId = TestIds.BarLabel, bars = new[] { TestIds.BottomBar } });
        label.Lines.ShouldBe(1);
        label.IsWhole.ShouldBeTrue();
    }

    public async Task ButtonsShouldBeAtLeastAsync(string bar, double pixels)
    {
        var buttons = (await this.SlotsOfAsync(bar)).Where(slot => slot.IsButton).ToList();
        buttons.ShouldNotBeEmpty();
        buttons.ShouldAllBe(button => button.Width >= pixels && button.Height >= pixels);
    }

    private async Task EveryIconShouldBeDrawnInAsync(string bar, string part, string colourToken)
    {
        var colours = await this.core.Page.EvaluateAsync<IconColours>(
            OutlinePageScripts.IconColoursOfBar,
            new { bar, part, iconId = TestIds.BarIcon, colourToken });
        colours.Icons.ShouldNotBeEmpty();
        colours.Icons.ShouldAllBe(icon => icon.SequenceEqual(colours.Token));
        Contrast.Between(colours.Token, colours.Bar).ShouldBeGreaterThanOrEqualTo(NonTextContrast);
    }

    private async Task<double> StemOfTitleTextAsync() =>
        await this.core.Page.EvaluateAsync<double>(OutlinePageScripts.StemOfText, TestIds.ItemTitle);

    private async Task<EndIcon> AddHereIconAsync() =>
        await this.core.Page.EvaluateAsync<EndIcon>(OutlinePageScripts.IconOfEndButton, new { bar = TestIds.BottomBar, iconId = TestIds.BarIcon });

    private async Task<Slot[]> SlotsOfAsync(string bar) =>
        await this.core.Page.EvaluateAsync<Slot[]>(OutlinePageScripts.SlotsOfBar, bar);

    private sealed record Slot
    {
        public string? ReservedFor { get; init; }

        public bool IsButton { get; init; }

        public string Label { get; init; } = "";

        public double Width { get; init; }

        public double Height { get; init; }

        public string Name => this.ReservedFor is { } action ? FreeFor(Enum.Parse<ReservedFor>(action))
            : this.IsButton ? this.Label
            : EmptySlot;
    }

    private sealed record BarHeight
    {
        public double Shown { get; init; }

        public double TouchTargetWithDivider { get; init; }
    }

    private sealed record EndButton
    {
        public double Gap { get; init; }

        public bool IsWhole { get; init; }
    }

    private sealed record SidewaysOverflow
    {
        public double Page { get; init; }

        public double Bar { get; init; }
    }

    private sealed record EndIcon
    {
        public double Size { get; init; }

        public double TokenSize { get; init; }

        public double Stroke { get; init; }

        public bool IsInside { get; init; }
    }

    private sealed record LabelInBar
    {
        public int Lines { get; init; }

        public bool IsWhole { get; init; }
    }

    private sealed record IconBox
    {
        public bool IsIcon { get; init; }

        public double Width { get; init; }

        public double Height { get; init; }

        public double Stroke { get; init; }

        public double Middle { get; init; }

        public double TokenSize { get; init; }

        public double TokenStroke { get; init; }
    }

    private sealed record IconColours
    {
        public double[] Token { get; init; } = [];

        public double[] Bar { get; init; } = [];

        public double[][] Icons { get; init; } = [];
    }
}
