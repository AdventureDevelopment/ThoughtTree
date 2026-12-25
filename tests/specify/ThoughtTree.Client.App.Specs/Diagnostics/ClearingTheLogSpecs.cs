using LambdaTale;
using ThoughtTree.Client.App.Diagnostics;
using ThoughtTree.Client.App.Specs.Support;

namespace ThoughtTree.Client.App.Specs.Diagnostics;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-051")]
public sealed class ClearingTheLogSpecs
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
                device.AppLogSheet!.Answer.ShouldBe(SheetAnswer.Cleared);
                device.ShownLog.Split('\n').Length.ShouldBe(6);
                device.LinesWithoutTime[^1].ShouldBe("app.log.clear");
                device.StoredLog.ShouldNotContain("app.item.create");
            });
    }

    [Scenario]
    public void D_205_Clearing_a_second_time_leaves_the_same_first_lines()
    {
        Device device = default!;
        var afterTheFirst = "";

        "Given a preview whose log was cleared, with the sheet still open"
            .x(async () =>
            {
                device = (await Device.InAPreviewAsync()).Write("Ideas").OpenAppLog().ClearTheLog();
                afterTheFirst = device.ShownLog;
            });

        "When the user clears the log"
            .x(() => device.ClearTheLog());

        "Then it reads as after the first time"
            .x(() => device.ShownLog.ShouldBe(afterTheFirst));
    }

    [Scenario]
    public void D_205_A_refused_copy_takes_the_place_of_the_message_that_the_log_was_cleared()
    {
        Device device = default!;

        "Given a cleared log with the sheet still open"
            .x(async () => device = (await Device.InAPreviewAsync()).OpenAppLog().ClearTheLog());

        "When the browser refuses the clipboard"
            .x(async () => await device.LetTheBrowserRefuseTheCopyAsync());

        "Then the sheet speaks of the copy only"
            .x(() => device.AppLogSheet!.Answer.ShouldBe(SheetAnswer.CopyRefused));
    }
    [Scenario]
    public void D_205_Clearing_also_deletes_what_another_tab_has_kept()
    {
        Device one = default!;
        Device other = default!;

        "Given a preview open in two tabs, with 'Plans' written in the second and the app log open in the first"
            .x(async () =>
            {
                one = (await Device.InAPreviewAsync()).OpenAppLog();
                other = (await one.LoadAgainInAPreviewAsync()).Write("Plans").Wait(TimeSpan.FromSeconds(1));
            });

        "When the user clears the log in the first"
            .x(() => one.ClearTheLog());

        "Then nothing of the second is kept any more"
            .x(() => other.StoredLog.ShouldNotContain("app.item.create"));
    }
}
