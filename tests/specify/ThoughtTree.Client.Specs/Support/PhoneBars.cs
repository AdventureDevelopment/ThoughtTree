using System.Text.Json;
using ThoughtTree.Client.Outline;

namespace ThoughtTree.Client.Specs.Support;

public sealed partial class Phone
{
    public const string EmptySlot = "empty";

    private const string NarrowPhone = "Galaxy S8";

    private const double SameWidth = 0.5;

    private const string SlotsScript = """
        bar => [...document.querySelector(`[data-testid="${bar}"]`).children].map(slot => {
            const shownText = [...slot.childNodes]
                .filter(part => part.nodeType === Node.TEXT_NODE || (part.nodeType === Node.ELEMENT_NODE && part.getAttribute('aria-hidden') !== 'true'))
                .map(part => part.textContent)
                .join('')
                .trim();
            const box = slot.getBoundingClientRect();
            return {
                name: slot.dataset.reservedFor ? `free for ${slot.dataset.reservedFor}`
                    : slot.tagName === 'BUTTON' ? (slot.getAttribute('aria-label') ?? shownText)
                    : 'empty',
                isButton: slot.tagName === 'BUTTON',
                width: box.width,
                height: box.height,
            };
        })
        """;

    public static string FreeFor(ReservedFor action) => $"free for {action}";

    public static string Holding(string textKey) => Texts.Of(textKey);

    public static async Task<Phone> OpenNarrowAsync(BrowserFixture browser) =>
        await OpenAsync(browser, await browser.NewContextAsync(NarrowPhone, "en-US"));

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
        [.. (await this.page.EvaluateAsync<JsonElement>(SlotsScript, bar)).EnumerateArray()];
}
