using LambdaTale;
using ThoughtTree.Client.App.Diagnostics;
using ThoughtTree.Client.App.Outline;
using ThoughtTree.Client.App.Specs.Support;

namespace ThoughtTree.Client.App.Specs.Diagnostics;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-051")]
public sealed class ReadingTheAppLogSpecs
{
    [Scenario]
    public void D_205_After_copying_the_sheet_closes_with_a_message_and_the_log_stays()
    {
        Device device = default!;

        "Given a preview with 'Ideas' selected and the app log open"
            .x(async () => device = (await Device.InAPreviewAsync()).Write("Ideas").OpenAppLog());

        "When the user copies the log"
            .x(async () => await device.CopyTheLogAsync());

        "Then the outline is back with a message, and the log is still there"
            .x(() =>
            {
                device.AppLogSheet.ShouldBeNull();
                device.Message.ShouldBeOfType<LogCopiedMessage>();
                device.Selected.ShouldBe("Ideas");
                device.Log.ShouldContain("app.item.create");
            });
    }

    [Scenario]
    public void D_205_Where_the_browser_refuses_to_copy_the_sheet_stays_and_says_so()
    {
        Device device = default!;

        "Given a preview with the app log open"
            .x(async () => device = (await Device.InAPreviewAsync()).OpenAppLog());

        "When the browser refuses the clipboard"
            .x(async () => await device.LetTheBrowserRefuseTheCopyAsync());

        "Then the sheet says so"
            .x(() => device.AppLogSheet!.Answer.ShouldBe(SheetAnswer.CopyRefused));
    }

    [Scenario]
    public void D_205_The_devices_back_closes_the_sheet()
    {
        Device device = default!;

        "Given a preview with 'Ideas' selected and the app log open"
            .x(async () => device = (await Device.InAPreviewAsync()).Write("Ideas").OpenAppLog());

        "When the user goes back with the device"
            .x(() => device.GoBackFromTheSheet());

        "Then the sheet is closed with the keyboard on the line"
            .x(() =>
            {
                device.AppLogSheet.ShouldBeNull();
                device.KeyboardTarget.ShouldBe(KeyboardTarget.Line);
            });
    }
}
