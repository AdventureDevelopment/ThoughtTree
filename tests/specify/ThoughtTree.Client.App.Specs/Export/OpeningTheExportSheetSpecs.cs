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
}
