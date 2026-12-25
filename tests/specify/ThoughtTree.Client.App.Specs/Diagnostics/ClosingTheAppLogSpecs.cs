using LambdaTale;
using ThoughtTree.Client.App.Outline;
using ThoughtTree.Client.App.Specs.Support;

namespace ThoughtTree.Client.App.Specs.Diagnostics;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-051")]
public sealed class ClosingTheAppLogSpecs
{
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
