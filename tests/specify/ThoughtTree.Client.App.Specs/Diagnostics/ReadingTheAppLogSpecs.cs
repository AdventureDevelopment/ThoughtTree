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
    public void D_205_Clearing_leaves_what_device_and_app_it_is()
    {
        Device device = default!;

        "Given a preview that was loaded twice, with the app log open"
            .x(async () => device = (await (await Device.InAPreviewAsync()).Write("Ideas").LoadAgainInAPreviewAsync()).Write("Plans").OpenAppLog());

        "When the user clears the log"
            .x(() => device.ClearTheLog());

        "Then only this loading's first lines and the clearing are left, on the device too"
            .x(() =>
            {
                device.AppLogSheet!.Clearing.ShouldBe(LogClearing.CanBeTakenBack);
                device.ShownLog.Split('\n').Length.ShouldBe(6);
                device.LoggedNames[^1].ShouldBe("log.cleared");
                device.StoredLog.ShouldNotContain("item.created");
            });
    }

    [Scenario]
    public void D_205_Undo_brings_the_cleared_lines_back()
    {
        Device device = default!;
        var shown = "";

        "Given a preview that was loaded twice, with its log cleared"
            .x(async () =>
            {
                device = (await (await Device.InAPreviewAsync()).Write("Ideas").LoadAgainInAPreviewAsync()).Write("Plans").OpenAppLog();
                shown = device.ShownLog;
                device.ClearTheLog();
            });

        "When the user takes it back"
            .x(() => device.UndoClearingTheLog());

        "Then the lines are there again, on the device too"
            .x(() =>
            {
                device.AppLogSheet!.Clearing.ShouldBe(LogClearing.NothingToBringBack);
                device.ShownLog.ShouldStartWith(shown);
                device.StoredLog.ShouldContain("item.created");
            });
    }

    [Scenario]
    public void D_205_Undo_stays_until_the_sheet_closes_whatever_else_is_done_in_it()
    {
        Device device = default!;

        "Given the log switched on and cleared, with a copy the browser refused"
            .x(async () => device = (await (await Device.InProductionAsync()).Write("Ideas").OpenAppLog().SwitchTheLogAsync()).ClearTheLog().LetTheBrowserRefuseTheCopy());

        "When the user switches the log off"
            .x(async () => await device.SwitchTheLogAsync());

        "Then the cleared lines can still be taken back"
            .x(() => device.AppLogSheet!.Clearing.ShouldBe(LogClearing.CanBeTakenBack));
    }

    [Scenario]
    public void D_205_Once_the_sheet_is_closed_clearing_cannot_be_taken_back()
    {
        Device device = default!;

        "Given a cleared log whose sheet was closed"
            .x(async () => device = (await Device.InAPreviewAsync()).Write("Ideas").OpenAppLog().ClearTheLog().CloseTheSheet().OpenAppLog());

        "When something asks for the cleared lines"
            .x(() => device.UndoClearingTheLog());

        "Then they stay gone"
            .x(() => device.Log.ShouldNotContain("item.created"));
    }

    [Scenario]
    public void D_205_After_copying_the_sheet_closes_with_a_message_and_the_log_stays()
    {
        Device device = default!;

        "Given a preview with 'Ideas' selected and the app log open"
            .x(async () => device = (await Device.InAPreviewAsync()).Write("Ideas").OpenAppLog());

        "When the user copies the log"
            .x(() => device.CopyTheLog());

        "Then the outline is back with a message, and the log is still there"
            .x(() =>
            {
                device.AppLogSheet.ShouldBeNull();
                device.Message.ShouldBeOfType<LogCopiedMessage>();
                device.Selected.ShouldBe("Ideas");
                device.Log.ShouldContain("item.created");
            });
    }

    [Scenario]
    public void D_205_Where_the_browser_refuses_to_copy_the_sheet_stays_and_says_so()
    {
        Device device = default!;

        "Given a preview with the app log open"
            .x(async () => device = (await Device.InAPreviewAsync()).OpenAppLog());

        "When the browser refuses the clipboard"
            .x(() => device.LetTheBrowserRefuseTheCopy());

        "Then the sheet says so"
            .x(() => device.AppLogSheet!.LastCopy.ShouldBe(CopyOutcome.Refused));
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
