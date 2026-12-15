using LambdaTale;
using ThoughtTree.Client.App.Capture;
using ThoughtTree.Client.App.Outline;
using ThoughtTree.Client.App.Specs.Support;

namespace ThoughtTree.Client.App.Specs.Capture;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-066")]
public sealed class LeavingThePageSpecs
{
    [Scenario]
    public void D_54_Leaving_the_page_while_capturing_keeps_the_line_being_typed_in_the_sheet()
    {
        var device = new Device();

        "Given the capture sheet with 'Call Anna' typed"
            .x(() => device.Capture().Type("Call Anna"));

        "When the page goes to the background"
            .x(() => device.LeavePage());

        "Then the sheet still shows 'Call Anna' being typed"
            .x(() =>
            {
                device.CaptureSheet.ShouldBe("- Call Anna|");
                device.Mode.ShouldBe(ScreenMode.Capturing);
            });
    }
}
