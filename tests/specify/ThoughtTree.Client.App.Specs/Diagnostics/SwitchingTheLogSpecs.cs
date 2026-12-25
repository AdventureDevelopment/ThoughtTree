using LambdaTale;
using ThoughtTree.Client.App.Diagnostics;
using ThoughtTree.Client.App.Specs.Support;

namespace ThoughtTree.Client.App.Specs.Diagnostics;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-051")]
public sealed class SwitchingTheLogSpecs
{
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
            .x(() => device.LinesWithoutTime[0].ShouldBe("user.log.switch-on by=tap on=sheet-option"));
    }

    [Scenario]
    public void D_205_The_tap_that_switches_the_log_off_is_its_last_line()
    {
        Device device = default!;

        "Given the app log open and on"
            .x(async () => device = await (await Device.InProductionAsync()).OpenAppLog().SwitchTheLogAsync());

        "When the user taps the switch"
            .x(async () => await device.TapTheLogsSwitchAsync());

        "Then the log is off and ends with that tap"
            .x(() =>
            {
                device.LogKeeping.ShouldBe(LogKeeping.Off);
                device.LinesWithoutTime[^1].ShouldBe("user.log.switch-off by=tap on=sheet-option");
            });
    }
}
