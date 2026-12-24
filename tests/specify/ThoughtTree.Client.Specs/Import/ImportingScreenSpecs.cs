using System.Globalization;
using LambdaTale;
using ThoughtTree.Client.App.Export.Formats;
using ThoughtTree.Client.Import;
using ThoughtTree.Client.Specs.Support;

namespace ThoughtTree.Client.Specs.Import;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-042")]
[Trait("ADR", "ADR-045")]
[Trait("ADR", "ADR-064")]
[Trait("ADR", "ADR-080")]
[Collection(SharedBrowser.Name)]
public sealed class ImportingScreenSpecs(BrowserFixture browser)
{
    [Scenario]
    [Trait("ADR", "ADR-033")]
    public void D_204_D_167_A_file_chosen_from_the_item_menu_comes_in_as_a_copy()
    {
        Phone phone = default!;
        PhoneImport import = default!;

        "Given the app open on a phone with 'Ideas' and 'Draft' inside it"
            .x(async () => (phone, import) = await OpenWithIdeasAsync(browser))
            .Teardown(async () => await phone.CloseAsync());

        "When the user chooses Import… for 'Ideas' and picks a file"
            .x(async () => await import.ChooseFileForAsync("Ideas", "product.md", ImportSamples.Product));

        "Then the sheet has the keyboard, names 'Ideas' and says what the file holds and where it goes"
            .x(async () =>
            {
                await import.ShouldShowTheSheetWithTheKeyboardAsync("Ideas");
                await import.ShouldSayAsync(ImportTexts.CountMany, 3, 1);
                await import.ShouldSayAsync(ImportTexts.PlaceManyFirst, "Ideas");
                await import.ShouldShowWordsAsync("Export · Sync");
            });

        "When the user taps Import 3 thoughts"
            .x(async () => await import.TapImportAsync(3));

        "Then the copy stands first inside 'Ideas' as one collapsed line with its count, and a message says so"
            .x(async () =>
            {
                await phone.ShouldShowAsync(Texts.TutorialFollowedBy("- Ideas\n  - The product\n  - Draft"));
                await phone.Marks.ShouldShowInsideCountAsync("The product", "+2");
                await phone.Marks.ShouldAnnounceCollapsedAsync("The product");
                await import.ShouldAnnounceTheImportAsync(3, "Ideas");
            });

        "When the user presses the down arrow"
            .x(async () => await phone.PressAsync("ArrowDown"));

        "Then the line below 'Ideas' has the keyboard"
            .x(async () => await phone.ShouldSelectAndFocusAsync("The product"));

        "When the user presses the right arrow"
            .x(async () => await phone.PressAsync("ArrowRight"));

        "Then the copy shows what is inside"
            .x(async () => await phone.ShouldShowAsync(Texts.TutorialFollowedBy("- Ideas\n  - The product\n    - Export\n    - Sync\n  - Draft")));
    }

    [Scenario]
    [Trait("ADR", "ADR-033")]
    public void D_204_The_import_works_with_the_keyboard_alone()
    {
        Phone phone = default!;
        PhoneImport import = default!;

        "Given the app open on a phone with 'Ideas' selected"
            .x(async () =>
            {
                (phone, import) = await OpenWithIdeasAsync(browser);
                await phone.SelectAsync("Ideas");
            })
            .Teardown(async () => await phone.CloseAsync());

        "When the user opens the item menu with Shift+F10, chooses its last entry with Enter and picks a file"
            .x(async () =>
            {
                await phone.PressAsync("Shift+F10");
                await phone.PressAsync("ArrowUp");
                await import.ChooseWhileAsync(() => phone.PressAsync("Enter"), "product.md", ImportSamples.Product);
            });

        "Then the sheet has the keyboard"
            .x(async () => await import.ShouldShowTheSheetWithTheKeyboardAsync("Ideas"));

        "When the user tabs past Close to Import and presses Enter"
            .x(async () =>
            {
                await phone.PressAsync("Tab");
                await phone.PressAsync("Tab");
                await phone.PressAsync("Enter");
            });

        "Then the file is in and 'Ideas' has the keyboard"
            .x(async () =>
            {
                await phone.ShouldShowItemAsync("The product");
                await phone.ShouldSelectAndFocusAsync("Ideas");
            });
    }

    [Scenario]
    [InlineData("Escape")]
    [InlineData("Back")]
    public void D_204_Escape_and_the_devices_Back_close_the_sheet_and_add_nothing(string way)
    {
        Phone phone = default!;
        PhoneImport import = default!;

        "Given the sheet of a file for 'Ideas' open on a phone"
            .x(async () =>
            {
                (phone, import) = await OpenWithIdeasAsync(browser);
                await import.ChooseFileForAsync("Ideas", "product.md", ImportSamples.Product);
            })
            .Teardown(async () => await phone.CloseAsync());

        $"When the user closes it with {way}"
            .x(async () => await (way == "Back" ? phone.GoBackInTheBrowserAsync() : phone.PressAsync("Escape")));

        "Then the outline is as it was and 'Ideas' has the keyboard"
            .x(async () =>
            {
                await import.ShouldShowNoSheetAsync();
                await phone.ShouldShowAsync(Texts.TutorialFollowedBy("- Ideas\n  - Draft"));
                await phone.ShouldSelectAndFocusAsync("Ideas");
            });
    }

    [Scenario]
    public void D_204_D_155_The_sheet_asks_what_headings_become()
    {
        Phone phone = default!;
        PhoneImport import = default!;

        "Given a Markdown file of another app chosen for 'Ideas'"
            .x(async () =>
            {
                (phone, import) = await OpenWithIdeasAsync(browser);
                await import.ChooseFileForAsync("Ideas", "notes.md", ImportSamples.Notes);
            })
            .Teardown(async () => await phone.CloseAsync());

        "Then turning the headings into thoughts is offered, with the thought named after the file"
            .x(async () =>
            {
                await import.ShouldSayAsync(ImportTexts.TurnedInside, 3, "notes");
                await import.ShouldOfferAsync(3);
            });

        "When the user chooses Keep as one note"
            .x(async () => await import.KeepAsOneNoteAsync());

        "Then one thought is offered"
            .x(async () => await import.ShouldOfferAsync(1));
    }

    [Scenario]
    public void D_204_The_browser_converts_an_encoding_the_file_names()
    {
        Phone phone = default!;
        PhoneImport import = default!;

        "Given the app open on a phone with 'Ideas'"
            .x(async () => (phone, import) = await OpenWithIdeasAsync(browser))
            .Teardown(async () => await phone.CloseAsync());

        "When the user chooses an OPML file in windows-1252 and imports it"
            .x(async () =>
            {
                await import.ChooseFileForAsync("Ideas", "old.opml", ImportSamples.OpmlInWindows1252);
                await import.ShouldSayAsync(ImportTexts.ConvertedFrom, "windows-1252");
                await import.TapImportAsync(1);
            });

        "Then its letters are right"
            .x(async () => await phone.ShouldShowItemAsync("Gr\u00FC\u00DFe"));
    }

    [Scenario]
    public void D_204_The_user_can_choose_another_encoding_when_letters_look_wrong()
    {
        Phone phone = default!;
        PhoneImport import = default!;

        "Given a Markdown file in windows-1252 chosen for 'Ideas'"
            .x(async () =>
            {
                (phone, import) = await OpenWithIdeasAsync(browser);
                await import.ChooseFileForAsync("Ideas", "old.md", ImportSamples.InWindows1252);
            })
            .Teardown(async () => await phone.CloseAsync());

        "Then the sheet shows words that depend on the encoding"
            .x(async () => await import.ShouldShowWordsAsync("Gr\u00FC\u00DFe · Z\u00FCrich · Caf\u00E9"));

        "When the user opens the choices"
            .x(async () => await import.ShowOtherEncodingsAsync());

        "Then each shows the words as it reads them"
            .x(async () => await import.ShouldShowWordsAsync("Gr\u044C\u042Fe · Z\u044Crich · Caf\u0439"));

        "When the user chooses Cyrillic"
            .x(async () => await import.ChooseEncodingAsync(ImportTexts.Cyrillic));

        "Then the sheet has read the file as Cyrillic"
            .x(async () => await import.ShouldSayAsync(ImportTexts.GuessedText, Texts.OfImport(CultureInfo.GetCultureInfo(Locales.English), ImportTexts.Cyrillic)));
    }

    [Scenario]
    public void D_204_A_file_beyond_the_bound_is_not_read()
    {
        Phone phone = default!;
        PhoneImport import = default!;
        var path = Path.Combine(Path.GetTempPath(), $"thoughttree-{nameof(D_204_A_file_beyond_the_bound_is_not_read)}.opml");

        "Given a file one byte larger than the bound, and the app open on a phone with 'Ideas'"
            .x(async () =>
            {
                await using (var file = File.Create(path))
                {
                    file.SetLength(DocumentBounds.MostBytes + 1L);
                }

                (phone, import) = await OpenWithIdeasAsync(browser);
            })
            .Teardown(async () =>
            {
                File.Delete(path);
                await phone.CloseAsync();
            });

        "When the user chooses it"
            .x(async () => await import.ChooseFileOnDiskForAsync("Ideas", path));

        "Then the sheet says how large it is, and offers only another file"
            .x(async () =>
            {
                await import.ShouldSayAsync(ImportTexts.TooLarge, DocumentBounds.MostMegabytes + 1, DocumentBounds.MostMegabytes);
                await import.ShouldSayAsync(ImportTexts.NothingAdded);
                await import.ShouldOfferNoImportAsync();
            });
    }

    [Scenario]
    public void D_204_Another_file_can_be_chosen_from_the_sheet()
    {
        Phone phone = default!;
        PhoneImport import = default!;

        "Given the sheet says that a file is neither format"
            .x(async () =>
            {
                (phone, import) = await OpenWithIdeasAsync(browser);
                await import.ChooseFileForAsync("Ideas", "scan.pdf", "%PDF\0");
                await import.ShouldSayAsync(ImportTexts.NeitherFormat);
            })
            .Teardown(async () => await phone.CloseAsync());

        "When the user chooses another file"
            .x(async () => await import.ChooseAnotherAsync("product.md", ImportSamples.Product));

        "Then the sheet offers it"
            .x(async () => await import.ShouldOfferAsync(3));
    }

    [Scenario]
    public void D_180_A_slow_import_shows_its_progress_and_Cancel_leaves_everything_as_it_was()
    {
        Phone phone = default!;
        PhoneImport import = default!;

        "Given a file with 301 thoughts being added to 'Ideas' on a slow phone for longer than half a second"
            .x(async () =>
            {
                (phone, import) = await OpenWithIdeasAsync(browser);
                await import.ChooseFileForAsync("Ideas", "archive.opml", ImportSamples.Large(300));
                await import.SlowTheDeviceDownAsync();
                await import.TapImportAsync(301);
                await phone.AdvanceTimeAsync(TimeSpan.FromSeconds(1));
            })
            .Teardown(async () => await phone.CloseAsync());

        "Then a band counts the thoughts"
            .x(async () => await import.ShouldShowProgressAsync(100, 301));

        "When the user taps Cancel"
            .x(async () =>
            {
                await import.TapCancelAsync();
                await phone.AdvanceTimeAsync(TimeSpan.FromSeconds(1));
            });

        "Then the band is gone and the outline is as it was"
            .x(async () =>
            {
                await import.ShouldShowNoBandAsync();
                await phone.ShouldShowAsync(Texts.TutorialFollowedBy("- Ideas\n  - Draft"));
            });
    }

    [Scenario]
    [Trait("ADR", "ADR-033")]
    public void D_204_A_screen_reader_hears_that_items_are_added_but_not_every_count()
    {
        Phone phone = default!;
        PhoneImport import = default!;

        "Given the sheet of a file with 301 thoughts for 'Ideas' on a slow phone"
            .x(async () =>
            {
                (phone, import) = await OpenWithIdeasAsync(browser);
                await import.ChooseFileForAsync("Ideas", "archive.opml", ImportSamples.Large(300));
                await import.SlowTheDeviceDownAsync();
            })
            .Teardown(async () => await phone.CloseAsync());

        "When the thoughts are being added for longer than half a second"
            .x(async () =>
            {
                await import.TapImportAsync(301);
                await phone.AdvanceTimeAsync(TimeSpan.FromSeconds(1));
            });

        "Then the band announces the import without its count"
            .x(async () => await import.ShouldAnnounceTheImportWithoutItsCountAsync());
    }

    [Scenario]
    public void D_204_The_keyboard_stays_with_the_line_after_every_menu_and_sheet()
    {
        Phone phone = default!;
        PhoneImport import = default!;

        "Given the app open on a phone with 'Ideas' selected"
            .x(async () =>
            {
                (phone, import) = await OpenWithIdeasAsync(browser);
                await phone.SelectAsync("Ideas");
            })
            .Teardown(async () => await phone.CloseAsync());

        "When the user opens and leaves the item menu with the keyboard and presses the down arrow"
            .x(async () =>
            {
                await phone.PressAsync("Shift+F10");
                await phone.PressAsync("Escape");
                await phone.PressAsync("ArrowDown");
            });

        "Then 'Draft' has the keyboard"
            .x(async () => await phone.ShouldSelectAndFocusAsync("Draft"));

        "When the user opens an import sheet for 'Draft', closes it with Escape and presses the up arrow"
            .x(async () =>
            {
                await import.ChooseFileForAsync("Draft", "product.md", ImportSamples.Product);
                await phone.PressAsync("Escape");
                await phone.PressAsync("ArrowUp");
            });

        "Then 'Ideas' has the keyboard"
            .x(async () => await phone.ShouldSelectAndFocusAsync("Ideas"));
    }

    private static async Task<(Phone Phone, PhoneImport Import)> OpenWithIdeasAsync(BrowserFixture browser)
    {
        var phone = await Phone.OpenAsync(browser);
        await phone.WriteAsync("Ideas", "  Draft");
        return (phone, new PhoneImport(phone));
    }
}
