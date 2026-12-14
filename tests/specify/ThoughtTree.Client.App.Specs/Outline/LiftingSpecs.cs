using LambdaTale;
using ThoughtTree.Client.App.Outline;
using ThoughtTree.Client.App.Specs.Support;

namespace ThoughtTree.Client.App.Specs.Outline;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-041")]
[Trait("ADR", "ADR-064")]
public sealed class LiftingSpecs
{
    [Scenario]
    public void D_88_Holding_a_row_lifts_it_and_no_row_stays_selected()
    {
        var device = new Device();

        "Given the items 'Ideas', 'Reading' and 'Travel', with 'Reading' selected"
            .x(() => device.Write("Ideas", "Reading", "Travel").Tap("Reading"));

        "When the user holds 'Travel'"
            .x(() => device.Lift("Travel"));

        "Then 'Travel' is lifted"
            .x(() => device.Lifted.ShouldBe("Travel"));

        "And no row is selected"
            .x(() => device.Selected.ShouldBeNull());

        "And the screen is dragging"
            .x(() => device.Mode.ShouldBe(ScreenMode.Dragging));
    }

    [Scenario]
    [Trait("ADR", "ADR-066")]
    public void Holding_the_inbox_lifts_nothing()
    {
        var device = new Device();

        "Given the item 'Ideas' and the inbox"
            .x(() => device.Write("Ideas"));

        "When the user holds the inbox"
            .x(() => device.Lift("Inbox"));

        "Then nothing is lifted and the screen stays browsing"
            .x(() =>
            {
                device.Lifted.ShouldBeNull();
                device.Mode.ShouldBe(ScreenMode.Browsing);
            });
    }

    [Scenario]
    public void Holding_a_row_answers_the_hold_that_the_row_lifted()
    {
        var device = new Device();

        "Given the items 'Ideas' and 'Reading'"
            .x(() => device.Write("Ideas", "Reading"));

        "When the user holds 'Reading'"
            .x(() => device.Lift("Reading"));

        "Then the hold is answered with the row lifted"
            .x(() => device.LiftAnswer.ShouldBe(LiftOutcome.Lifted));
    }

    [Scenario]
    [Trait("ADR", "ADR-066")]
    public void Holding_the_inbox_answers_the_hold_that_nothing_lifted()
    {
        var device = new Device();

        "Given the item 'Ideas' and the inbox"
            .x(() => device.Write("Ideas"));

        "When the user holds the inbox"
            .x(() => device.Lift("Inbox"));

        "Then the hold is answered with nothing lifted"
            .x(() => device.LiftAnswer.ShouldBe(LiftOutcome.Refused));
    }

    [Scenario]
    public void D_155_Holding_a_row_while_a_title_is_edited_lifts_nothing()
    {
        var device = new Device();

        "Given the items 'Ideas' and 'Reading', with 'Reading' being edited"
            .x(() => device.Write("Ideas", "Reading").Edit("Reading"));

        "When the user holds 'Ideas'"
            .x(() => device.Lift("Ideas"));

        "Then nothing is lifted and 'Reading' is still being edited"
            .x(() =>
            {
                device.Lifted.ShouldBeNull();
                device.Outline.ShouldBe("- Ideas\n- Reading|");
            });
    }

    [Scenario]
    public void Holding_an_item_on_a_Focus_page_lifts_nothing()
    {
        var device = new Device();

        "Given Focus on 'Ideas' with the child 'Draft', with the note left"
            .x(() => device.Write("Ideas", "  Draft").Focus("Ideas").LeaveNote());

        "When the user holds 'Draft'"
            .x(() => device.Lift("Draft"));

        "Then nothing is lifted and the screen stays browsing"
            .x(() =>
            {
                device.Lifted.ShouldBeNull();
                device.Mode.ShouldBe(ScreenMode.Browsing);
            });
    }

    [Scenario]
    public void D_89_Holding_a_row_again_takes_the_message_of_the_last_drop_away()
    {
        var device = new Device();

        "Given the items 'Ideas', 'Reading' and 'Travel', with 'Travel' dropped inside 'Ideas'"
            .x(() => device.Write("Ideas", "Reading", "Travel").Lift("Travel").DragOverMiddleOf("Ideas").Drop());

        "When the user holds 'Reading'"
            .x(() => device.Lift("Reading"));

        "Then no message is shown"
            .x(() => device.Message.ShouldBeNull());
    }
}
