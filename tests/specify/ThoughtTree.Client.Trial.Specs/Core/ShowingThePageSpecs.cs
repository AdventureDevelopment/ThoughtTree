using LambdaTale;
using Microsoft.Playwright;
using ThoughtTree.Client.Trial.Specs.Support;

namespace ThoughtTree.Client.Trial.Specs.Core;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-064")]
[Trait("ADR", "ADR-094")]
[Collection(SharedTrialBrowser.Name)]
public sealed class ShowingThePageSpecs(TrialBrowser browser)
{
    private readonly TrialBrowser browser = browser;

    private TrialPhone phone = default!;

    [Scenario]
    [InlineData("trial-phone", "Pixel 7", ColorScheme.Light)]
    [InlineData("trial-phone", "Pixel 7", ColorScheme.Dark)]
    [InlineData("trial-tablet", "iPad (gen 7)", ColorScheme.Light)]
    [InlineData("trial-tablet", "iPad (gen 7)", ColorScheme.Dark)]
    public void D_91_A_selected_row_and_an_open_title_show_on_phone_and_tablet(string name, string device, ColorScheme colours)
    {
        "Given the page on the device"
            .x(async () => this.phone = await this.browser.OpenAsync(this.browser.Device(device, colours)));

        "When the user taps 'Maps'"
            .x(async () => await this.phone.TapAsync("Maps"));

        "Then it is selected"
            .x(async () =>
            {
                await this.phone.ShouldSelectAsync("Maps");
                await this.phone.SaveScreenshotAsync($"{name}-selected-{colours}");
            });

        "When the user taps it again"
            .x(async () => await this.phone.TapAsync("Maps"));

        "Then its title is open"
            .x(async () =>
            {
                await this.phone.ShouldWriteAsync("Maps");
                await this.phone.SaveScreenshotAsync($"{name}-writing-{colours}");
            });
    }
}
