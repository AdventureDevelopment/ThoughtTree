using LambdaTale;
using ThoughtTree.Client.Specs.Support;

namespace ThoughtTree.Client.Specs.Capture;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-064")]
[Trait("ADR", "ADR-094")]
[Collection(SharedBrowser.Name)]
public sealed class CaptureScreenshotSpecs(BrowserFixture browser)
{
    [Scenario]
    public void D_18_D_102_The_capture_sheet_is_saved_as_screenshots_on_phone_and_tablet_in_light_and_dark()
    {
        EveryLook screens = default!;

        "Given the app open on phone and tablet, in light and dark"
            .x(async () => screens = await EveryLook.OpenAsync(browser))
            .Teardown(async () => await screens.CloseAsync());

        "When the user taps the capture button, captures 'Call Anna' and types 'Buy tickets'"
            .x(async () => await screens.DoAsync(async phone =>
            {
                await phone.Capture.TapCaptureAsync();
                await phone.TypeAsync("Call Anna");
                await phone.PressAsync("Enter");
                await phone.TypeAsync("Buy tickets");
            }));

        "Then each sheet shows 'Call Anna' as captured"
            .x(async () => await screens.DoAsync(phone => phone.Capture.ShouldShowCapturedItemsAsync("Call Anna")));

        "And each screen is saved as a screenshot"
            .x(async () => await screens.SaveScreenshotsAsync("capture-sheet"));
    }

    [Scenario]
    public void D_203_The_message_after_capturing_is_saved_as_screenshots_on_phone_and_tablet_in_light_and_dark()
    {
        EveryLook screens = default!;

        "Given the app open on phone and tablet, in light and dark, with messages shown for an hour"
            .x(async () => screens = await EveryLook.OpenAsync(browser, PageSettings.WithMessageTime(TimeSpan.FromHours(1))))
            .Teardown(async () => await screens.CloseAsync());

        "When the user captures 'Call Anna' and closes the sheet"
            .x(async () => await screens.DoAsync(async phone =>
            {
                await phone.Capture.TapCaptureAsync();
                await phone.TypeAsync("Call Anna");
                await phone.Capture.TapCloseInTheCaptureSheetAsync();
            }));

        "Then each screen says that one item went into the inbox"
            .x(async () => await screens.DoAsync(phone => phone.Messages.ShouldAnnounceAsync(Texts.CapturedIntoTheInbox(1))));

        "And each screen is saved as a screenshot"
            .x(async () => await screens.SaveScreenshotsWithRunningAnimationsAsync("capture-message"));
    }
}
