using LambdaTale;
using ThoughtTree.Client.App.Specs.Support;

namespace ThoughtTree.Client.App.Specs.Outline;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-041")]
[Trait("ADR", "ADR-064")]
public sealed class MovingSpecs
{
    [Scenario]
    public void D_54_Moving_up_swaps_the_item_with_the_one_above_it()
    {
        var device = new Device();

        "Given the items 'Ideas', 'Reading' and 'Travel', with 'Travel' being edited"
            .x(() => device.Write("Ideas", "Reading", "Travel").Edit("Travel"));

        "When the user moves it up and is done"
            .x(() => device.MoveUp().Done());

        "Then 'Travel' stands between 'Ideas' and 'Reading'"
            .x(() => device.Outline.ShouldBe("- Ideas\n- Travel\n- Reading"));
    }

    [Scenario]
    public void D_54_Moving_down_swaps_the_item_with_the_one_below_it()
    {
        var device = new Device();

        "Given the items 'Ideas', 'Reading' and 'Travel', with 'Ideas' being edited"
            .x(() => device.Write("Ideas", "Reading", "Travel").Edit("Ideas"));

        "When the user moves it down and is done"
            .x(() => device.MoveDown().Done());

        "Then 'Ideas' stands between 'Reading' and 'Travel'"
            .x(() => device.Outline.ShouldBe("- Reading\n- Ideas\n- Travel"));
    }

    [Scenario]
    public void D_54_An_item_moves_only_among_the_items_of_its_level_and_takes_its_children_along()
    {
        var device = new Device();

        "Given 'Ideas' with the child 'Draft', then 'Reading', with 'Ideas' being edited"
            .x(() => device.Write("Ideas", "  Draft", "Reading").Edit("Ideas"));

        "When the user moves it down twice and is done"
            .x(() => device.MoveDown().MoveDown().Done());

        "Then 'Ideas' with its child stands after 'Reading'"
            .x(() => device.Outline.ShouldBe("- Reading\n- Ideas\n  - Draft"));
    }

    [Scenario]
    public void D_54_A_new_line_moves_up_before_it_is_typed()
    {
        var device = new Device();

        "Given the items 'Ideas' and 'Reading', and a new line being edited below 'Reading'"
            .x(() => device.Write("Ideas", "Reading").Tap("Reading").AddHere());

        "When the user moves it up, types 'Travel' and is done"
            .x(() => device.MoveUp().Type("Travel").Done());

        "Then 'Travel' stands between 'Ideas' and 'Reading'"
            .x(() => device.Outline.ShouldBe("- Ideas\n- Travel\n- Reading"));
    }

    [Scenario]
    [Trait("ADR", "ADR-066")]
    public void D_68_The_inbox_stays_last_when_its_line_is_moved_up()
    {
        var device = new Device();

        "Given the item 'Ideas' and the inbox being edited"
            .x(() => device.Write("Ideas").Edit("Inbox"));

        "When the user moves the line up and is done"
            .x(() => device.MoveUp().Done());

        "Then the inbox still stands last"
            .x(() => device.OutlineWithInbox.ShouldBe("- Ideas\n- Inbox"));
    }

    [Scenario]
    [Trait("ADR", "ADR-066")]
    public void D_68_The_item_above_the_inbox_cannot_move_below_it()
    {
        var device = new Device();

        "Given the item 'Ideas' being edited, above the inbox"
            .x(() => device.Write("Ideas").Edit("Ideas"));

        "When the user moves the line down and is done"
            .x(() => device.MoveDown().Done());

        "Then 'Ideas' still stands above the inbox"
            .x(() => device.OutlineWithInbox.ShouldBe("- Ideas\n- Inbox"));
    }
}
