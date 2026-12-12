using LambdaTale;
using ThoughtTree.Client.App.Capture;
using ThoughtTree.Client.App.Outline;
using ThoughtTree.Client.App.Specs.Support;

namespace ThoughtTree.Client.App.Specs.Capture;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-066")]
public sealed class ClosingTheCaptureSheetSpecs
{
    [Scenario]
    public void D_87_Closing_the_sheet_keeps_the_text_typed_in_its_line()
    {
        var device = new Device();

        "Given the capture sheet with 'Call Anna' typed"
            .x(() => device.Capture().Type("Call Anna"));

        "When the user closes the sheet"
            .x(() => device.CloseCapture());

        "Then the sheet is closed"
            .x(() => device.CaptureSheet.ShouldBeNull());

        "And 'Call Anna' is in the inbox"
            .x(() => device.OutlineWithInbox.ShouldBe("- Inbox\n  - Call Anna"));
    }

    [Scenario]
    public void D_87_Escape_closes_the_sheet_and_keeps_the_text()
    {
        var device = new Device();

        "Given the capture sheet with 'Call Anna' typed"
            .x(() => device.Capture().Type("Call Anna"));

        "When the user presses Escape"
            .x(() => device.Cancel());

        "Then 'Call Anna' is in the inbox and the sheet is closed"
            .x(() => (device.OutlineWithInbox, device.CaptureSheet).ShouldBe(("- Inbox\n  - Call Anna", (string?)null)));
    }

    [Scenario]
    public void D_75_D_87_Done_closes_the_sheet_and_keeps_the_text()
    {
        var device = new Device();

        "Given the capture sheet with 'Call Anna' typed"
            .x(() => device.Capture().Type("Call Anna"));

        "When the user taps Done"
            .x(() => device.Done());

        "Then 'Call Anna' is in the inbox and the sheet is closed"
            .x(() => (device.OutlineWithInbox, device.CaptureSheet).ShouldBe(("- Inbox\n  - Call Anna", (string?)null)));
    }

    [Scenario]
    public void D_87_Leaving_the_line_of_the_sheet_closes_it_and_keeps_the_text()
    {
        var device = new Device();

        "Given the capture sheet with 'Call Anna' typed"
            .x(() => device.Capture().Type("Call Anna"));

        "When the line loses the focus, as when the user taps outside the sheet"
            .x(() => device.LeaveTheCaptureLine());

        "Then 'Call Anna' is in the inbox and the sheet is closed"
            .x(() => (device.OutlineWithInbox, device.CaptureSheet).ShouldBe(("- Inbox\n  - Call Anna", (string?)null)));
    }

    [Scenario]
    public void D_203_Closing_the_sheet_after_capturing_names_how_many_items_went_into_the_inbox()
    {
        var device = new Device();

        "Given the capture sheet with 'Call Anna' captured and 'Buy tickets' typed"
            .x(() => device.Capture().Type("Call Anna").Enter().Type("Buy tickets"));

        "When the user closes the sheet"
            .x(() => device.CloseCapture());

        "Then a message says that two items went into the inbox"
            .x(() => device.Message.ShouldBe(new CaptureMessage(new ItemCount(2), new TitleText("Inbox"))));
    }

    [Scenario]
    public void D_203_Closing_the_sheet_without_a_item_shows_no_message()
    {
        var device = new Device();

        "Given the capture sheet with nothing typed"
            .x(() => device.Capture());

        "When the user closes the sheet"
            .x(() => device.CloseCapture());

        "Then no message is shown"
            .x(() => device.Message.ShouldBeNull());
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

    [Scenario]
    public void D_203_Enter_in_an_empty_line_of_the_sheet_closes_it_as_Close_does()
    {
        var device = new Device();

        "Given the capture sheet with 'Call Anna' captured and its next line empty"
            .x(() => device.Capture().Type("Call Anna").Enter());

        "When the user presses Enter"
            .x(() => device.Enter());

        "Then the sheet is closed"
            .x(() => device.CaptureSheet.ShouldBeNull());

        "And the message names one item captured into the inbox"
            .x(() => device.Message.ShouldBe(new CaptureMessage(new ItemCount(1), new TitleText("Inbox"))));
    }

    [Scenario]
    public void D_87_Going_back_from_the_sheet_closes_it_keeps_the_text_and_stays_on_the_Focus_page()
    {
        var device = new Device();

        "Given Focus on 'Reading' and the capture sheet with 'Call Anna' typed"
            .x(() => device.Write("Reading").Focus("Reading").Capture().Type("Call Anna"));

        "When the user goes back from the sheet"
            .x(() => device.GoBackFromTheSheet());

        "Then the sheet is closed"
            .x(() => device.CaptureSheet.ShouldBeNull());

        "And 'Call Anna' is in the inbox"
            .x(() => device.OutlineWithInbox.ShouldBe("- Reading\n- Inbox\n  - Call Anna"));

        "And the message names one item captured into the inbox"
            .x(() => device.Message.ShouldBe(new CaptureMessage(new ItemCount(1), new TitleText("Inbox"))));

        "And Focus on 'Reading' stays"
            .x(() => device.FocusTitle.ShouldBe("Reading"));
    }

    [Scenario]
    public void D_87_Arriving_at_the_sheets_own_entry_while_capturing_keeps_the_sheet_open()
    {
        var device = new Device();

        "Given the capture sheet with 'Call Anna' typed"
            .x(() => device.Capture().Type("Call Anna"));

        "When the browser arrives at the sheet's own history entry"
            .x(() => device.GoForwardToTheSheet());

        "Then the sheet still shows 'Call Anna' being typed"
            .x(() => device.CaptureSheet.ShouldBe("- Call Anna|"));
    }
}
