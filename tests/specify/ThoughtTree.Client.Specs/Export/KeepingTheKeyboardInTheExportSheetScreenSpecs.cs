using LambdaTale;
using ThoughtTree.Client.Specs.Support;

namespace ThoughtTree.Client.Specs.Export;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-033")]
[Collection(SharedBrowser.Name)]
public sealed class KeepingTheKeyboardInTheExportSheetScreenSpecs(BrowserFixture browser)
{
    [Scenario]
    public void D_209_Tab_after_the_last_control_goes_to_the_first()
    {
        Phone phone = default!;
        PhoneExport export = default!;

        "Given the export of 'Ideas' open on a tablet with the keyboard on its last control"
            .x(async () =>
            {
                (phone, export) = await OpenExportOfIdeasAsync(browser);
                await export.MoveTheKeyboardToExportAsync();
            })
            .Teardown(async () => await phone.CloseAsync());

        "When the user presses Tab"
            .x(async () => await phone.PressAsync("Tab"));

        "Then the keyboard is on Close"
            .x(async () => await export.ShouldHaveTheKeyboardOnCloseAsync());
    }

    [Scenario]
    public void D_209_Shift_Tab_before_the_first_control_goes_to_the_last()
    {
        Phone phone = default!;
        PhoneExport export = default!;

        "Given the export of 'Ideas' open on a tablet with the keyboard on its first control"
            .x(async () =>
            {
                (phone, export) = await OpenExportOfIdeasAsync(browser);
                await phone.PressAsync("Tab");
                await export.ShouldHaveTheKeyboardOnCloseAsync();
            })
            .Teardown(async () => await phone.CloseAsync());

        "When the user presses Shift+Tab"
            .x(async () => await phone.PressAsync("Shift+Tab"));

        "Then the keyboard is on Export unencrypted"
            .x(async () => await export.ShouldHaveTheKeyboardOnExportAsync());
    }

    [Scenario]
    public void D_209_Shift_Tab_on_the_sheet_that_has_just_opened_goes_to_the_last_control()
    {
        Phone phone = default!;
        PhoneExport export = default!;

        "Given the export of 'Ideas' that has just opened on a tablet"
            .x(async () => (phone, export) = await OpenExportOfIdeasAsync(browser))
            .Teardown(async () => await phone.CloseAsync());

        "When the user presses Shift+Tab"
            .x(async () => await phone.PressAsync("Shift+Tab"));

        "Then the keyboard is on Export unencrypted"
            .x(async () => await export.ShouldHaveTheKeyboardOnExportAsync());
    }

    [Scenario]
    public void D_209_While_the_sheet_is_open_nothing_behind_it_takes_the_keyboard()
    {
        Phone phone = default!;
        PhoneExport export = default!;

        "When the export of 'Ideas' opens on a tablet"
            .x(async () => (phone, export) = await OpenExportOfIdeasAsync(browser))
            .Teardown(async () => await phone.CloseAsync());

        "Then no control of the page behind it can take the keyboard"
            .x(async () => await export.ShouldKeepThePageBehindOutOfReachAsync());
    }

    private static async Task<(Phone Phone, PhoneExport Export)> OpenExportOfIdeasAsync(BrowserFixture browser)
    {
        var phone = await Phone.OpenTabletWithAHardwareKeyboardAsync(browser);
        var export = new PhoneExport(phone);
        await phone.WriteAsync("Ideas");
        await export.OpenExportOfAsync("Ideas");
        return (phone, export);
    }
}
