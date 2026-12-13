using LambdaTale;
using ThoughtTree.Client.Specs.Support;

namespace ThoughtTree.Client.Specs.Capture;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-064")]
[Trait("ADR", "ADR-066")]
[Collection(SharedBrowser.Name)]
public sealed class GoingForwardScreenSpecs(BrowserFixture browser)
{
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
}
