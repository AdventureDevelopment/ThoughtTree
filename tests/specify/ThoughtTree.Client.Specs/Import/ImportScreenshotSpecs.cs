using LambdaTale;
using ThoughtTree.Client.Import;
using ThoughtTree.Client.Specs.Support;

namespace ThoughtTree.Client.Specs.Import;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-064")]
[Trait("ADR", "ADR-094")]
[Collection(SharedBrowser.Name)]
public sealed class ImportScreenshotSpecs(BrowserFixture browser)
{
    [Scenario]
    [InlineData("import-check", "product.md", ImportSamples.Product)]
    [InlineData("import-headings", "product-notes.md", ImportSamples.Notes)]
    [InlineData("import-damaged", "The-product.opml", ImportSamples.Damaged)]
    [InlineData("import-refused", "scan.pdf", "%PDF\0")]
    public void D_204_The_import_sheet_is_saved_as_screenshots_on_phone_and_tablet_in_light_and_dark(string state, string file, string content)
    {
        EveryLook screens = default!;

        "Given the app open on phone and tablet, in light and dark, with 'Ideas' and its child 'Draft'"
            .x(async () => screens = await OpenWithIdeasAsync(browser, Look.ForPullRequests))
            .Teardown(async () => await screens.CloseAsync());

        $"When the user chooses '{file}' for 'Ideas'"
            .x(async () => await screens.DoAsync(phone => new PhoneImport(phone).ChooseFileForAsync("Ideas", file, content)));

        "Then each screen with the sheet is saved as a screenshot"
            .x(async () => await screens.SaveScreenshotsAsync(state));
    }

    [Scenario]
    public void D_204_The_notices_about_long_and_left_out_texts_are_saved_as_screenshots()
    {
        EveryLook screens = default!;

        "Given the app open on phone and tablet, in light and dark, with 'Ideas' and its child 'Draft'"
            .x(async () => screens = await OpenWithIdeasAsync(browser, Look.ForPullRequests))
            .Teardown(async () => await screens.CloseAsync());

        "When the user chooses a file with a long note and details without a place"
            .x(async () => await screens.DoAsync(phone => new PhoneImport(phone).ChooseFileForAsync("Ideas", "archive.opml", ImportSamples.WithALongNote)));

        "Then each screen is saved as a screenshot"
            .x(async () => await screens.SaveScreenshotsAsync("import-divided-and-left-out"));
    }

    [Scenario]
    public void D_204_The_notice_about_deep_items_is_saved_as_screenshots()
    {
        EveryLook screens = default!;

        "Given the sheet of a file for 'Ideas' on phone and tablet, in light and dark"
            .x(async () =>
            {
                screens = await OpenWithIdeasAsync(browser, Look.ForPullRequests);
                await screens.DoAsync(phone => new PhoneImport(phone).ChooseFileForAsync("Ideas", "archive.opml", ImportSamples.WithALongNote));
            })
            .Teardown(async () => await screens.CloseAsync());

        "When the user chooses another one, nested very deep"
            .x(async () => await screens.DoAsync(phone => new PhoneImport(phone).ChooseAnotherAsync("steps.opml", ImportSamples.Deep(152))));

        "Then each sheet says what becomes a list"
            .x(async () => await screens.DoAsync(phone => new PhoneImport(phone).ShouldOfferAsync(99)));

        "And each screen is saved as a screenshot"
            .x(async () => await screens.SaveScreenshotsAsync("import-deep"));
    }

    [Scenario]
    public void D_204_The_choice_of_an_encoding_is_saved_as_screenshots()
    {
        EveryLook screens = default!;

        "Given the app open on phone and tablet, in light and dark, with 'Ideas' and its child 'Draft'"
            .x(async () => screens = await OpenWithIdeasAsync(browser, Look.ForPullRequests))
            .Teardown(async () => await screens.CloseAsync());

        "When the user chooses a file that does not say its encoding, and opens the choices"
            .x(async () =>
            {
                await screens.DoAsync(phone => new PhoneImport(phone).ChooseFileForAsync("Ideas", "notes-2009.md", ImportSamples.InWindows1252));
                await screens.SaveScreenshotsAsync("import-encoding");
                await screens.DoAsync(phone => new PhoneImport(phone).ShowOtherEncodingsAsync());
            });

        "Then each screen is saved as a screenshot"
            .x(async () => await screens.SaveScreenshotsAsync("import-encoding-choice"));
    }

    [Scenario]
    public void D_180_The_progress_of_an_import_is_saved_as_screenshots()
    {
        EveryLook screens = default!;

        "Given the app open on phone and tablet, in light and dark, with 'Ideas' and its child 'Draft'"
            .x(async () => screens = await OpenWithIdeasAsync(browser, Look.ForPullRequests))
            .Teardown(async () => await screens.CloseAsync());

        "When a file with 301 thoughts is added on a slow device"
            .x(async () => await screens.DoAsync(StartASlowImportAsync));

        "Then each band counts the thoughts"
            .x(async () => await screens.DoAsync(phone => new PhoneImport(phone).ShouldShowProgressAsync(100, 301)));

        "And each screen is saved as a screenshot"
            .x(async () => await screens.SaveScreenshotsAsync("import-progress"));
    }

    [Scenario]
    public void D_204_The_report_and_the_message_are_saved_as_screenshots()
    {
        EveryLook screens = default!;

        "Given the app open on phone and tablet, in light and dark, with 'Ideas'"
            .x(async () =>
            {
                screens = await EveryLook.OpenAsync(browser, PageSettings.WithMessageTime(TimeSpan.FromMinutes(1)));
                await screens.DoAsync(phone => phone.WriteAsync("Ideas"));
            })
            .Teardown(async () => await screens.CloseAsync());

        "When the user imports a damaged file with details without a place, expands the copy and opens the report in Focus"
            .x(async () =>
            {
                await screens.DoAsync(async phone =>
                {
                    var import = new PhoneImport(phone);
                    await import.ChooseFileForAsync("Ideas", "The-product.opml", ImportSamples.Damaged);
                    await import.TapImportAsync(2);
                });
                await screens.SaveScreenshotsWithRunningAnimationsAsync("import-done-report");
                await screens.DoAsync(async phone =>
                {
                    await phone.Marks.TapArrowOfAsync("The product");
                    await phone.Focus.FocusOnAsync("🧾 Import report");
                });
            });

        "Then each screen is saved as a screenshot"
            .x(async () => await screens.SaveScreenshotsAsync("import-report-focus"));
    }

    [Scenario]
    [InlineData("import-check-german", "product.md", ImportSamples.Product)]
    [InlineData("import-damaged-german", "The-product.opml", ImportSamples.Damaged)]
    public void D_204_The_import_sheet_in_German_is_saved_as_screenshots_on_a_phone(string state, string file, string content)
    {
        EveryLook screens = default!;

        "Given the app open in German on a phone, in light and dark, with 'Ideas' and its child 'Draft'"
            .x(async () => screens = await OpenWithIdeasAsync(browser, Look.OnPhonesInGerman))
            .Teardown(async () => await screens.CloseAsync());

        $"When the user chooses '{file}' for 'Ideas'"
            .x(async () => await screens.DoAsync(phone => new PhoneImport(phone).ChooseFileForAsync("Ideas", file, content)));

        "Then each sheet has its title in German"
            .x(async () => await screens.DoAsync(phone => new PhoneImport(phone).ShouldSayAsync(ImportTexts.Title, "Ideas")));

        "And each screen is saved as a screenshot"
            .x(async () => await screens.SaveScreenshotsAsync(state));
    }

    private static async Task StartASlowImportAsync(Phone phone)
    {
        var import = new PhoneImport(phone);
        await import.ChooseFileForAsync("Ideas", "archive.opml", ImportSamples.Large(300));
        await import.SlowTheDeviceDownAsync();
        await import.TapImportAsync(301);
        await phone.AdvanceTimeAsync(TimeSpan.FromSeconds(1));
    }

    private static async Task<EveryLook> OpenWithIdeasAsync(BrowserFixture browser, IReadOnlyList<Look> looks)
    {
        var screens = await EveryLook.OpenAsync(browser, looks);
        await screens.DoAsync(phone => phone.WriteAsync("Ideas", "  Draft"));
        return screens;
    }
}
