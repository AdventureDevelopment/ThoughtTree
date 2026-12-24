using LambdaTale;
using ThoughtTree.Client.App.Import;
using ThoughtTree.Client.App.Specs.Support;
using ThoughtTree.Testing.Outline;

namespace ThoughtTree.Client.App.Specs.Import;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-019")]
[Trait("ADR", "ADR-067")]
[Trait("ADR", "ADR-072")]
[Trait("ADR", "ADR-080")]
public sealed class ImportingSpecs
{
    private const string OwnFile = "---\nthoughttree-document: 1\n---\n\n# The product\n\nA note\n\n## Export\n\n## Sync\n";

    private static readonly string ManyItems = OpmlText.Wide("Many", 250);

    [Scenario]
    public void D_204_The_copy_comes_first_inside_an_expanded_item()
    {
        var device = new Device();

        "Given 'Ideas' with 'Draft' inside"
            .x(() => device.Write("Ideas", "  Draft"));

        "When the user imports a file into it"
            .x(async () => await device.ImportFileAsync("Ideas", "product.md", OwnFile));

        "Then the copy stands before 'Draft'"
            .x(() => device.Outline.ShouldBe("- Ideas\n  - The product\n  - Draft"));

        "And the note came with its item"
            .x(() => device.OutlineNoteTextUnder("The product").ShouldBe("A note"));

        "And the sheet is closed and 'Ideas' stays selected"
            .x(() => (device.ImportSheet, device.Selected).ShouldBe((null, "Ideas")));

        "And a message counts the items and names 'Ideas'"
            .x(() => Shown(device).ShouldBe("3 into Ideas, NoReport"));
    }

    [Scenario]
    public void D_204_A_collapsed_item_stays_collapsed_when_it_gets_the_copy()
    {
        var device = new Device();

        "Given 'Ideas' collapsed, with 'Draft' inside"
            .x(() => device.Write("Ideas", "  Draft").TapArrowOf("Ideas"));

        "When the user imports a file into it"
            .x(async () => await device.ImportFileAsync("Ideas", "product.md", OwnFile));

        "Then it stays collapsed"
            .x(() => device.Outline.ShouldBe("- Ideas"));
    }

    [Scenario]
    public void D_204_The_copy_stands_last_inside_an_item_that_was_collapsed()
    {
        var device = new Device();

        "Given a file imported into 'Ideas' while it was collapsed, with 'Draft' inside"
            .x(async () => await device.Write("Ideas", "  Draft").TapArrowOf("Ideas").ImportFileAsync("Ideas", "product.md", OwnFile));

        "When the user expands it"
            .x(() => device.TapArrowOf("Ideas"));

        "Then the copy stands after 'Draft'"
            .x(() => device.Outline.ShouldBe("- Ideas\n  - Draft\n  - The product"));
    }

    [Scenario]
    public void D_204_The_inbox_takes_a_file_like_any_item()
    {
        var device = new Device();

        "Given an empty inbox"
            .x(() => device.Write("Ideas"));

        "When the user imports a file into it"
            .x(async () => await device.ImportFileAsync("Inbox", "product.md", OwnFile));

        "Then the copy stands inside it"
            .x(() => device.OutlineWithInbox.ShouldBe("- Ideas\n- Inbox\n  - The product"));
    }

    [Scenario]
    public void D_204_D_155_Headings_become_items_inside_one_named_after_the_file()
    {
        var device = new Device();

        "Given 'Ideas'"
            .x(() => device.Write("Ideas"));

        "When the user imports a file with text before its first heading and two headings at the top, and expands all"
            .x(async () => await device.ImportFileAndExpandAllAsync("Ideas", "my notes.md", "Before\n\n# One\n\n- a\n- b\n\n### Deep\n\n# Two\n"));

        "Then the headings stand inside an item named after the file, a deeper one inside the one above it"
            .x(() => device.Outline.ShouldBe("- Ideas\n  - my notes\n    - One\n      - Deep\n    - Two"));

        "And the text before the first heading is the note of that item, and list lines stay in the note"
            .x(() => (device.OutlineNoteTextUnder("my notes"), device.StoredNoteOf("One")).ShouldBe(("Before", "- a\n- b")));
    }

    [Scenario]
    public void D_204_A_file_with_one_heading_at_the_top_needs_no_item_named_after_it()
    {
        var device = new Device();

        "Given 'Ideas'"
            .x(() => device.Write("Ideas"));

        "When the user imports a file with one heading at the top and one inside it, and expands all"
            .x(async () => await device.ImportFileAndExpandAllAsync("Ideas", "notes.md", "# One\n\n## Inside\n"));

        "Then the heading itself comes first in 'Ideas'"
            .x(() => device.Outline.ShouldBe("- Ideas\n  - One\n    - Inside"));
    }

    [Scenario]
    [Trait("ADR", "ADR-102")]
    public void D_204_D_155_Keep_as_one_note_keeps_the_original_text_with_bold_lines_for_headings()
    {
        var device = new Device();

        "Given the question about the headings of a file, answered with one note"
            .x(async () =>
            {
                await device.Write("Ideas").ChooseFileAsync("Ideas", "notes.md", "---\ntags: [a]\n---\nBefore\n\n# One\n```\n# code\n```\n## Two\n");
                device.ChooseHeadings(HeadingChoice.KeepAsOneNote);
            });

        "When the user imports it"
            .x(async () => await device.ImportAsync());

        "Then one item named after the file holds the text, with each heading as a bold line"
            .x(() => device.StoredNoteOf("notes").ShouldBe("Before\n\n**One**\n```\n# code\n```\n**Two**"));
    }

    [Scenario]
    public void D_204_All_items_arrive_at_once_while_the_user_goes_on_working()
    {
        var device = new Device();
        var whileAdding = "";

        "Given the sheet of a file with 251 items for 'Ideas', imported on a slow device"
            .x(async () =>
            {
                await device.Write("Ideas", "Books").ChooseFileAsync("Ideas", "many.opml", ManyItems);
                device.StartASlowImport();
                device.LetItGoOn(2);
            });

        "When the user adds 'Novel' in 'Books' meanwhile"
            .x(async () =>
            {
                whileAdding = device.Outline;
                device.Edit("Books").Enter().Indent().Type("Novel").Done();
                await device.FinishItAsync();
            });

        "Then nothing of the file stood in the outline before all was in"
            .x(() => whileAdding.ShouldBe("- Ideas\n- Books"));

        "And afterwards both are there"
            .x(() => (device.Outline, device.ItemsInside("Many")).ShouldBe(("- Ideas\n  - Many\n- Books\n  - Novel", 250)));
    }

    [Scenario]
    public void D_204_An_import_ends_even_when_the_user_never_stops_working()
    {
        var device = new Device();
        var written = 0;

        "Given a file with 251 items being added on a slow device"
            .x(async () =>
            {
                await device.Write("Ideas").ChooseFileAsync("Ideas", "many.opml", ManyItems);
                device.StartASlowImport();
            });

        "When the user writes something in every pause"
            .x(async () =>
            {
                while (device.ImportPhase is not null && written < 100)
                {
                    device.Write($"Thought {++written}");
                    device.LetItGoOn();
                }
            });

        "Then the file comes in all the same"
            .x(() => device.ItemsInside("Many").ShouldBe(250));
    }

    [Scenario]
    public void D_204_The_band_counts_the_items_until_the_copy_is_there()
    {
        var device = new Device();
        var seen = new List<string>();

        "Given a file with 601 items being added to 'Ideas' for longer than half a second on a slow device"
            .x(async () =>
            {
                await device.Write("Ideas").ChooseFileAsync("Ideas", "many.opml", OpmlText.Wide("Many", 600));
                device.StartASlowImport();
                device.LetItGoOn(8);
            });

        "When the import goes on to its end"
            .x(() =>
            {
                while (device.ShowsTheImportBand)
                {
                    seen.Add($"{device.ImportPhase}: {device.Outline}");
                    device.LetItGoOn();
                }
            });

        "Then the band counted for as long as the copy was not there"
            .x(() => seen.Distinct().ShouldBe(["Adding: - Ideas"]));

        "And it went when the copy came"
            .x(() => device.Outline.ShouldBe("- Ideas\n  - Many"));
    }

    private static string Shown(Device device) => $"{device.ImportMessage.Imported.Value} into {device.ImportMessage.Into.Text}, {device.ImportMessage.Report}";
}
