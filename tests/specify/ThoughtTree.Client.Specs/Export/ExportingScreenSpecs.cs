using LambdaTale;
using ThoughtTree.Client.Specs.Support;

namespace ThoughtTree.Client.Specs.Export;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-019")]
[Trait("ADR", "ADR-042")]
[Trait("ADR", "ADR-064")]
[Trait("ADR", "ADR-080")]
[Collection(SharedBrowser.Name)]
public sealed class ExportingScreenSpecs(BrowserFixture browser)
{
    private const string IdeasAsMarkdown = "---\nthoughttree-document: 1\n---\n\n# Ideas\n\n## Draft\n";

    [Scenario]
    public void D_180_The_first_export_asks_for_a_tick_then_downloads_the_file_and_names_it()
    {
        Phone phone = default!;
        PhoneExport export = default!;

        "Given the app open on a phone with 'Ideas' and 'Draft' inside it"
            .x(async () => (phone, export) = await OpenWithIdeasAsync(browser))
            .Teardown(async () => await phone.CloseAsync());

        "When the user chooses Export in the item menu of 'Ideas'"
            .x(async () => await export.OpenExportOfAsync("Ideas"));

        "Then the sheet names 'Ideas' and two items, and asks for a tick under the full warning"
            .x(async () =>
            {
                await export.ShouldNameTheItemAndItsCountAsync("Ideas", 2);
                await export.ShouldShowTheFullWarningAsync();
                await export.ShouldAskForATickAsync();
            });

        "When the user ticks the warning and taps Export unencrypted"
            .x(async () =>
            {
                await export.TickTheWarningAsync();
                await export.ExportAsync();
            });

        "Then the browser downloads the Markdown file, and the message names it"
            .x(async () =>
            {
                await export.ShouldHaveSavedAsync("Ideas-UNENCRYPTED.md", IdeasAsMarkdown);
                await export.ShouldAnnounceTheFileAsync("Ideas-UNENCRYPTED.md", 2);
            });

        "And the sheet is closed with 'Ideas' focused"
            .x(async () =>
            {
                await export.ShouldShowNoSheetAsync();
                await phone.ShouldSelectAndFocusAsync("Ideas");
            });
    }

    [Scenario]
    public void D_180_A_later_export_shows_one_line_and_What_this_means_unfolds_the_full_warning()
    {
        Phone phone = default!;
        PhoneExport export = default!;

        "Given the app open on a phone with 'Ideas' exported once"
            .x(async () =>
            {
                (phone, export) = await OpenWithIdeasAsync(browser);
                await export.ExportForTheFirstTimeAsync("Ideas");
            })
            .Teardown(async () => await phone.CloseAsync());

        "When the user opens the export of 'Ideas' again"
            .x(async () => await export.OpenExportOfAsync("Ideas"));

        "Then one line warns, without a box to tick"
            .x(async () => await export.ShouldShowTheBriefWarningAsync());

        "When the user taps What this means"
            .x(async () => await export.AskWhatThisMeansAsync());

        "Then the full warning shows"
            .x(async () => await export.ShouldShowTheFullWarningAsync());
    }

    [Scenario]
    public void D_180_Choosing_OPML_downloads_an_OPML_file()
    {
        Phone phone = default!;
        PhoneExport export = default!;

        "Given the export of 'Draft' open on a phone, with the warning ticked"
            .x(async () =>
            {
                (phone, export) = await OpenWithIdeasAsync(browser);
                await export.OpenExportOfAsync("Draft");
                await export.TickTheWarningAsync();
            })
            .Teardown(async () => await phone.CloseAsync());

        "When the user chooses OPML and taps Export unencrypted"
            .x(async () =>
            {
                await export.ChooseOpmlAsync();
                await export.ExportAsync();
            });

        "Then the message names an OPML file with one item"
            .x(async () => await export.ShouldAnnounceTheFileAsync("Draft-UNENCRYPTED.opml", 1));
    }

    [Scenario]
    [Trait("ADR", "ADR-033")]
    public void D_202_The_export_works_with_the_keyboard_alone()
    {
        Phone phone = default!;
        PhoneExport export = default!;

        "Given the app open on a phone with 'Ideas' selected"
            .x(async () =>
            {
                (phone, export) = await OpenWithIdeasAsync(browser);
                await phone.SelectAsync("Ideas");
            })
            .Teardown(async () => await phone.CloseAsync());

        "When the user opens the item menu with Shift+F10 and chooses Export, the entry above the last"
            .x(async () =>
            {
                await phone.PressAsync("Shift+F10");
                await PressEachAsync(phone, "ArrowUp", "ArrowUp", "Enter");
            });

        "Then the sheet has the keyboard"
            .x(async () => await export.ShouldShowTheSheetWithTheKeyboardAsync());

        "When the user tabs past Close and the format, ticks with Space, tabs on and presses Enter"
            .x(async () =>
            {
                await PressEachAsync(phone, "Tab", "Tab", "Tab", "Space", "Tab");
                await export.SaveWhileAsync(async () => await phone.PressAsync("Enter"));
            });

        "Then the file is downloaded"
            .x(async () => await export.ShouldHaveSavedAsync("Ideas-UNENCRYPTED.md", IdeasAsMarkdown));
    }

    [Scenario]
    public void D_180_On_a_small_phone_in_landscape_the_whole_sheet_can_be_reached()
    {
        Phone phone = default!;
        PhoneExport export = default!;

        "Given the export of 'Ideas' open on a small phone in landscape"
            .x(async () =>
            {
                phone = await Phone.OpenInLandscapeAsync(browser);
                export = new PhoneExport(phone);
                await phone.WriteAsync("Ideas", "  Draft");
                await export.OpenExportOfAsync("Ideas");
            })
            .Teardown(async () => await phone.CloseAsync());

        "When the user ticks the warning and taps Export unencrypted at the sheet's end"
            .x(async () =>
            {
                await export.TickTheWarningAsync();
                await export.ExportAsync();
            });

        "Then the file is downloaded"
            .x(async () => await export.ShouldHaveSavedAsync("Ideas-UNENCRYPTED.md", IdeasAsMarkdown));
    }

    private static async Task PressEachAsync(Phone phone, params string[] keys)
    {
        foreach (var key in keys)
        {
            await phone.PressAsync(key);
        }
    }

    private static async Task<(Phone Phone, PhoneExport Export)> OpenWithIdeasAsync(BrowserFixture browser)
    {
        var phone = await Phone.OpenAsync(browser);
        await phone.WriteAsync("Ideas", "  Draft");
        return (phone, new PhoneExport(phone));
    }

    [Scenario]
    public void D_180_The_format_of_the_last_export_is_chosen_and_marked_as_last_time()
    {
        Phone phone = default!;
        PhoneExport export = default!;

        "Given the app open on a phone with 'Ideas' exported once as OPML"
            .x(async () =>
            {
                (phone, export) = await OpenWithIdeasAsync(browser);
                await export.OpenExportOfAsync("Ideas");
                await export.ChooseOpmlAsync();
                await export.TickTheWarningAsync();
                await export.ExportAsync();
            })
            .Teardown(async () => await phone.CloseAsync());

        "When the user opens the export of 'Ideas' again"
            .x(async () => await export.OpenExportOfAsync("Ideas"));

        "Then OPML is chosen and says that it was the last one"
            .x(async () => await export.ShouldOfferOpmlAsLastTimeAsync());
    }

    [Scenario]
    public void D_128_Where_the_browser_refuses_the_file_a_message_says_so()
    {
        Phone phone = default!;
        PhoneExport export = default!;

        "Given the export of 'Ideas' open on a phone, with the warning ticked"
            .x(async () =>
            {
                (phone, export) = await OpenWithIdeasAsync(browser);
                await export.OpenExportOfAsync("Ideas");
                await export.TickTheWarningAsync();
            })
            .Teardown(async () => await phone.CloseAsync());

        "When the user taps Export unencrypted in a browser that refuses the file"
            .x(async () => await export.ExportInABrowserThatRefusesAsync());

        "Then a message says that the file was not saved"
            .x(async () => await export.ShouldSayThatTheFileWasNotSavedAsync());
    }

    [Scenario]
    public void D_208_The_number_in_the_open_sheet_follows_an_import_that_ends()
    {
        Phone phone = default!;
        PhoneExport export = default!;
        PhoneImport import = default!;

        "Given the export of 'Ideas' open while 301 thoughts are still being added to it on a slow phone"
            .x(async () =>
            {
                (phone, import) = await PhoneImport.OpenWithIdeasAsync(browser);
                export = new PhoneExport(phone);
                await import.ChooseFileForAsync("Ideas", "archive.opml", ImportSamples.Large(300));
                await import.SlowTheDeviceDownAsync();
                await import.TapImportAsync(301);
                await export.OpenExportOfAsync("Ideas");
                await export.ShouldNameTheItemAndItsCountAsync("Ideas", 2);
            })
            .Teardown(async () => await phone.CloseAsync());

        "When the import ends"
            .x(async () => await import.LetItEndAsync());

        "Then the sheet counts 303 thoughts"
            .x(async () => await export.ShouldNameTheItemAndItsCountAsync("Ideas", 303));
    }
}
