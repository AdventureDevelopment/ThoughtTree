using LambdaTale;
using ThoughtTree.Client.Specs.Support;

namespace ThoughtTree.Client.Specs.Capture;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-064")]
[Trait("ADR", "ADR-066")]
[Collection(SharedBrowser.Name)]
public sealed class ReloadingScreenSpecs(BrowserFixture browser)
{
    [Scenario]
    public void D_203_A_reload_on_the_sheets_entry_opens_no_sheet()
    {
        Phone phone = default!;

        "Given the capture sheet open on the outline"
            .x(async () =>
            {
                phone = await Phone.OpenWithNoHistoryAsync(browser);
                await phone.Capture.TapCaptureAsync();
            })
            .Teardown(async () => await phone.CloseAsync());

        "When the user reloads the app"
            .x(async () => await phone.ReloadAsync());

        "Then no sheet is open"
            .x(async () => await phone.Capture.ShouldShowNoCaptureSheetAsync());

        "When the user goes back with the browser"
            .x(async () => await phone.GoBackInTheBrowserAsync());

        "Then the app has left the sheet's entry, so back leaves the app"
            .x(async () => await phone.ShouldShowNoAppAsync());
    }
}
