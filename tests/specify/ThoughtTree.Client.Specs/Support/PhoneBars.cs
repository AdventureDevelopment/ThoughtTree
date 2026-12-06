using System.Text.Json;
using ThoughtTree.Client.Outline;

namespace ThoughtTree.Client.Specs.Support;

public sealed partial class Phone
{
    public const string EmptySlot = "empty";

    private const string NarrowPhone = "Galaxy S8";

    private const string NarrowPhoneInLandscape = "Galaxy S8 landscape";

    private const double SameWidth = 0.5;

    public static string FreeFor(ReservedFor action) => $"free for {action}";

    public static string Holding(string textKey) => Texts.Of(textKey);

    public static async Task<Phone> OpenNarrowAsync(BrowserFixture browser, string locale = English) =>
        await OpenAsync(browser, await browser.NewContextAsync(NarrowPhone, locale), locale);

    public static async Task<Phone> OpenInLandscapeAsync(BrowserFixture browser, string locale = English) =>
        await OpenAsync(browser, await browser.NewContextAsync(NarrowPhoneInLandscape, locale), locale);

    public static async Task<Phone> OpenTabletAsync(BrowserFixture browser, string locale = English) =>
        await OpenAsync(browser, await browser.NewContextAsync(Look.TabletInLandscape, locale), locale);

    public async Task BarShouldBeAtMostAsync(string bar, double pixels) =>
        (await this.page.GetByTestId(bar).BoundingBoxAsync())!.Height.ShouldBeLessThanOrEqualTo((float)(pixels + SubPixel));

    public async Task BarShouldShowEqualSlotsThenEndButtonAsync(string bar, params string[] slots)
    {
        var shown = await this.SlotsOfAsync(bar);
        shown.Select(slot => slot.GetProperty("name").GetString()).ShouldBe(slots);
        var widths = shown.SkipLast(1).Select(slot => slot.GetProperty("width").GetDouble()).ToList();
        widths.ShouldAllBe(width => Math.Abs(width - widths[0]) < SameWidth);
    }

    public async Task EndButtonShouldSitWholeAtTheRightEdgeAsync(string bar)
    {
        var endButton = await this.page.EvaluateAsync<JsonElement>(OutlinePageScripts.EndButtonOfBar, bar);
        endButton.GetProperty("gap").GetDouble().ShouldBe(0, SubPixel);
        endButton.GetProperty("isWhole").GetBoolean().ShouldBeTrue();
    }

    public async Task AddHereSymbolShouldBeAtLeastAsync(double pixels)
    {
        var symbol = await this.page.EvaluateAsync<JsonElement>(OutlinePageScripts.SymbolInItsButton, TestIds.BarSymbol);
        symbol.GetProperty("size").GetDouble().ShouldBeGreaterThanOrEqualTo(pixels);
        symbol.GetProperty("isInside").GetBoolean().ShouldBeTrue();
    }

    public async Task ButtonsShouldBeAtLeastAsync(string bar, double pixels)
    {
        var buttons = (await this.SlotsOfAsync(bar)).Where(slot => slot.GetProperty("isButton").GetBoolean()).ToList();
        buttons.ShouldNotBeEmpty();
        buttons.ShouldAllBe(button => button.GetProperty("width").GetDouble() >= pixels && button.GetProperty("height").GetDouble() >= pixels);
    }

    private async Task<List<JsonElement>> SlotsOfAsync(string bar) =>
        [.. (await this.page.EvaluateAsync<JsonElement>(OutlinePageScripts.SlotsOfBar, bar)).EnumerateArray()];
}
