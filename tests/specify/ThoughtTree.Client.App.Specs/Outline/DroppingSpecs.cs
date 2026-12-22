using LambdaTale;
using ThoughtTree.Client.App.Outline;
using ThoughtTree.Client.App.Specs.Support;
using ThoughtTree.Domain.Clock;

namespace ThoughtTree.Client.App.Specs.Outline;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-041")]
[Trait("ADR", "ADR-064")]
[Trait("ADR", "ADR-067")]
public sealed class DroppingSpecs
{
    [Scenario]
    public void D_89_Dropping_on_a_landing_place_moves_the_item_there_and_selects_it()
    {
        var device = new Device();

        "Given 'Ideas' with the child 'Draft', then 'Reading' and 'Travel', with 'Travel' dragged over the bottom third of 'Draft'"
            .x(() => device.Write("Ideas", "  Draft", "Reading", "Travel").Lift("Travel").DragOverBottomOf("Draft"));

        "When the user lets go"
            .x(() => device.Drop());

        "Then 'Travel' stands inside 'Ideas' after 'Draft'"
            .x(() => device.Outline.ShouldBe("- Ideas\n  - Draft\n  - Travel\n- Reading"));

        "And 'Travel' is selected and nothing is lifted"
            .x(() =>
            {
                device.Selected.ShouldBe("Travel");
                device.Lifted.ShouldBeNull();
                device.Mode.ShouldBe(ScreenMode.Browsing);
            });
    }

    [Scenario]
    public void D_89_A_drop_is_one_move()
    {
        var device = new Device();
        EventClock? before = default!;

        "Given the items 'Ideas', 'Reading' and 'Travel', with 'Travel' dragged over the middle of 'Ideas'"
            .x(() => before = device.Write("Ideas", "Reading", "Travel").Lift("Travel").DragOverMiddleOf("Ideas").LatestEventClock);

        "When the user lets go"
            .x(() => device.Drop());

        "Then one event is written"
            .x(() => device.LatestEventClock.ShouldBe(new EventClock(before!.Value.Value + 1)));
    }

    [Scenario]
    public void D_89_Dropping_into_a_collapsed_row_opens_it_to_show_the_moved_item()
    {
        var device = new Device();

        "Given 'Ideas' with the child 'Draft' collapsed, then 'Travel', with 'Travel' dragged over the middle of 'Ideas'"
            .x(() => device.Write("Ideas", "  Draft", "Travel").TapArrowOf("Ideas").Lift("Travel").DragOverMiddleOf("Ideas"));

        "When the user lets go"
            .x(() => device.Drop());

        "Then 'Ideas' is open and 'Travel' is selected inside it"
            .x(() =>
            {
                device.MarkOf("Ideas").ShouldBe(Mark.Expanded);
                device.Selected.ShouldBe("Travel");
            });
    }

    [Scenario]
    public void D_89_The_message_after_a_drop_names_the_new_parent()
    {
        var device = new Device();

        "Given the items 'Ideas', 'Reading' and 'Travel', with 'Travel' dragged over the middle of 'Ideas'"
            .x(() => device.Write("Ideas", "Reading", "Travel").Lift("Travel").DragOverMiddleOf("Ideas"));

        "When the user lets go"
            .x(() => device.Drop());

        "Then a message says that it moved to 'Ideas'"
            .x(() => device.Message.ShouldBe(new MoveMessage(new TitleText("Ideas"))));
    }

    [Scenario]
    public void D_89_The_message_after_a_drop_at_the_top_level_names_the_tree()
    {
        var device = new Device();

        "Given 'Ideas' with the child 'Draft', then 'Reading', with 'Draft' dragged over the bottom third of 'Reading'"
            .x(() => device.Write("Ideas", "  Draft", "Reading").Lift("Draft").DragOverBottomOf("Reading"));

        "When the user lets go"
            .x(() => device.Drop());

        "Then a message says that it moved to the tree 'Ideas'"
            .x(() => device.Message.ShouldBe(new MoveMessage(new TitleText(device.TreeName))));
    }

    [Scenario]
    public void D_89_Dropping_on_the_starting_place_moves_nothing_and_selects_what_was_selected()
    {
        var device = new Device();
        EventClock? before = default!;

        "Given the items 'Ideas', 'Reading' and 'Travel', with 'Ideas' selected and 'Travel' dragged over the bottom third of 'Reading'"
            .x(() => before = device.Write("Ideas", "Reading", "Travel").Tap("Ideas").Lift("Travel").DragOverBottomOf("Reading").LatestEventClock);

        "When the user lets go"
            .x(() => device.Drop());

        "Then nothing moved and no event is written"
            .x(() =>
            {
                device.Outline.ShouldBe("- Ideas\n- Reading\n- Travel");
                device.LatestEventClock.ShouldBe(before);
            });

        "And 'Ideas' is selected again without a message"
            .x(() =>
            {
                device.Selected.ShouldBe("Ideas");
                device.Message.ShouldBeNull();
            });
    }

    [Scenario]
    public void D_89_Dropping_outside_the_list_moves_nothing()
    {
        var device = new Device();

        "Given the items 'Ideas', 'Reading' and 'Travel', with 'Travel' dragged over the middle of 'Ideas' and then outside the list"
            .x(() => device.Write("Ideas", "Reading", "Travel").Lift("Travel").DragOverMiddleOf("Ideas").DragOutside());

        "When the user lets go"
            .x(() => device.Drop());

        "Then nothing moved and nothing is lifted"
            .x(() =>
            {
                device.Outline.ShouldBe("- Ideas\n- Reading\n- Travel");
                device.Lifted.ShouldBeNull();
            });
    }

    [Scenario]
    public void D_70_The_message_after_a_drop_names_the_new_parent_without_markers()
    {
        var device = new Device();

        "Given the items '**Plans**' and 'Travel', with 'Travel' dragged over the middle of '**Plans**'"
            .x(() => device.Write("**Plans**", "Travel").Lift("Travel").DragOverMiddleOf("**Plans**"));

        "When the user lets go"
            .x(() => device.Drop());

        "Then the message names 'Plans' without its markers"
            .x(() => device.Message.ShouldBe(new MoveMessage(new TitleText("Plans"))));
    }
}
