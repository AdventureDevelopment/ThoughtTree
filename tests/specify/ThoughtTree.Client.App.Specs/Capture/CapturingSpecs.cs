using LambdaTale;
using ThoughtTree.Client.App.Outline;
using ThoughtTree.Client.App.Specs.Support;

namespace ThoughtTree.Client.App.Specs.Capture;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-066")]
public sealed class CapturingSpecs
{
    [Scenario]
    public void D_4_D_18_Capturing_opens_the_sheet_of_the_inbox_with_a_fresh_empty_line()
    {
        var device = new Device();

        "Given the item 'Ideas'"
            .x(() => device.Write("Ideas"));

        "When the user captures"
            .x(() => device.Capture());

        "Then the capture sheet shows one empty line being typed"
            .x(() => device.CaptureSheet.ShouldBe("- |"));

        "And it names the inbox it captures into"
            .x(() => device.CaptureSheetInbox.ShouldBe("Inbox"));
    }

    [Scenario]
    public void D_203_A_captured_thought_goes_first_inside_the_inbox()
    {
        var device = new Device();

        "Given the inbox with the child 'Old'"
            .x(() => device.Tap("Inbox").AddHere().Type("Old").Done());

        "When the user captures 'New' and closes the sheet"
            .x(() => device.Capture().Type("New").CloseCapture());

        "Then 'New' is the first item inside the inbox"
            .x(() => device.OutlineWithInbox.ShouldBe("- Inbox\n  - New\n  - Old"));
    }

    [Scenario]
    public void D_102_D_203_The_sheet_shows_only_the_thoughts_captured_since_it_was_opened_in_their_order()
    {
        var device = new Device();

        "Given the inbox with the child 'Old'"
            .x(() => device.Tap("Inbox").AddHere().Type("Old").Done());

        "When the user captures 'First', presses Enter and types 'Second'"
            .x(() => device.Capture().Type("First").Enter().Type("Second"));

        "Then the sheet shows 'First', then 'Second' being typed, and not 'Old'"
            .x(() => device.CaptureSheet.ShouldBe("- First\n- Second|"));
    }

    [Scenario]
    public void D_2_A_space_typed_first_in_the_sheet_nests_the_line_under_the_thought_captured_before()
    {
        var device = new Device();

        "Given the capture sheet with 'Trip' captured and a new empty line"
            .x(() => device.Capture().Type("Trip").Enter());

        "When the user types a space first, then 'Tickets'"
            .x(() => device.Type(" ").Type("Tickets"));

        "Then 'Tickets' is typed under 'Trip'"
            .x(() => device.CaptureSheet.ShouldBe("- Trip\n  - Tickets|"));
    }

    [Scenario]
    public void D_203_Backspace_in_the_empty_first_line_of_the_sheet_does_nothing()
    {
        var device = new Device();

        "Given the capture sheet with its empty first line"
            .x(() => device.Capture());

        "When the user presses Backspace in the empty line"
            .x(() => device.Backspace());

        "Then the sheet still shows the empty line being typed"
            .x(() => device.CaptureSheet.ShouldBe("- |"));
    }

    [Scenario]
    public void D_203_Backspace_in_an_empty_line_after_a_captured_thought_does_nothing()
    {
        var device = new Device();

        "Given the capture sheet with 'Trip' captured and a new empty line"
            .x(() => device.Capture().Type("Trip").Enter());

        "When the user presses Backspace in the empty line"
            .x(() => device.Backspace());

        "Then the sheet still shows 'Trip' and the empty line being typed"
            .x(() => device.CaptureSheet.ShouldBe("- Trip\n- |"));
    }

    [Scenario]
    public void D_102_A_captured_thought_shows_the_mark_of_the_outline()
    {
        var device = new Device();

        "Given the capture sheet"
            .x(() => device.Capture());

        "When the user captures 'Trip' and, nested under it, 'Tickets'"
            .x(() => device.Type("Trip").Enter().Type(" ").Type("Tickets").Enter());

        "Then 'Trip' shows the mark of an open line with children"
            .x(() => device.CapturedMarkOf("Trip").ShouldBe(Mark.Expanded));

        "And 'Tickets' shows the dot of a line without children"
            .x(() => device.CapturedMarkOf("Tickets").ShouldBe(Mark.Dot));
    }

    [Scenario]
    public void D_54_Capturing_while_editing_saves_the_text_first()
    {
        var device = new Device();

        "Given 'Ideas' being renamed to 'Ideas for the trip'"
            .x(() => device.Write("Ideas").Edit("Ideas").Type("Ideas for the trip"));

        "When the user captures"
            .x(() => device.Capture());

        "Then the outline shows the new title, saved"
            .x(() => device.OutlineWithInbox.ShouldBe("- Ideas for the trip\n- Inbox"));
    }

    [Scenario]
    public void D_54_Closing_the_sheet_returns_to_the_line_that_was_edited()
    {
        var device = new Device();

        "Given the capture sheet opened while 'Ideas' was being edited"
            .x(() => device.Write("Ideas").Edit("Ideas").Capture());

        "When the user captures 'Call Anna' and closes the sheet"
            .x(() => device.Type("Call Anna").CloseCapture());

        "Then 'Ideas' is being edited again"
            .x(() => device.OutlineWithInbox.ShouldBe("- Ideas|\n- Inbox\n  - Call Anna"));
    }
}
