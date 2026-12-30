using LambdaTale;
using ThoughtTree.Client.Specs.Support;

namespace ThoughtTree.Client.Specs.Export;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-033")]
[Trait("ADR", "ADR-064")]
[Collection(SharedBrowser.Name)]
public sealed class ClosingTheExportSheetScreenSpecs(BrowserFixture browser)
{
    [Scenario]
    public void D_180_Escape_closes_the_sheet_and_returns_to_the_line()
    {
        Phone phone = default!;
        PhoneExport export = default!;

        "Given the export of 'Ideas' open on a phone"
            .x(async () => (phone, export) = await OpenExportOfIdeasAsync(browser))
            .Teardown(async () => await phone.CloseAsync());

        "When the user presses Escape"
            .x(async () => await phone.PressAsync("Escape"));

        "Then the sheet is closed with 'Ideas' focused"
            .x(async () =>
            {
                await export.ShouldShowNoSheetAsync();
                await phone.ShouldSelectAndFocusAsync("Ideas");
            });
    }

    [Scenario]
    public void D_180_Tapping_Close_closes_the_sheet()
    {
        Phone phone = default!;
        PhoneExport export = default!;

        "Given the export of 'Ideas' open on a phone"
            .x(async () => (phone, export) = await OpenExportOfIdeasAsync(browser))
            .Teardown(async () => await phone.CloseAsync());

        "When the user taps Close"
            .x(async () => await export.TapCloseAsync());

        "Then the sheet is closed"
            .x(async () => await export.ShouldShowNoSheetAsync());
    }

    [Scenario]
    public void D_180_The_devices_back_closes_the_sheet_and_going_forward_opens_no_sheet()
    {
        Phone phone = default!;
        PhoneExport export = default!;

        "Given the export of 'Ideas' open on a phone"
            .x(async () => (phone, export) = await OpenExportOfIdeasAsync(browser))
            .Teardown(async () => await phone.CloseAsync());

        "When the user goes back with the device"
            .x(async () => await phone.GoBackInTheBrowserAsync());

        "Then the sheet is closed and the outline still shows 'Ideas' selected"
            .x(async () =>
            {
                await export.ShouldShowNoSheetAsync();
                await phone.ShouldSelectAndFocusAsync("Ideas");
            });

        "When the user goes forward with the browser"
            .x(async () => await phone.GoForwardInTheBrowserAsync());

        "Then neither the export sheet nor the capture sheet opens"
            .x(async () =>
            {
                await export.ShouldShowNoSheetAsync();
                await phone.Capture.ShouldShowNoCaptureSheetAsync();
            });
    }

    [Scenario]
    public void D_180_In_Focus_the_devices_back_closes_the_sheet_and_keeps_the_page()
    {
        Phone phone = default!;
        PhoneExport export = default!;

        "Given Focus on 'Ideas' with the export of 'Draft' inside it open on a phone"
            .x(async () =>
            {
                phone = await Phone.OpenAsync(browser);
                export = new PhoneExport(phone);
                await phone.WriteAsync("Ideas", "  Draft");
                await phone.Focus.FocusOnAsync("Ideas");
                await phone.PressAsync("Escape");
                await export.OpenExportOfAsync("Draft");
            })
            .Teardown(async () => await phone.CloseAsync());

        "When the user goes back with the device"
            .x(async () => await phone.GoBackInTheBrowserAsync());

        "Then the sheet is closed and the page still shows 'Ideas'"
            .x(async () =>
            {
                await export.ShouldShowNoSheetAsync();
                await phone.Focus.ShouldShowFocusOnAsync("Ideas");
            });
    }

    private static async Task<(Phone Phone, PhoneExport Export)> OpenExportOfIdeasAsync(BrowserFixture browser)
    {
        var phone = await Phone.OpenAsync(browser);
        var export = new PhoneExport(phone);
        await phone.WriteAsync("Ideas");
        await export.OpenExportOfAsync("Ideas");
        return (phone, export);
    }
}
