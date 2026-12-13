using LambdaTale;
using ThoughtTree.Client.App.Specs.Support;

namespace ThoughtTree.Client.App.Specs.Outline;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-041")]
[Trait("ADR", "ADR-064")]
public sealed class TappingSpecs
{
    [Scenario]
    public void D_89_Tapping_a_row_takes_the_message_of_the_last_drop_away()
    {
        var device = new Device();

        "Given the items 'Ideas', 'Reading' and 'Travel', with 'Travel' dropped inside 'Ideas'"
            .x(() => device.Write("Ideas", "Reading", "Travel").Lift("Travel").DragOverMiddleOf("Ideas").Drop());

        "When the user taps 'Reading'"
            .x(() => device.Tap("Reading"));

        "Then no message is shown"
            .x(() => device.Message.ShouldBeNull());
    }

    [Scenario]
    public void D_89_Tapping_a_row_takes_the_capture_message_away()
    {
        var device = new Device();

        "Given the item 'Reading' and 'Call Anna' captured into the inbox"
            .x(() => device.Write("Reading").Capture().Type("Call Anna").CloseCapture());

        "When the user taps 'Reading'"
            .x(() => device.Tap("Reading"));

        "Then no message is shown"
            .x(() => device.Message.ShouldBeNull());
    }
}
