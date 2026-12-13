using System.Globalization;
using Microsoft.Playwright;

namespace ThoughtTree.Client.Specs.Support;

public sealed partial class Phone
{
    public static async Task<Phone> OpenWithTreeAsync(BrowserFixture browser, string tree) =>
        await OpenAsync(browser, Devices.WidePhone, Locales.English, ColorScheme.Light, PageSettings.Default, tree);

    public async Task LoadAsync(string tree) => await this.StartAgainWithAsync(tree);

    public async Task ResetAsync() => await this.StartAgainWithAsync(null);

    public async Task AdvanceTimeAsync(TimeSpan time) =>
        await this.page.EvaluateAsync(OutlinePageScripts.AdvanceTime, time.TotalSeconds);

    public async Task ShouldKeepTimeAsync(DateTimeOffset expected) =>
        DateTimeOffset.Parse(await this.page.EvaluateAsync<string>(OutlinePageScripts.TimeNow), CultureInfo.InvariantCulture).ShouldBe(expected);

    public static async Task<Phone> OpenWithNoHistoryAsync(BrowserFixture browser) =>
        await OpenOnAsync(browser, await browser.LendFreshPageAsync(SetupOf(Devices.WidePhone, Locales.English, ColorScheme.Light, PageSettings.Default)), Locales.English, null);

    private async Task StartAgainWithAsync(string? tree)
    {
        await this.page.EvaluateAsync(OutlinePageScripts.StartAgainWith, new { tree });
        await this.WaitUntilStartedAsync();
    }

    private async Task TapThenWaitForNextFrameAsync(ILocator target, LocatorTapOptions? options = null)
    {
        await target.TapAsync(options);
        await this.WaitForNextFrameAsync();
    }

    private async Task WaitForNextFrameAsync() => await this.page.EvaluateAsync(OutlinePageScripts.AfterNextFrame);
}
