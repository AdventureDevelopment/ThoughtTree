using LambdaTale;
using ThoughtTree.Client.App.Outline;
using ThoughtTree.Client.App.Specs.Support;

namespace ThoughtTree.Client.App.Specs.Focus;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-041")]
[Trait("ADR", "ADR-042")]
public sealed class ShowingTheKeyboardInUseSpecs
{
    [Scenario]
    public void D_152_Before_the_page_reports_a_keyboard_no_keyboard_is_in_use()
    {
        Device device = default!;

        "When the app starts"
            .x(() => device = new Device());

        "Then no keyboard is in use"
            .x(() => device.KeyboardInUse.ShouldBe(KeyboardInUse.None));
    }

    [Scenario]
    public void D_152_The_keyboard_last_reported_by_the_page_is_in_use()
    {
        var device = new Device();

        "Given the page reported a hardware keyboard"
            .x(() => device.ReportKeyboard(KeyboardInUse.Hardware));

        "When the page reports the on-screen keyboard"
            .x(() => device.ReportKeyboard(KeyboardInUse.OnScreen));

        "Then the on-screen keyboard is in use"
            .x(() => device.KeyboardInUse.ShouldBe(KeyboardInUse.OnScreen));
    }
}
