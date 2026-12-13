using LambdaTale;
using ThoughtTree.Client.Outline;
using ThoughtTree.Client.Specs.Support;

namespace ThoughtTree.Client.Specs.Capture;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-064")]
[Trait("ADR", "ADR-066")]
[Collection(SharedBrowser.Name)]
public sealed class ClosingTheCaptureSheetScreenSpecs(BrowserFixture browser)
{
    [Scenario]
    public void D_87_Escape_closes_the_capture_sheet_and_keeps_the_typed_item()
    {
        Phone phone = default!;

        "Given the capture sheet open with 'Call Anna' typed"
            .x(async () =>
            {
                phone = await Phone.OpenAsync(browser);
                await phone.Capture.TapCaptureAsync();
                await phone.TypeAsync("Call Anna");
            })
            .Teardown(async () => await phone.CloseAsync());

        "When the user presses Escape"
            .x(async () => await phone.PressAsync("Escape"));

        "Then the sheet is closed and 'Call Anna' is in the inbox"
            .x(async () =>
            {
                await phone.Capture.ShouldShowNoCaptureSheetAsync();
                await phone.ShouldShowUnderAsync(Texts.Of(OutlineTexts.Inbox), "Call Anna");
            });

        "And a message says that one item went into the inbox"
            .x(async () => await phone.Messages.ShouldAnnounceAsync(Texts.CapturedIntoTheInbox(1)));
    }

    [Scenario]
    public void D_87_The_devices_back_closes_the_sheet_on_a_Focus_page_and_the_page_stays()
    {
        Phone phone = default!;

        "Given Focus on 'Ideas' and the capture sheet with 'Call Anna' typed"
            .x(async () =>
            {
                phone = await Phone.OpenAsync(browser);
                await phone.WriteAsync("Ideas");
                await phone.Focus.FocusOnAsync("Ideas");
                await phone.Capture.TapCaptureAsync();
                await phone.TypeAsync("Call Anna");
            })
            .Teardown(async () => await phone.CloseAsync());

        "When the user goes back with the browser"
            .x(async () => await phone.GoBackInTheBrowserAsync());

        "Then the sheet is closed and Focus on 'Ideas' stays"
            .x(async () =>
            {
                await phone.Capture.ShouldShowNoCaptureSheetAsync();
                await phone.Focus.ShouldShowFocusOnAsync("Ideas");
            });

        "And a message says that one item went into the inbox"
            .x(async () => await phone.Messages.ShouldAnnounceAsync(Texts.CapturedIntoTheInbox(1)));
    }

    [Scenario]
    public void D_87_The_devices_back_closes_the_sheet_on_the_outline_and_keeps_the_typed_item()
    {
        Phone phone = default!;

        "Given the capture sheet open on the outline with 'Call Anna' typed"
            .x(async () =>
            {
                phone = await Phone.OpenAsync(browser);
                await phone.Capture.TapCaptureAsync();
                await phone.TypeAsync("Call Anna");
            })
            .Teardown(async () => await phone.CloseAsync());

        "When the user goes back with the browser"
            .x(async () => await phone.GoBackInTheBrowserAsync());

        "Then the sheet is closed and 'Call Anna' is in the inbox on the outline"
            .x(async () =>
            {
                await phone.Capture.ShouldShowNoCaptureSheetAsync();
                await phone.ShouldShowUnderAsync(Texts.Of(OutlineTexts.Inbox), "Call Anna");
            });
    }

    [Scenario]
    public void D_87_After_Close_the_Focus_page_stays_and_the_next_back_returns_to_the_outline()
    {
        Phone phone = default!;

        "Given Focus on 'Ideas' and the capture sheet with 'Call Anna' typed"
            .x(async () =>
            {
                phone = await Phone.OpenAsync(browser);
                await phone.WriteAsync("Ideas");
                await phone.Focus.FocusOnAsync("Ideas");
                await phone.Capture.TapCaptureAsync();
                await phone.TypeAsync("Call Anna");
            })
            .Teardown(async () => await phone.CloseAsync());

        "When the user taps Close"
            .x(async () => await phone.Capture.TapCloseInTheCaptureSheetAsync());

        "Then the sheet is closed and Focus on 'Ideas' stays"
            .x(async () =>
            {
                await phone.Capture.ShouldShowNoCaptureSheetAsync();
                await phone.Focus.ShouldShowFocusOnAsync("Ideas");
            });

        "When the user goes back with the browser"
            .x(async () => await phone.GoBackInTheBrowserAsync());

        "Then the outline shows"
            .x(async () => await phone.ShouldShowTheOutlineAsync());
    }
}
