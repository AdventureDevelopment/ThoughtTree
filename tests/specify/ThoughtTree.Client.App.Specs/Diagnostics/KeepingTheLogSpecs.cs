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
                after.Log[before.Log.Length..].ShouldStartWith("\n\n0.000 app.page.open previous=closed");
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
                var ofBothRuns = after.Log.Split("\n\n");
                ofBothRuns[0].Split('\n')[^1].ShouldContain("app.import.add.start");
                ofBothRuns[1].ShouldStartWith("0.000 app.page.open previous=not-closed");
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
            .x(() => device.StoredLog.ShouldContain("user.menu.open-more by=tap on=more"));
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
            .x(() => device.StoredLog.ShouldContain("app.page.rotate to=landscape"));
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
                device.LinesWithoutTime.Count.ShouldBeInRange(4_800, 5_001);
                device.Log.ShouldContain("app.log.describe-device platform=android");
                device.Log.ShouldContain("app.log.drop-lines lines=300");
            });
    }

    [Scenario]
    public void D_205_Pages_of_an_unknown_format_are_removed()
    {
        Device device = default!;

        "When the app is loaded in a preview on a device that keeps a page of a later format"
            .x(async () => device = await Device.InAPreviewWithAStoredPageAsync("9-later", "from a later version"));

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

        "When the app is loaded on a device whose log is off and that keeps a page of a later format"
            .x(async () => device = await Device.InProductionWithAStoredPageAsync("9-later", "from a later version"));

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

        "When the log would keep its next lines"
            .x(() => device.Report(page => page.Turned(ScreenTurn.Landscape)).CloseMore().Wait(TimeSpan.FromSeconds(1)));

        "Then nothing was written again, and the log goes on"
            .x(() =>
            {
                device.LogWrites.ShouldBe(writesUpToTheFailure);
                device.Log.ShouldContain("app.page.rotate to=landscape");
            });
    }

    [Scenario]
    public void D_205_It_stays_on_when_the_app_is_loaded_again()
    {
        Device before = default!;
        Device after = default!;

        "Given the log switched on"
            .x(async () => before = await (await Device.InProductionAsync()).OpenAppLog().SwitchTheLogAsync());

        "When the app is loaded again"
            .x(async () => after = await before.LoadAgainAsync());

        "Then it goes on logging"
            .x(() => after.Log.ShouldContain("app.page.open previous=not-closed"));
    }

    [Scenario]
    public void D_205_Switched_off_in_one_tab_another_stops_with_its_next_lines()
    {
        Device other = default!;

        "Given two tabs with the app log open, and the log switched off in one of them"
            .x(async () =>
            {
                var one = await (await Device.InProductionAsync()).OpenAppLog().SwitchTheLogAsync();
                other = (await one.OpenASecondTabAsync()).OpenAppLog();
                await one.SwitchTheLogAsync();
            });

        "When the other has kept its next lines"
            .x(() => other.Report(page => page.Turned(ScreenTurn.Landscape)).Wait(TimeSpan.FromSeconds(1)));

        "Then it is off there too, its sheet says so, and nobody watches the page any more"
            .x(() =>
            {
                other.LogKeeping.ShouldBe(LogKeeping.Off);
                other.AppLogSheet!.Keeping.ShouldBe(LogKeeping.Off);
                other.IsWatched.ShouldBeFalse();
            });
    }

    [Scenario]
    public void D_205_What_another_tab_still_logs_does_not_switch_the_log_on_again()
    {
        Device one = default!;
        Device after = default!;

        "Given the log switched off in one of two tabs, after which the other kept further lines"
            .x(async () =>
            {
                one = await (await Device.InProductionAsync()).OpenAppLog().SwitchTheLogAsync();
                var other = await one.OpenASecondTabAsync();
                await one.SwitchTheLogAsync();
                other.Report(page => page.Turned(ScreenTurn.Landscape)).Wait(TimeSpan.FromSeconds(1));
            });

        "When the app is loaded again"
            .x(async () => after = await one.LoadAgainAsync());

        "Then the log is off"
            .x(() => after.LogKeeping.ShouldBe(LogKeeping.Off));
    }

    [Scenario]
    public void D_205_A_switch_counts_more_than_an_older_answer_of_the_store()
    {
        Device other = default!;

        "Given the log switched off in one tab, then off and on again in another whose lines the store has not yet answered"
            .x(async () =>
            {
                var one = await (await Device.InProductionAsync()).OpenAppLog().SwitchTheLogAsync();
                other = (await one.OpenASecondTabAsync()).OpenAppLog();
                await one.SwitchTheLogAsync();
                other.HoldTheAnswersOfTheStore().Report(page => page.Left());
                await other.SwitchTheLogAsync();
                await other.SwitchTheLogAsync();
            });

        "When the store answers"
            .x(() => other.LetTheStoreAnswer());

        "Then the log stays on"
            .x(() => other.LogKeeping.ShouldBe(LogKeeping.On));
    }
}
