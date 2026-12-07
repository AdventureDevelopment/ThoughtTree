using System.Text.Json;
using ThoughtTree.Client.Outline;

namespace ThoughtTree.Client.Specs.Support;

public sealed partial class Phone
{
    public const string EmptySlot = "empty";

    public const string WidePhone = "Pixel 7";

    public const string NarrowPhone = "Galaxy S8";

    public const string SmallestPhone = "iPhone SE";

    private const double QuarterPixel = 0.25;

    private const string NarrowPhoneInLandscape = "Galaxy S8 landscape";

    private const double SameWidth = 0.5;

    private const double NonTextContrast = 3;

    public static string FreeFor(ReservedFor action) => $"free for {action}";

    public static string Holding(string textKey) => Texts.Of(textKey);

    public static async Task<Phone> OpenNarrowAsync(BrowserFixture browser, string locale = English) =>
        await OpenAsync(browser, await browser.NewContextAsync(NarrowPhone, locale), locale);

    public static async Task<Phone> OpenInLandscapeAsync(BrowserFixture browser, string locale = English) =>
        await OpenAsync(browser, await browser.NewContextAsync(NarrowPhoneInLandscape, locale), locale);

    public static async Task<Phone> OpenOnAsync(BrowserFixture browser, string device, string locale) =>
        await OpenAsync(browser, await browser.NewContextAsync(device, locale), locale);

    public static async Task<Phone> OpenTabletAsync(BrowserFixture browser, string locale = English) =>
        await OpenAsync(browser, await browser.NewContextAsync(Look.TabletInLandscape, locale), locale);

    public static async Task<Phone> OpenWithTextSizeAsync(BrowserFixture browser, string device, string locale, int textSizePercent)
    {
        var context = await browser.NewContextAsync(device, locale);
        await context.AddInitScriptAsync(OutlinePageScripts.RootTextSizeOf(textSizePercent));
        return await OpenAsync(browser, context, locale);
    }

    public async Task BarShouldBeAtMostAsync(string bar, double pixels) =>
        (await this.page.GetByTestId(bar).BoundingBoxAsync())!.Height.ShouldBeLessThanOrEqualTo((float)(pixels + SubPixel));

    public async Task BarShouldShowEqualSlotsThenEndButtonAsync(string bar, params string[] slots)
    {
        var shown = await this.SlotsOfAsync(bar);
        shown.Select(slot => slot.GetProperty("name").GetString()).ShouldBe(slots);
        var widths = shown.SkipLast(1).Select(slot => slot.GetProperty("width").GetDouble()).ToList();
        widths.ShouldAllBe(width => Math.Abs(width - widths[0]) < SameWidth);
    }

    public async Task EndButtonShouldSitWholeAtTheThumbsEndAsync(string bar)
    {
        var endButton = await this.page.EvaluateAsync<JsonElement>(OutlinePageScripts.EndButtonOfBar, bar);
        endButton.GetProperty("gap").GetDouble().ShouldBe(0, SubPixel);
        endButton.GetProperty("isWhole").GetBoolean().ShouldBeTrue();
    }

    public async Task BarShouldFitWithoutScrollingAsync(string bar)
    {
        var overflow = await this.page.EvaluateAsync<JsonElement>(OutlinePageScripts.SidewaysOverflow, bar);
        overflow.GetProperty("page").GetDouble().ShouldBe(0, SubPixel);
        overflow.GetProperty("bar").GetDouble().ShouldBe(0, SubPixel);
    }

    public async Task AddHereSymbolShouldBeAtLeastAsync(double pixels)
    {
        var symbol = await this.AddHereSymbolAsync();
        symbol.GetProperty("size").GetDouble().ShouldBeGreaterThanOrEqualTo(pixels);
        symbol.GetProperty("isInside").GetBoolean().ShouldBeTrue();
    }

    public async Task AddHereSymbolShouldBeAnIconOfItsTokenSizeAsync()
    {
        var symbol = await this.AddHereSymbolAsync();
        symbol.GetProperty("size").GetDouble().ShouldBeGreaterThanOrEqualTo(symbol.GetProperty("tokenSize").GetDouble() - SubPixel);
        symbol.GetProperty("stroke").GetDouble().ShouldBe(await this.StemOfTitleTextAsync(), QuarterPixel);
        symbol.GetProperty("isInside").GetBoolean().ShouldBeTrue();
    }

    public async Task EveryBarIconShouldHaveTheTokenSizeAndLineWeightOnOneMiddleAsync(string bar)
    {
        var icons = await this.page.EvaluateAsync<BarIcon[]>(OutlinePageScripts.IconsOfBar, new { bar, symbolId = TestIds.BarSymbol });
        icons.ShouldNotBeEmpty();
        icons.ShouldAllBe(icon => icon.IsIcon);
        icons.ShouldAllBe(icon => Math.Abs(icon.Width - icon.TokenSize) < SubPixel && Math.Abs(icon.Height - icon.TokenSize) < SubPixel);
        var stem = await this.StemOfTitleTextAsync();
        icons.ShouldAllBe(icon => Math.Abs(icon.Stroke - icon.TokenStroke) < SubPixel && Math.Abs(icon.Stroke - stem) <= QuarterPixel);
        icons.ShouldAllBe(icon => Math.Abs(icon.Middle - icons[0].Middle) < SubPixel);
    }

    public async Task EveryBarIconShouldBeDrawnInAsync(string bar, string colourToken) =>
        await this.EveryIconShouldBeDrawnInAsync(bar, bar, colourToken);

    public async Task IconOfMoreShouldBeDrawnInAsync(string colourToken) =>
        await this.EveryIconShouldBeDrawnInAsync(TestIds.BottomBar, TestIds.More, colourToken);

    private async Task EveryIconShouldBeDrawnInAsync(string bar, string part, string colourToken)
    {
        var colours = await this.page.EvaluateAsync<IconColours>(
            OutlinePageScripts.IconColoursOfBar,
            new { bar, part, symbolId = TestIds.BarSymbol, colourToken });
        colours.Icons.ShouldNotBeEmpty();
        colours.Icons.ShouldAllBe(icon => icon.SequenceEqual(colours.Token));
        Contrast.Between(colours.Token, colours.Bar).ShouldBeGreaterThanOrEqualTo(NonTextContrast);
    }

    public async Task AddHereLabelShouldStayOnOneLineAndWholeAsync()
    {
        var label = await this.page.EvaluateAsync<JsonElement>(
            OutlinePageScripts.LabelInItsBar,
            new { labelId = TestIds.BarLabel, bars = new[] { TestIds.BottomBar } });
        label.GetProperty("lines").GetInt32().ShouldBe(1);
        label.GetProperty("isWhole").GetBoolean().ShouldBeTrue();
    }

    public async Task ButtonsShouldBeAtLeastAsync(string bar, double pixels)
    {
        var buttons = (await this.SlotsOfAsync(bar)).Where(slot => slot.GetProperty("isButton").GetBoolean()).ToList();
        buttons.ShouldNotBeEmpty();
        buttons.ShouldAllBe(button => button.GetProperty("width").GetDouble() >= pixels && button.GetProperty("height").GetDouble() >= pixels);
    }

    private async Task<double> StemOfTitleTextAsync() =>
        await this.page.EvaluateAsync<double>(OutlinePageScripts.StemOfText, TestIds.ItemTitle);

    private async Task<JsonElement> AddHereSymbolAsync() =>
        await this.page.EvaluateAsync<JsonElement>(OutlinePageScripts.SymbolOfEndButton, new { bar = TestIds.BottomBar, symbolId = TestIds.BarSymbol });

    private async Task<List<JsonElement>> SlotsOfAsync(string bar) =>
        [.. (await this.page.EvaluateAsync<JsonElement>(OutlinePageScripts.SlotsOfBar, bar)).EnumerateArray()];

    private sealed record BarIcon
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
