using LambdaTale;
using ThoughtTree.Client.App.Specs.Support;

namespace ThoughtTree.Client.App.Specs.Outline;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-066")]
public sealed class PlacingAroundTheInboxSpecs
{
    [Scenario]
    public void D_95_Adding_here_on_the_selected_inbox_puts_the_new_item_first_inside_it()
    {
        var device = new Device();

        "Given the item 'Ideas', and the inbox with the child 'Old' selected"
            .x(() => device.Write("Ideas").Tap("Inbox").AddHere().Type("Old").Done().Tap("Inbox"));

        "When the user adds here, types 'New' and is done"
            .x(() => device.AddHere().Type("New").Done());

        "Then 'New' is the first item inside the inbox"
            .x(() => device.OutlineWithInbox.ShouldBe("- Ideas\n- Inbox\n  - New\n  - Old"));
    }

    [Scenario]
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
    public void D_68_The_inbox_stays_at_the_top_level_when_its_line_is_indented()
    {
        var device = new Device();

        "Given the item 'Ideas' and the inbox being edited"
            .x(() => device.Write("Ideas").Edit("Inbox"));

        "When the user indents the line and is done"
            .x(() => device.Indent().Done());

        "Then the inbox still stands last at the top level"
            .x(() => device.OutlineWithInbox.ShouldBe("- Ideas\n- Inbox"));
    }

    [Scenario]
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
