using LambdaTale;
using ThoughtTree.Client.App.Export;
using ThoughtTree.Client.App.Outline;
using ThoughtTree.Client.App.Specs.Support;

namespace ThoughtTree.Client.App.Specs.Export;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-019")]
[Trait("ADR", "ADR-041")]
[Trait("ADR", "ADR-080")]
public sealed class OpeningTheExportSheetSpecs
{
    [Scenario]
    public void D_180_The_sheet_names_the_item_and_counts_its_branch()
    {
        var device = new Device();

        "Given 'The product' with 'Sync' and 'OS' inside it, 'Android' inside 'OS', and 'Reading' beside it"
            .x(() => device.Write("The product", "  Sync", "  OS", "    Android", "Reading"));

        "When the user opens the export of 'The product'"
            .x(() => device.OpenExport("The product"));

        "Then the sheet names 'The product' and four items"
            .x(() =>
            {
                device.ExportSheet?.Subject.Text.ShouldBe("The product");
                device.ExportSheet?.Items.Value.ShouldBe(4);
            });

        "And the keyboard is on the sheet"
            .x(() => device.KeyboardTarget.ShouldBe(KeyboardTarget.Sheet));
    }

    [Scenario]
    public void D_180_The_first_export_on_a_device_shows_the_full_warning_and_offers_Markdown()
    {
        var device = new Device();

        "Given 'Ideas', and no export so far"
            .x(() => device.Write("Ideas"));

        "When the user opens the export of 'Ideas'"
            .x(() => device.OpenExport("Ideas"));

        "Then the full warning waits to be read, and Markdown is chosen without a last time"
            .x(() =>
            {
                device.ExportSheet?.Warning.ShouldBe(ExportWarning.FullUnread);
                device.ExportSheet?.Format.ShouldBe(FormatChoice.Markdown);
                device.ExportSheet?.LastFormat.ShouldBeNull();
            });
    }

    [Scenario]
    [Trait("ADR", "ADR-078")]
    public void D_180_A_later_export_shows_the_short_warning_and_the_format_of_the_items_last_export()
    {
        var device = new Device();

        "Given 'Ideas' exported as OPML"
            .x(async () =>
            {
                device.Write("Ideas", "Reading").OpenExport("Ideas").TickTheWarning().ChooseFormat(FormatChoice.Opml);
                await device.ExportAsync();
            });

        "When the user opens the export of 'Ideas' again"
            .x(() => device.OpenExport("Ideas"));

        "Then the short warning shows, and OPML is chosen as last time"
            .x(() =>
            {
                device.ExportSheet?.Warning.ShouldBe(ExportWarning.Brief);
                device.ExportSheet?.Format.ShouldBe(FormatChoice.Opml);
                device.ExportSheet?.LastFormat.ShouldBe(FormatChoice.Opml);
            });
    }

    [Scenario]
    [Trait("ADR", "ADR-078")]
    public void D_180_An_item_never_exported_offers_Markdown_without_a_last_time()
    {
        var device = new Device();

        "Given 'Ideas' exported as OPML, and 'Reading' never exported"
            .x(async () =>
            {
                device.Write("Ideas", "Reading").OpenExport("Ideas").TickTheWarning().ChooseFormat(FormatChoice.Opml);
                await device.ExportAsync();
            });

        "When the user opens the export of 'Reading'"
            .x(() => device.OpenExport("Reading"));

        "Then Markdown is chosen, without a last time"
            .x(() =>
            {
                device.ExportSheet?.Format.ShouldBe(FormatChoice.Markdown);
                device.ExportSheet?.LastFormat.ShouldBeNull();
            });
    }

    [Scenario]
    public void Without_a_selected_item_the_export_stays_closed()
    {
        Device device = default!;

        "Given a tree with the item 'Welcome' and nothing selected"
            .x(() => device = Device.FirstStart("Welcome"));

        "When the export is asked for"
            .x(() => device.OpenExportOfTheSelection());

        "Then no sheet is open"
            .x(() => device.ExportSheet.ShouldBeNull());
    }

    [Scenario]
    [Trait("ADR", "ADR-078")]
    public void D_180_An_export_that_could_not_be_saved_does_not_count_as_one()
    {
        var device = new Device();

        "Given an export of 'Ideas' that the device could not save"
            .x(async () => await device.Write("Ideas").RefuseToSave().ExportAsync("Ideas"));

        "When the user opens its export again"
            .x(() => device.OpenExport("Ideas"));

        "Then the full warning of the first export shows, without a last format"
            .x(() =>
            {
                device.ExportSheet?.Warning.ShouldBe(ExportWarning.FullUnread);
                device.ExportSheet?.LastFormat.ShouldBeNull();
            });
    }

    [Scenario]
    public void D_180_After_one_export_the_export_of_any_other_item_shows_the_short_warning()
    {
        var device = new Device();

        "Given 'Ideas' exported, and 'Reading' never exported"
            .x(async () => await device.Write("Ideas", "Reading").ExportAsync("Ideas"));

        "When the user opens the export of 'Reading'"
            .x(() => device.OpenExport("Reading"));

        "Then the short warning shows"
            .x(() => device.ExportSheet.ShouldNotBeNull().Warning.ShouldBe(ExportWarning.Brief));
    }

    [Scenario]
    public void D_180_A_warning_that_was_only_ticked_waits_to_be_read_again()
    {
        var device = new Device();

        "Given the first export of 'Ideas' closed after its warning was ticked"
            .x(() => device.Write("Ideas").OpenExport("Ideas").TickTheWarning().CloseTheSheet());

        "When the user opens the export of 'Ideas' again"
            .x(() => device.OpenExport("Ideas"));

        "Then the full warning waits to be read"
            .x(() => device.ExportSheet.ShouldNotBeNull().Warning.ShouldBe(ExportWarning.FullUnread));
    }

    [Scenario]
    [Trait("ADR", "ADR-078")]
    public void D_180_A_format_that_was_only_chosen_is_not_the_last_one()
    {
        var device = new Device();

        "Given the export of 'Ideas' closed after OPML was chosen"
            .x(() => device.Write("Ideas").OpenExport("Ideas").ChooseFormat(FormatChoice.Opml).CloseTheSheet());

        "When the user opens the export of 'Ideas' again"
            .x(() => device.OpenExport("Ideas"));

        "Then Markdown is chosen, without a last time"
            .x(() =>
            {
                device.ExportSheet.ShouldNotBeNull().Format.ShouldBe(FormatChoice.Markdown);
                device.ExportSheet.ShouldNotBeNull().LastFormat.ShouldBeNull();
            });
    }

    [Scenario]
    public void D_180_An_explained_warning_is_one_line_again_in_the_next_export()
    {
        var device = new Device();

        "Given a later export of 'Ideas' closed after its warning was explained"
            .x(async () =>
            {
                await device.Write("Ideas").ExportAsync("Ideas");
                device.OpenExport("Ideas").AskWhatThisMeans().CloseTheSheet();
            });

        "When the user opens the export of 'Ideas' again"
            .x(() => device.OpenExport("Ideas"));

        "Then the short warning shows"
            .x(() => device.ExportSheet.ShouldNotBeNull().Warning.ShouldBe(ExportWarning.Brief));
    }

    [Scenario]
    public void D_180_As_last_time_is_the_items_own_format_after_two_saves_that_ended_in_the_other_order()
    {
        var device = new Device();

        "Given 'Reading' exported as OPML while the file of 'Ideas' was still being saved as Markdown"
            .x(async () =>
            {
                device.Write("Ideas", "Reading").HoldTheNextSave();
                var first = device.ExportAsync("Ideas");
                await device.OpenExport("Reading").ChooseFormat(FormatChoice.Opml).TickTheWarning().ExportAsync();
                device.FinishTheHeldSave();
                await first;
            });

        "When the user opens the export of 'Ideas'"
            .x(() => device.OpenExport("Ideas"));

        "Then Markdown is marked as last time"
            .x(() => device.ExportSheet.ShouldNotBeNull().LastFormat.ShouldBe(FormatChoice.Markdown));
    }

    [Scenario]
    [Trait("ADR", "ADR-078")]
    public void D_180_After_an_import_the_format_of_the_last_export_is_still_marked()
    {
        var device = new Device();

        "Given 'Ideas' exported as OPML, and a file imported into it afterwards"
            .x(async () =>
            {
                await device.Write("Ideas").OpenExport("Ideas").ChooseFormat(FormatChoice.Opml).TickTheWarning().ExportAsync();
                await device.ImportFileAsync("Ideas", "plan.opml", """<opml><body><outline text="Plan"/></body></opml>""");
            });

        "When the user opens the export of 'Ideas' again"
            .x(() => device.OpenExport("Ideas"));

        "Then OPML is marked as last time"
            .x(() => device.ExportSheet.ShouldNotBeNull().LastFormat.ShouldBe(FormatChoice.Opml));
    }

    [Scenario]
    [Trait("ADR", "ADR-078")]
    public void D_180_After_an_import_the_next_export_still_shows_the_short_warning()
    {
        var device = new Device();

        "Given 'Ideas' exported, and a file imported into it afterwards"
            .x(async () =>
            {
                await device.Write("Ideas").ExportAsync("Ideas");
                await device.ImportFileAsync("Ideas", "plan.opml", """<opml><body><outline text="Plan"/></body></opml>""");
            });

        "When the user opens the export of 'Ideas' again"
            .x(() => device.OpenExport("Ideas"));

        "Then the short warning shows"
            .x(() => device.ExportSheet.ShouldNotBeNull().Warning.ShouldBe(ExportWarning.Brief));
    }

    [Scenario]
    public void D_208_The_number_of_items_follows_an_import_that_ends_in_the_same_item()
    {
        var device = new Device();
        int? before = null;

        "Given the export of 'Ideas' open while a file with two items is still being added to it"
            .x(async () =>
            {
                await device.Write("Ideas").ChooseFileAsync("Ideas", "plan.opml", """<opml><body><outline text="Plan"><outline text="Step"/></outline></body></opml>""");
                device.StartASlowImport().OpenExport("Ideas");
                before = device.ExportSheet?.Items.Value;
            });

        "When the import ends"
            .x(async () => await device.FinishItAsync());

        "Then the sheet counts three items instead of one"
            .x(() => (before, device.ExportSheet?.Items.Value).ShouldBe((1, 3)));
    }

    [Scenario]
    public void D_180_The_sheet_counts_the_branch_of_its_own_item_after_another_one_was_open()
    {
        var device = new Device();
        int? before = null;

        "Given the export of 'Ideas' with one item inside closed again"
            .x(() =>
            {
                before = device.Write("Ideas", "  Draft", "Reading").OpenExport("Ideas").ExportSheet?.Items.Value;
                device.CloseTheSheet();
            });

        "When the user opens the export of 'Reading'"
            .x(() => device.OpenExport("Reading"));

        "Then the sheet counts one item instead of two"
            .x(() => (before, device.ExportSheet?.Items.Value).ShouldBe((2, 1)));
    }

    [Scenario]
    [Trait("ADR", "ADR-078")]
    public void D_208_As_last_time_stays_as_the_sheet_opened_when_an_earlier_export_ends()
    {
        var device = new Device();
        Task first = Task.CompletedTask;

        "Given the export of 'Ideas' open again while its first file is still being saved"
            .x(() =>
            {
                device.Write("Ideas").HoldTheNextSave();
                first = device.ExportAsync("Ideas");
                device.OpenExport("Ideas");
            });

        "When the save ends"
            .x(async () =>
            {
                device.FinishTheHeldSave();
                await first;
            });

        "Then no format is marked as last time"
            .x(() => device.ExportSheet.ShouldNotBeNull().LastFormat.ShouldBeNull());
    }

    [Scenario]
    public void D_180_Opening_the_export_a_second_time_starts_it_afresh()
    {
        var device = new Device();

        "Given the first export of 'Ideas' open with its warning ticked"
            .x(() => device.Write("Ideas").OpenExport("Ideas").TickTheWarning());

        "When the export of 'Ideas' is opened again"
            .x(() => device.OpenExportOfTheSelection());

        "Then the full warning waits to be read"
            .x(() => device.ExportSheet.ShouldNotBeNull().Warning.ShouldBe(ExportWarning.FullUnread));
    }
}
