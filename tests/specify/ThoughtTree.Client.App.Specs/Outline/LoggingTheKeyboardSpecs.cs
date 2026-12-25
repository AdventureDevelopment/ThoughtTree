using LambdaTale;
using ThoughtTree.Client.App.Outline;
using ThoughtTree.Client.App.Specs.Support;

namespace ThoughtTree.Client.App.Specs.Outline;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-051")]
public sealed class LoggingTheKeyboardSpecs
{
    [Scenario]
    [InlineData(KeyboardInUse.None, KeyboardInUse.OnScreen, "app.page.show-keyboard")]
    [InlineData(KeyboardInUse.OnScreen, KeyboardInUse.None, "app.page.hide-keyboard")]
    [InlineData(KeyboardInUse.OnScreen, KeyboardInUse.Hardware, "app.page.hide-keyboard")]
    public void D_205_The_keyboard_on_screen_is_logged_when_it_comes_and_goes(KeyboardInUse before, KeyboardInUse after, string line)
    {
        Device device = default!;

        "Given a preview"
            .x(async () => device = (await Device.InAPreviewAsync()).ReportKeyboard(before));

        "When the keyboard changes"
            .x(() => device.ReportKeyboard(after));

        "Then the log says so"
            .x(() => device.LinesWithoutTime[^1].ShouldBe(line));
    }

    [Scenario]
    public void D_205_A_hardware_keyboard_leaves_no_line()
    {
        Device device = default!;

        "Given a preview"
            .x(async () => device = await Device.InAPreviewAsync());

        "When a hardware keyboard is used"
            .x(() => device.ReportKeyboard(KeyboardInUse.Hardware));

        "Then the log has no line for a keyboard"
            .x(() => device.Log.ShouldNotContain("keyboard"));
    }
}
