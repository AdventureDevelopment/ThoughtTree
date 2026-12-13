using LambdaTale;
using ThoughtTree.Client.App.Specs.Support;

namespace ThoughtTree.Client.App.Specs.Capture;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-066")]
public sealed class ArrivingAtTheSheetEntrySpecs
{
    [Scenario]
    public void D_87_Arriving_at_the_sheets_own_entry_while_capturing_keeps_the_sheet_open()
    {
        var device = new Device();

        "Given the capture sheet with 'Call Anna' typed"
            .x(() => device.Capture().Type("Call Anna"));

        "When the browser arrives at the sheet's own history entry"
            .x(() => device.ArriveAtTheSheetEntry());

        "Then the sheet still shows 'Call Anna' being typed"
            .x(() => device.CaptureSheet.ShouldBe("- Call Anna|"));
    }
}
