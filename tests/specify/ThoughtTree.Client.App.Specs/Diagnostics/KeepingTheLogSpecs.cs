using LambdaTale;
using ThoughtTree.Client.App.Diagnostics;
using ThoughtTree.Client.App.Specs.Support;

namespace ThoughtTree.Client.App.Specs.Diagnostics;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-051")]
[Trait("ADR", "ADR-088")]
public sealed class KeepingTheLogSpecs
{
    [Scenario]
    public void D_205_After_a_loading_that_was_closed_the_next_one_says_so_below_the_earlier_lines()
    {
        Device before = default!;
        Device after = default!;

        "Given a preview that was used and closed"
            .x(async () => before = (await Device.InAPreviewAsync()).Write("Ideas").Report(page =>
            {
                page.Closing();
                page.Left();
            }));

        "When it is loaded again"
            .x(async () => after = await before.LoadAgainInAPreviewAsync());

        "Then the earlier lines come first, then an empty line and the new loading"
            .x(() =>
            {
                after.Log.ShouldStartWith(before.Log);
                after.Log[before.Log.Length..].ShouldStartWith("\n\n0.000 app.loaded previous=closed");
            });
    }

    [Scenario]
    public void D_205_After_a_loading_that_ended_without_being_closed_the_next_one_says_so()
    {
        Device before = default!;
        Device after = default!;

        "Given a preview in which an import was started"
            .x(async () =>
            {
                before = (await Device.InAPreviewAsync()).Write("Ideas");
                await before.ChooseFileAsync("Ideas", "garden.md", "# Garden\n");
                before.StartASlowImport();
            });

        "When the device ends the app and it is loaded again"
            .x(async () => after = await before.LoadAgainInAPreviewAsync());

        "Then the last line before is the start of the work, and the new loading names the missing close"
            .x(() =>
            {
                after.Log.ShouldContain("import.add.start");
                after.Log.ShouldContain("app.loaded previous=not-closed");
            });
    }

    [Scenario]
    public void D_205_An_action_is_kept_at_once()
    {
        Device device = default!;

        "Given a preview"
            .x(async () => device = await Device.InAPreviewAsync());

        "When the user opens More"
            .x(() => device.TapOn("more", phone => phone.OpenMore()));

        "Then the line is kept without waiting"
            .x(() => device.StoredLog.ShouldContain("user.open-more by=tap on=more"));
    }

    [Scenario]
    public void D_205_Other_lines_are_kept_within_a_second()
    {
        Device device = default!;

        "Given a preview in which the device was turned"
            .x(async () => device = (await Device.InAPreviewAsync()).Report(page => page.Turned(ScreenTurn.Landscape)));

        "When a second has passed"
            .x(() => device.Wait(TimeSpan.FromSeconds(1)));

        "Then the line is kept"
            .x(() => device.StoredLog.ShouldContain("app.rotated to=landscape"));
    }

    [Scenario]
    public void D_205_The_oldest_lines_go_first_when_the_log_is_full()
    {
        Device device = default!;

        "Given a preview"
            .x(async () => device = await Device.InAPreviewAsync());

        "When it logs 5,200 lines"
            .x(() => device.Report(page => Enumerable.Range(1, 5_200).ToList().ForEach(number => page.Turned(number % 2 == 0 ? ScreenTurn.Portrait : ScreenTurn.Landscape))));

        "Then no more than 5,000 lines are left, with what device it is and how many lines were dropped"
            .x(() =>
            {
                device.LoggedNames.Count.ShouldBeInRange(4_800, 5_001);
                device.Log.ShouldContain("app.device platform=android");
                device.Log.ShouldContain("log.dropped lines=300");
            });
    }

    [Scenario]
    public void D_205_Pages_of_an_unknown_format_are_removed()
    {
        Device device = default!;

        "Given a device that keeps a page of a later format"
            .x(async () => device = await Device.InAPreviewWithAStoredPageAsync("9-later", "from a later version"));

        "When a second has passed"
            .x(() => device.Wait(TimeSpan.FromSeconds(1)));

        "Then the page is gone and the log does not show it"
            .x(() =>
            {
                device.StoredLog.ShouldNotContain("later version");
                device.Log.ShouldNotContain("later version");
            });
    }

    [Scenario]
    public void D_205_Pages_of_an_unknown_format_are_removed_also_while_the_log_is_off()
    {
        Device device = default!;

        "Given a device whose log is off and that keeps a page of a later format"
            .x(async () => device = await Device.InProductionWithAStoredPageAsync("9-later", "from a later version"));

        "When a second has passed"
            .x(() => device.Wait(TimeSpan.FromSeconds(1)));

        "Then the page is gone and the log is still off"
            .x(() =>
            {
                device.StoredLog.ShouldBeEmpty();
                device.LogKeeping.ShouldBe(LogKeeping.Off);
            });
    }

    [Scenario]
    public void D_205_After_a_write_that_failed_nothing_more_is_written()
    {
        Device device = default!;
        var writesUpToTheFailure = 0;

        "Given a preview whose browser stopped keeping the log when the user opened More"
            .x(async () =>
            {
                device = (await Device.InAPreviewAsync()).StopKeepingTheLog().OpenMore();
                writesUpToTheFailure = device.LogWrites;
            });

        "When the page reports a turn, More is closed and a second passes"
            .x(() => device.Report(page => page.Turned(ScreenTurn.Landscape)).CloseMore().Wait(TimeSpan.FromSeconds(1)));

        "Then nothing was written again, and the log goes on"
            .x(() =>
            {
                device.LogWrites.ShouldBe(writesUpToTheFailure);
                device.Log.ShouldContain("app.rotated to=landscape");
            });
    }

    [Scenario]
    public void D_205_Where_the_browser_keeps_nothing_the_sheet_says_so_and_logging_goes_on()
    {
        Device device = default!;

        "Given a preview in a browser that keeps nothing"
            .x(async () => device = await Device.InAPreviewThatKeepsNothingAsync());

        "When the user opens the app log"
            .x(() => device.OpenAppLog());

        "Then the sheet knows that nothing is kept, and shows the log"
            .x(() =>
            {
                device.AppLogSheet!.Storage.ShouldBe(LogStorage.NotKept);
                device.ShownLog.ShouldContain("app.loaded");
            });
    }
}
