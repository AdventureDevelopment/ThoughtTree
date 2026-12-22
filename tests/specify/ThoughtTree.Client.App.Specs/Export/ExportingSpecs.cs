using LambdaTale;
using ThoughtTree.Client.App.Export;
using ThoughtTree.Client.App.Specs.Support;

namespace ThoughtTree.Client.App.Specs.Export;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-019")]
[Trait("ADR", "ADR-080")]
[Trait("ADR", "ADR-101")]
public sealed class ExportingSpecs
{
    private const string MarkdownStart = "---\nthoughttree-document: 1\n---\n\n";

    [Scenario]
    public void D_180_D_185_Exporting_saves_the_branch_as_one_Markdown_file_marked_as_unencrypted()
    {
        var device = new Device();

        "Given 'The product' with a note and 'Sync' inside it, and 'Reading' beside it"
            .x(() => device.Write("The product", "  Sync", "Reading").Focus("The product").TypeInNote("My role").GoBack());

        "When the user exports 'The product'"
            .x(async () => await device.ExportAsync("The product"));

        "Then one file named after it is saved, with 'The product' and 'Sync' as headings"
            .x(() =>
            {
                device.SavedFiles.ShouldBe(["The-product-UNENCRYPTED.md"]);
                device.SavedText.ShouldBe(MarkdownStart + "# The product\n\nMy role\n\n## Sync\n");
            });

        "And the sheet is closed"
            .x(() => device.ExportSheet.ShouldBeNull());
    }

    [Scenario]
    public void D_180_Choosing_OPML_saves_an_OPML_file()
    {
        var device = new Device();

        "Given the export of 'Ideas' open with OPML chosen and the warning ticked"
            .x(() => device.Write("Ideas").OpenExport("Ideas").ChooseFormat(FormatChoice.Opml).TickTheWarning());

        "When the user exports"
            .x(async () => await device.ExportAsync());

        "Then an OPML file is saved"
            .x(() =>
            {
                device.SavedFiles.ShouldBe(["Ideas-UNENCRYPTED.opml"]);
                device.SavedText.ShouldContain("<outline text=\"Ideas\" />");
            });
    }

    [Scenario]
    public void D_185_A_link_to_an_item_is_written_as_its_text_and_a_web_link_stays()
    {
        var device = new Device();

        "Given 'Ideas' whose note links to an item with a text of its own and to a web page"
            .x(() => device.Write("Ideas").Focus("Ideas").TypeInNote("See [my **reading**](item:a71c) and [the talk](https://example.org/talk).").GoBack());

        "When the user exports 'Ideas'"
            .x(async () => await device.ExportAsync("Ideas"));

        "Then the note keeps the first link's text and the whole second link"
            .x(() => device.SavedText.ShouldEndWith("# Ideas\n\nSee my **reading** and [the talk](https://example.org/talk).\n"));
    }

    [Scenario]
    public void D_185_A_link_to_an_item_without_a_text_is_written_as_the_items_title()
    {
        var device = new Device();

        "Given 'Reading', and 'Ideas' whose note links to it without a text"
            .x(() => device.Write("Reading *slowly*", "Ideas").LinkInTheNoteOf("Ideas", "Reading *slowly*"));

        "When the user exports 'Ideas'"
            .x(async () => await device.ExportAsync("Ideas"));

        "Then the note names 'Reading slowly'"
            .x(() => device.SavedText.ShouldEndWith("# Ideas\n\nSee Reading slowly.\n"));
    }

    [Scenario]
    public void D_185_A_link_to_an_item_inside_code_stays_as_typed()
    {
        var device = new Device();
        const string note = "`[a](item:a71c)`\n\n```\n[b](item:a71c)\n```";

        "Given 'Ideas' whose note shows how a link is written, in a code span and a code block"
            .x(() => device.Write("Ideas").Focus("Ideas").TypeInNote(note).GoBack());

        "When the user exports 'Ideas'"
            .x(async () => await device.ExportAsync("Ideas"));

        "Then the note is unchanged"
            .x(() => device.SavedText.ShouldEndWith($"# Ideas\n\n{note}\n"));
    }

    [Scenario]
    public void An_edit_made_while_the_file_is_being_saved_is_not_in_it()
    {
        var device = new Device();
        Task export = Task.CompletedTask;

        "Given an export of 'Ideas' whose file is still being saved"
            .x(() =>
            {
                device.Write("Ideas").HoldTheNextSave();
                export = device.ExportAsync("Ideas");
            });

        "When the user renames 'Ideas' to 'Plans' before the save ends"
            .x(async () =>
            {
                device.Edit("Ideas").Type("Plans").Done().FinishTheHeldSave();
                await export;
            });

        "Then the file holds 'Ideas'"
            .x(() => device.SavedText.ShouldEndWith("# Ideas\n"));
    }

    [Scenario]
    public void A_second_tap_while_the_file_is_being_saved_exports_nothing_more()
    {
        var device = new Device();
        Task export = Task.CompletedTask;

        "Given an export of 'Ideas' whose file is still being saved"
            .x(() =>
            {
                device.Write("Ideas").HoldTheNextSave();
                export = device.ExportAsync("Ideas");
            });

        "When the user asks to export again before the save ends"
            .x(async () =>
            {
                await device.ExportAsync();
                device.FinishTheHeldSave();
                await export;
            });

        "Then one file is saved"
            .x(() => device.SavedFiles.Count.ShouldBe(1));
    }

    [Scenario]
    [Trait("ADR", "ADR-078")]
    public void D_180_An_export_that_could_not_be_saved_does_not_count_as_one()
    {
        var device = new Device();

        "Given a device that cannot save files"
            .x(() => device.Write("Ideas").RefuseToSave());

        "When the user exports 'Ideas' and opens its export again"
            .x(async () =>
            {
                await device.ExportAsync("Ideas");
                device.OpenExport("Ideas");
            });

        "Then the full warning of the first export shows, without a last format"
            .x(() =>
            {
                device.ExportSheet?.Warning.ShouldBe(ExportWarning.FullUnread);
                device.ExportSheet?.LastFormat.ShouldBeNull();
            });
    }
}
