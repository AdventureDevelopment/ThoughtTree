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

    public static async Task<Phone> OpenNarrowAsync(BrowserFixture browser) =>
        await OpenAsync(browser, await browser.NewContextAsync(NarrowPhone, "en-US"));

    public static async Task<Phone> OpenInLandscapeAsync(BrowserFixture browser) =>
        await OpenAsync(browser, await browser.NewContextAsync(NarrowPhoneInLandscape, "en-US"));

    public static async Task<Phone> OpenTabletAsync(BrowserFixture browser) =>
        await OpenAsync(browser, await browser.NewContextAsync(Look.TabletInLandscape, "en-US"));

    public async Task BarShouldBeAtMostAsync(string bar, double pixels) =>
        (await this.page.GetByTestId(bar).BoundingBoxAsync())!.Height.ShouldBeLessThanOrEqualTo((float)(pixels + SubPixel));

    public async Task BarShouldShowEqualSlotsAsync(string bar, params string[] slots)
    {
        var shown = await this.SlotsOfAsync(bar);
        shown.Select(slot => slot.GetProperty("name").GetString()).ShouldBe(slots);
        var widths = shown.Select(slot => slot.GetProperty("width").GetDouble()).ToList();
        widths.ShouldAllBe(width => Math.Abs(width - widths[0]) < SameWidth);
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
