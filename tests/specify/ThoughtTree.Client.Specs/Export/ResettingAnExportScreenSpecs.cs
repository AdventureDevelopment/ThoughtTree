using LambdaTale;
using ThoughtTree.Client.Specs.Support;

namespace ThoughtTree.Client.Specs.Export;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-034")]
[Collection(SharedBrowser.Name)]
public sealed class ResettingAnExportScreenSpecs(BrowserFixture browser)
{
    private const string Reading = "Reading list";

    [Scenario]
    public void Resetting_takes_the_message_of_the_run_before_away()
    {
        Phone phone = default!;

        "Given the message about an export showing on a phone"
            .x(async () =>
            {
                phone = await Phone.OpenWithTreeAsync(browser, Reading);
                var export = new PhoneExport(phone);
                await export.ExportForTheFirstTimeAsync(Reading);
                await export.ShouldAnnounceTheFileAsync("Reading-list-UNENCRYPTED.md", 1);
            })
            .Teardown(async () => await phone.CloseAsync());

        "When the spec resets the app"
            .x(async () => await phone.ResetAsync());

        "Then no message shows"
            .x(async () => await phone.Messages.ShouldShowNoMessageAsync());
    }

    [Scenario]
    public void Resetting_takes_the_open_sheet_of_the_run_before_away()
    {
        Phone phone = default!;
        PhoneExport export = default!;

        "Given the export of 'Reading list' open on a phone"
            .x(async () =>
            {
                phone = await Phone.OpenWithTreeAsync(browser, Reading);
                export = new PhoneExport(phone);
                await export.OpenExportOfAsync(Reading);
            })
            .Teardown(async () => await phone.CloseAsync());

        "When the spec resets the app"
            .x(async () => await phone.ResetAsync());

        "Then no sheet is open"
            .x(async () => await export.ShouldShowNoSheetAsync());
    }
}
