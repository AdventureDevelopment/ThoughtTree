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
}
