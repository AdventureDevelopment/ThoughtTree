using LambdaTale;
using ThoughtTree.Client.App.Export;
using ThoughtTree.Client.App.Specs.Support;

namespace ThoughtTree.Client.App.Specs.Export;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-051")]
public sealed class LoggingAnExportSpecs
{
    [Scenario]
    public void D_205_An_export_is_logged_with_its_event_and_its_message()
    {
        Device device = default!;
        var before = 0;

        "Given a preview with 'Ideas'"
            .x(async () =>
            {
                device = (await Device.InAPreviewAsync()).Write("Ideas");
                before = device.LinesWithoutTime.Count;
            });

        "When the user exports 'Ideas'"
            .x(async () => await device.ExportAsync("Ideas"));

        "Then the log has the kind of event and the kind of message, and nothing of the title"
            .x(() =>
            {
                device.LinesWithoutTime.Skip(before).ShouldContain("app.item.export");
                device.LinesWithoutTime.Skip(before).ShouldContain("app.page.show-message kind=exported");
                device.Log.ShouldNotContain("Ideas");
            });
    }

    [Scenario]
    public void D_205_Opening_the_export_is_logged_with_its_cause()
    {
        Device device = default!;

        "Given a preview with the item menu of 'Ideas' open"
            .x(async () => device = (await Device.InAPreviewAsync()).Write("Ideas").SelectItem("Ideas").OpenItemMenu());

        "When the user taps Export"
            .x(() => device.TapOn("open-export", phone => phone.OpenExportOfTheSelection()));

        "Then the log has the opening with its tap, and what is on screen"
            .x(() => device.LinesWithoutTime.TakeLast(2).ShouldBe(["user.export.open by=tap on=open-export", "app.page.draw rows=2"]));
    }

    [Scenario]
    public void D_205_Choosing_a_format_is_logged_with_its_cause_and_without_the_format()
    {
        Device device = default!;

        "Given a preview with the export of 'Ideas' open"
            .x(async () => device = (await Device.InAPreviewAsync()).Write("Ideas").OpenExport("Ideas"));

        "When the user taps OPML"
            .x(() => device.TapOn("sheet-option", phone => phone.ChooseFormat(FormatChoice.Opml)));

        "Then the log has the choosing with its tap, and what is on screen"
            .x(() => device.LinesWithoutTime.TakeLast(2).ShouldBe(["user.export.choose-format by=tap on=sheet-option", "app.page.draw rows=2"]));
    }

    [Scenario]
    public void D_205_Ticking_the_warning_is_logged_with_its_cause()
    {
        Device device = default!;

        "Given a preview with the first export of 'Ideas' open"
            .x(async () => device = (await Device.InAPreviewAsync()).Write("Ideas").OpenExport("Ideas"));

        "When the user ticks the warning"
            .x(() => device.TapOn("sheet-option", phone => phone.TickTheWarning()));

        "Then the log has the confirming with its tap, and what is on screen"
            .x(() => device.LinesWithoutTime.TakeLast(2).ShouldBe(["user.export.confirm-warning by=tap on=sheet-option", "app.page.draw rows=2"]));
    }

    [Scenario]
    public void D_205_Asking_what_the_warning_means_is_logged_with_its_cause()
    {
        Device device = default!;

        "Given a preview with a later export of 'Ideas' open"
            .x(async () =>
            {
                device = (await Device.InAPreviewAsync()).Write("Ideas");
                await device.ExportAsync("Ideas");
                device.OpenExport("Ideas");
            });

        "When the user taps What this means"
            .x(() => device.TapOn("sheet-link", phone => phone.AskWhatThisMeans()));

        "Then the log has the question with its tap, and what is on screen"
            .x(() => device.LinesWithoutTime.TakeLast(2).ShouldBe(["user.export.explain-warning by=tap on=sheet-link", "app.page.draw rows=2"]));
    }

    [Scenario]
    public void D_205_Saving_is_logged_with_its_cause_before_the_event_and_the_message()
    {
        Device device = default!;

        "Given a preview with the export of 'Ideas' open and its warning ticked"
            .x(async () => device = (await Device.InAPreviewAsync()).Write("Ideas").OpenExport("Ideas").TickTheWarning());

        "When the user taps Export unencrypted"
            .x(() => device.TapOn("sheet-answer", phone => _ = phone.ExportAsync()));

        "Then the log has the saving with its tap, the event, the message and what is on screen, in this order"
            .x(() => device.LinesWithoutTime.TakeLast(4).ShouldBe(
                ["user.export.save by=tap on=sheet-answer", "app.item.export", "app.page.show-message kind=exported", "app.page.draw rows=2"]));
    }

    [Scenario]
    public void D_205_A_file_that_could_not_be_saved_is_logged_with_its_message_and_without_an_event()
    {
        Device device = default!;

        "Given a preview on a device that cannot save files, with the export of 'Ideas' open and its warning ticked"
            .x(async () => device = (await Device.InAPreviewAsync()).RefuseToSave().Write("Ideas").OpenExport("Ideas").TickTheWarning());

        "When the user taps Export unencrypted"
            .x(() => device.TapOn("sheet-answer", phone => _ = phone.ExportAsync()));

        "Then the log has the saving with its tap, the message and what is on screen, and no event"
            .x(() => device.LinesWithoutTime.TakeLast(3).ShouldBe(["user.export.save by=tap on=sheet-answer", "app.page.show-message kind=not-saved", "app.page.draw rows=2"]));
    }

    [Scenario]
    public void D_205_Closing_the_export_is_logged_with_its_cause()
    {
        Device device = default!;

        "Given a preview with the export of 'Ideas' open"
            .x(async () => device = (await Device.InAPreviewAsync()).Write("Ideas").OpenExport("Ideas"));

        "When the user taps Close"
            .x(() => device.TapOn("sheet-close", phone => phone.CloseTheSheet()));

        "Then the log has the closing with its tap, and what is on screen"
            .x(() => device.LinesWithoutTime.TakeLast(2).ShouldBe(["user.page.close-sheet by=tap on=sheet-close", "app.page.draw rows=2"]));
    }

    [Scenario]
    public void D_207_The_event_and_the_message_are_logged_when_the_save_ends()
    {
        Device device = default!;
        Task export = Task.CompletedTask;

        "Given a preview in which the user selected 'Reading' while the file of 'Ideas' is still being saved"
            .x(async () =>
            {
                device = (await Device.InAPreviewAsync()).Write("Ideas", "Reading").HoldTheNextSave();
                export = device.ExportAsync("Ideas");
                device.SelectItem("Reading");
            });

        "When the save ends"
            .x(async () =>
            {
                device.FinishTheHeldSave();
                await export;
            });

        "Then the log has both after what the user did meanwhile"
            .x(() => device.LinesWithoutTime.TakeLast(4).ShouldBe(["app.export.save", "app.item.tap", "app.item.export", "app.page.show-message kind=exported"]));
    }

    [Scenario]
    public void D_205_A_save_asked_for_before_the_tick_is_logged_without_event_and_message()
    {
        Device device = default!;

        "Given a preview with the first export of 'Ideas' open and its warning not ticked"
            .x(async () => device = (await Device.InAPreviewAsync()).Write("Ideas").OpenExport("Ideas"));

        "When the user taps Export unencrypted"
            .x(() => device.TapOn("sheet-answer", phone => _ = phone.ExportAsync()));

        "Then the log has the asking with its tap, and what is on screen"
            .x(() => device.LinesWithoutTime.TakeLast(2).ShouldBe(["user.export.save by=tap on=sheet-answer", "app.page.draw rows=2"]));
    }
}
