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
                await phone.TapCaptureAsync();
                await phone.TypeAsync("Call Anna");
            })
            .Teardown(async () => await phone.CloseAsync());

        "When the user presses Escape"
            .x(async () => await phone.PressAsync("Escape"));

        "Then the sheet is closed and 'Call Anna' is in the inbox"
            .x(async () =>
            {
                await phone.ShouldShowNoCaptureSheetAsync();
                await phone.ShouldShowUnderAsync(Texts.Of(OutlineTexts.Inbox), "Call Anna");
            });

        "And a message says that one item went into the inbox"
            .x(async () => await phone.ShouldAnnounceAsync(Texts.CapturedIntoTheInbox(1)));
    }

    [Scenario]
    public void D_87_The_devices_back_closes_the_sheet_on_a_Focus_page_and_the_page_stays()
    {
        Phone phone = default!;

        "Given Focus on 'Ideas'"
            .x(async () =>
            {
                phone = await Phone.OpenAsync(browser);
                await phone.WriteAsync("Ideas");
                await phone.FocusOnAsync("Ideas");
            })
            .Teardown(async () => await phone.CloseAsync());

        "When the user taps the capture button and types 'Call Anna'"
            .x(async () =>
            {
                await phone.TapCaptureAsync();
                await phone.TypeAsync("Call Anna");
            });

        "Then the sheet stays open with 'Call Anna' typed"
            .x(async () => await phone.ShouldTypeInTheCaptureSheetAsync("Call Anna"));

        "When the user goes back with the browser"
            .x(async () => await phone.GoBackInTheBrowserAsync());

        "Then the sheet is closed and Focus on 'Ideas' stays"
            .x(async () =>
            {
                await phone.ShouldShowNoCaptureSheetAsync();
                await phone.ShouldShowFocusOnAsync("Ideas");
            });

        "And a message says that one item went into the inbox"
            .x(async () => await phone.ShouldAnnounceAsync(Texts.CapturedIntoTheInbox(1)));
    }

    [Scenario]
    public void D_87_The_devices_back_closes_the_sheet_on_the_outline_and_keeps_the_typed_item()
    {
        Phone phone = default!;

        "Given the capture sheet open on the outline with 'Call Anna' typed"
            .x(async () =>
            {
                phone = await Phone.OpenAsync(browser);
                await phone.TapCaptureAsync();
                await phone.TypeAsync("Call Anna");
            })
            .Teardown(async () => await phone.CloseAsync());

        "When the user goes back with the browser"
            .x(async () => await phone.GoBackInTheBrowserAsync());

        "Then the sheet is closed and 'Call Anna' is in the inbox on the outline"
            .x(async () =>
            {
                await phone.ShouldShowNoCaptureSheetAsync();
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
                await phone.FocusOnAsync("Ideas");
                await phone.TapCaptureAsync();
                await phone.TypeAsync("Call Anna");
            })
            .Teardown(async () => await phone.CloseAsync());

        "When the user taps Close"
            .x(async () => await phone.TapCloseInTheCaptureSheetAsync());

        "Then the sheet is closed and Focus on 'Ideas' stays"
            .x(async () =>
            {
                await phone.ShouldShowNoCaptureSheetAsync();
                await phone.ShouldShowFocusOnAsync("Ideas");
            });

        "When the user goes back with the browser"
            .x(async () => await phone.GoBackInTheBrowserAsync());

        "Then the outline shows"
            .x(async () => await phone.ShouldShowTheOutlineAsync());
    }

    [Scenario]
    public void D_203_Going_forward_after_back_closed_the_sheet_opens_an_empty_sheet()
    {
        Phone phone = default!;

        "Given Focus on 'Ideas' and the sheet closed by going back after 'Call Anna' was typed"
            .x(async () =>
            {
                phone = await Phone.OpenAsync(browser);
                await phone.WriteAsync("Ideas");
                await phone.FocusOnAsync("Ideas");
                await phone.TapCaptureAsync();
                await phone.TypeAsync("Call Anna");
                await phone.GoBackInTheBrowserAsync();
                await phone.ShouldShowNoCaptureSheetAsync();
            })
            .Teardown(async () => await phone.CloseAsync());

        "When the user goes forward with the browser"
            .x(async () => await phone.GoForwardInTheBrowserAsync());

        "Then the sheet is open with an empty line being typed"
            .x(async () => await phone.ShouldTypeInTheCaptureSheetAsync(""));

        "And Focus on 'Ideas' stays beneath it"
            .x(async () => await phone.ShouldShowFocusOnAsync("Ideas"));
    }

    [Scenario]
    public void D_203_A_reload_on_the_sheets_entry_opens_no_sheet()
    {
        Phone phone = default!;

        "Given the capture sheet open on the outline"
            .x(async () =>
            {
                phone = await Phone.OpenAsync(browser);
                await phone.TapCaptureAsync();
            })
            .Teardown(async () => await phone.CloseAsync());

        "When the user reloads the app"
            .x(async () => await phone.ReloadAsync());

        "Then no sheet is open"
            .x(async () => await phone.ShouldShowNoCaptureSheetAsync());

        "When the user goes back with the browser"
            .x(async () => await phone.GoBackInTheBrowserAsync());

        "Then the app has left the sheet's entry, so back leaves the app"
            .x(async () => await phone.ShouldShowNoAppAsync());
    }
}
