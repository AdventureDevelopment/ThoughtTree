using LambdaTale;
using ThoughtTree.Client.App.Diagnostics;
using ThoughtTree.Client.App.Specs.Support;

namespace ThoughtTree.Client.App.Specs.Diagnostics;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-051")]
public sealed class SwitchingTheLogSpecs
{
    private const string Nothing = "thoughttree-app-log 2";

    [Scenario]
    public void D_205_Everywhere_else_the_log_is_off_and_nothing_is_noted_or_kept()
    {
        Device device = default!;

        "Given the app outside the previews and the test site"
            .x(async () => device = await Device.InProductionAsync());

        "When the user writes 'Ideas' and opens the app log"
            .x(() => device.Write("Ideas").OpenAppLog());

        "Then the sheet shows it off and without lines, and nothing was written to the device"
            .x(() =>
            {
                device.AppLogSheet!.Keeping.ShouldBe(LogKeeping.Off);
                device.ShownLog.ShouldBe(Nothing);
                device.LogWrites.ShouldBe(0);
            });
    }

    [Scenario]
    public void D_205_Switched_on_the_log_begins_there_with_device_app_and_tree()
    {
        Device device = default!;

        "Given the app log open and off, 42 seconds after loading"
            .x(async () => device = (await Device.InProductionAsync()).Wait(TimeSpan.FromSeconds(42)).OpenAppLog());

        "When the user switches it on"
            .x(async () => await device.SwitchTheLogAsync());

        "Then the log begins there"
            .x(() =>
            {
                device.AppLogSheet!.Keeping.ShouldBe(LogKeeping.On);
                device.LogLines[1].ShouldBe("42.000 app.log.switch-on");
                device.LogLines[2].ShouldStartWith("42.000 app.log.describe-device");
                device.LogLines[3].ShouldContain("environment=unknown");
            });
    }

    [Scenario]
    public void D_205_The_tap_that_switches_the_log_on_is_its_first_line()
    {
        Device device = default!;

        "Given the app log open and off"
            .x(async () => device = (await Device.InProductionAsync()).OpenAppLog());

        "When the user taps the switch"
            .x(async () => await device.TapTheLogsSwitchAsync());

        "Then the log begins with that tap"
            .x(() => device.LoggedNames[0].ShouldBe("user.log.switch-on by=tap on=sheet-option"));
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
    public void D_205_Switched_off_again_nothing_new_is_added_and_the_lines_stay()
    {
        Device device = default!;
        var kept = "";

        "Given the log switched on and off again"
            .x(async () =>
            {
                device = await (await Device.InProductionAsync()).OpenAppLog().SwitchTheLogAsync();
                await device.SwitchTheLogAsync();
                kept = device.Log;
            });

        "When the user goes on working"
            .x(() => device.CloseTheSheet().Write("Ideas"));

        "Then the log is as it was, with the switching off as its last line"
            .x(() =>
            {
                device.Log.ShouldBe(kept);
                device.LoggedNames[^1].ShouldBe("app.log.switch-off");
            });
    }

    [Scenario]
    public void D_205_On_the_test_site_the_log_is_always_on()
    {
        Device device = default!;

        "Given the app on the test site"
            .x(async () => device = await Device.OnTheTestSiteAsync());

        "When the user opens the app log"
            .x(() => device.OpenAppLog());

        "Then it is always on, and the log names the place"
            .x(() =>
            {
                device.AppLogSheet!.Keeping.ShouldBe(LogKeeping.Always);
                device.ShownLog.ShouldContain("environment=test");
            });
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
