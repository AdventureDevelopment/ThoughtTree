using LambdaTale;
using ThoughtTree.Client.Specs.Support;

namespace ThoughtTree.Client.Specs.Export;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-064")]
[Trait("ADR", "ADR-094")]
[Collection(SharedBrowser.Name)]
public sealed class ExportScreenshotSpecs(BrowserFixture browser)
{
    [Scenario]
    public void D_180_The_first_export_is_saved_as_screenshots_on_phone_and_tablet_in_light_and_dark()
    {
        EveryLook screens = default!;

        "Given the app open on phone and tablet, in light and dark, with 'Ideas' and its child 'Draft'"
            .x(async () => screens = await OpenWithIdeasAsync(browser, Look.ForPullRequests))
            .Teardown(async () => await screens.CloseAsync());

        "When the user opens the export of 'Ideas'"
            .x(async () => await screens.DoAsync(phone => new PhoneExport(phone).OpenExportOfAsync("Ideas")));

        "Then each sheet shows the full warning"
            .x(async () => await screens.DoAsync(phone => new PhoneExport(phone).ShouldShowTheFullWarningAsync()));

        "And each screen is saved as a screenshot"
            .x(async () => await screens.SaveScreenshotsAsync("export-first"));
    }

    [Scenario]
    public void D_180_The_message_after_an_export_is_saved_as_screenshots_on_phone_and_tablet_in_light_and_dark()
    {
        EveryLook screens = default!;

        "Given the app open on phone and tablet, in light and dark, with 'Ideas' and its child 'Draft'"
            .x(async () => screens = await WithIdeasAsync(await EveryLook.OpenAsync(browser, PageSettings.WithMessageTime(TimeSpan.FromMinutes(1)))))
            .Teardown(async () => await screens.CloseAsync());

        "When the user exports 'Ideas'"
            .x(async () => await screens.DoAsync(phone => new PhoneExport(phone).ExportForTheFirstTimeAsync("Ideas")));

        "Then each message names the file"
            .x(async () => await screens.DoAsync(phone => new PhoneExport(phone).ShouldAnnounceTheFileAsync("Ideas-UNENCRYPTED.md", 2)));

        "And each screen is saved as a screenshot"
            .x(async () => await screens.SaveScreenshotsWithRunningAnimationsAsync("export-done"));
    }

    [Scenario]
    public void D_180_A_later_export_is_saved_as_screenshots_on_phone_and_tablet_in_light_and_dark()
    {
        EveryLook screens = default!;

        "Given the app open on phone and tablet, in light and dark, with 'Ideas' exported once"
            .x(async () =>
            {
                screens = await OpenWithIdeasAsync(browser, Look.ForPullRequests);
                await screens.DoAsync(phone => new PhoneExport(phone).ExportForTheFirstTimeAsync("Ideas"));
            })
            .Teardown(async () => await screens.CloseAsync());

        "When the user opens the export of 'Ideas' again"
            .x(async () => await screens.DoAsync(phone => new PhoneExport(phone).OpenExportOfAsync("Ideas")));

        "Then each sheet warns in one line"
            .x(async () => await screens.DoAsync(phone => new PhoneExport(phone).ShouldShowTheBriefWarningAsync()));

        "And each screen is saved as a screenshot"
            .x(async () => await screens.SaveScreenshotsAsync("export-later"));
    }

    [Scenario]
    public void D_180_The_first_export_in_German_is_saved_as_screenshots_on_a_phone_in_light_and_dark()
    {
        EveryLook screens = default!;

        "Given the app open in German on a phone, in light and dark, with 'Ideas' and its child 'Draft'"
            .x(async () => screens = await OpenWithIdeasAsync(browser, Look.OnPhonesInGerman))
            .Teardown(async () => await screens.CloseAsync());

        "When the user opens the export of 'Ideas'"
            .x(async () => await screens.DoAsync(phone => new PhoneExport(phone).OpenExportOfAsync("Ideas")));

        "Then each sheet shows the full warning in German"
            .x(async () => await screens.DoAsync(phone => new PhoneExport(phone).ShouldShowTheFullWarningAsync()));

        "And each screen is saved as a screenshot"
            .x(async () => await screens.SaveScreenshotsAsync("export-first-german"));
    }

    private static async Task<EveryLook> OpenWithIdeasAsync(BrowserFixture browser, IReadOnlyList<Look> looks) =>
        await WithIdeasAsync(await EveryLook.OpenAsync(browser, looks));

    private static async Task<EveryLook> WithIdeasAsync(EveryLook screens)
    {
        await screens.DoAsync(phone => phone.WriteAsync("Ideas", "  Draft"));
        return screens;
    }
}
