using LambdaTale;
using ThoughtTree.Client.App.Export;
using ThoughtTree.Client.App.Outline;
using ThoughtTree.Client.App.Specs.Support;

namespace ThoughtTree.Client.App.Specs.Export;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-041")]
public sealed class ShowingTheExportMessageSpecs
{
    [Scenario]
    public void D_180_After_the_export_a_message_names_the_file_and_the_number_of_items()
    {
        var device = new Device();

        "Given 'Ideas' with 'Draft' inside it"
            .x(() => device.Write("Ideas", "  Draft"));

        "When the user exports 'Ideas'"
            .x(async () => await device.ExportAsync("Ideas"));

        "Then the message names two items and the file"
            .x(() => device.Message.ShouldBe(new ExportMessage(new ItemCount(2), new ReadableFileName("Ideas-UNENCRYPTED.md"))));
    }

    [Scenario]
    public void D_128_A_file_that_could_not_be_saved_is_said()
    {
        var device = new Device();

        "Given a device that cannot save files"
            .x(() => device.Write("Ideas").RefuseToSave());

        "When the user exports 'Ideas'"
            .x(async () => await device.ExportAsync("Ideas"));

        "Then the message says that the file was not saved"
            .x(() => device.Message.ShouldBe(new NotSavedMessage()));
    }

    [Scenario]
    public void D_207_The_message_goes_away_at_the_next_action()
    {
        var device = new Device();

        "Given 'Ideas' exported with its message showing"
            .x(async () => await device.Write("Ideas", "Reading").ExportAsync("Ideas"));

        "When the user selects 'Reading'"
            .x(() => device.SelectItem("Reading"));

        "Then no message shows"
            .x(() => device.Message.ShouldBeNull());
    }

    [Scenario]
    public void D_207_The_message_comes_when_the_save_ends_and_leaves_a_title_in_editing()
    {
        var device = new Device();
        Task export = Task.CompletedTask;

        "Given 'Reading' being edited to 'Books' while the file of 'Ideas' is still being saved"
            .x(() =>
            {
                device.Write("Ideas", "Reading").HoldTheNextSave();
                export = device.ExportAsync("Ideas");
                device.Edit("Reading").Type("Books");
            });

        "When the save ends"
            .x(async () =>
            {
                device.FinishTheHeldSave();
                await export;
            });

        "Then the message shows, and 'Books' is still being edited"
            .x(() =>
            {
                device.Message.ShouldBeOfType<ExportMessage>();
                device.Outline.ShouldBe("- Ideas\n- Books|");
            });
    }

    [Scenario]
    public void D_207_The_message_comes_when_the_save_ends_and_leaves_another_export_open()
    {
        var device = new Device();
        Task export = Task.CompletedTask;

        "Given the export of 'Reading' open while the file of 'Ideas' is still being saved"
            .x(() =>
            {
                device.Write("Ideas", "Reading").HoldTheNextSave();
                export = device.ExportAsync("Ideas");
                device.OpenExport("Reading");
            });

        "When the save ends"
            .x(async () =>
            {
                device.FinishTheHeldSave();
                await export;
            });

        "Then the message names the file of 'Ideas', and the export of 'Reading' is still open"
            .x(() =>
            {
                device.Message.ShouldBe(new ExportMessage(new ItemCount(1), new ReadableFileName("Ideas-UNENCRYPTED.md")));
                device.ExportSheet.ShouldNotBeNull().Subject.Text.ShouldBe("Reading");
            });
    }

    [Scenario]
    public void D_207_The_message_goes_away_when_the_next_export_opens()
    {
        var device = new Device();

        "Given the message about 'Ideas' showing over the open item menu of 'Reading'"
            .x(async () =>
            {
                device.Write("Ideas", "Reading").HoldTheNextSave();
                var export = device.ExportAsync("Ideas");
                device.SelectItem("Reading").OpenItemMenu().FinishTheHeldSave();
                await export;
            });

        "When the user opens the export of 'Reading'"
            .x(() => device.OpenExportOfTheSelection());

        "Then no message shows"
            .x(() => device.Message.ShouldBeNull());
    }

    [Scenario]
    public void D_207_The_message_goes_away_when_a_format_is_chosen()
    {
        var device = new Device();

        "Given the message about 'Ideas' showing over the open export of 'Reading'"
            .x(async () =>
            {
                device.Write("Ideas", "Reading").HoldTheNextSave();
                var export = device.ExportAsync("Ideas");
                device.OpenExport("Reading").FinishTheHeldSave();
                await export;
            });

        "When the user chooses OPML"
            .x(() => device.ChooseFormat(FormatChoice.Opml));

        "Then no message shows"
            .x(() => device.Message.ShouldBeNull());
    }
}
