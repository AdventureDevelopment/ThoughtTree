using LambdaTale;
using ThoughtTree.Client.App.Specs.Support;

namespace ThoughtTree.Client.App.Specs.Outline;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-041")]
public sealed class AddingItemsSpecs
{
    [Scenario]
    public void D_95_Adding_here_with_nothing_selected_puts_the_new_item_at_the_end_of_the_tree()
    {
        var device = new Device();

        "Given a tree with the items 'Ideas' and 'Reading'"
            .x(() => device.Write("Ideas", "Reading"));

        "When the user adds here, types 'Travel' and is done"
            .x(() => device.AddHere().Type("Travel").Done());

        "Then 'Travel' is the last item of the tree"
            .x(() => device.Outline.ShouldBe("- Ideas\n- Reading\n- Travel"));
    }

    [Scenario]
    public void D_95_Adding_here_on_a_selected_item_without_children_puts_the_new_item_directly_below_it()
    {
        var device = new Device();

        "Given a tree with the items 'Ideas' and 'Reading', and 'Ideas' selected"
            .x(() => device.Write("Ideas", "Reading").Tap("Ideas"));

        "When the user adds here, types 'Travel' and is done"
            .x(() => device.AddHere().Type("Travel").Done());

        "Then 'Travel' stands between 'Ideas' and 'Reading'"
            .x(() => device.Outline.ShouldBe("- Ideas\n- Travel\n- Reading"));
    }

    [Scenario]
    public void D_95_Adding_here_on_a_selected_item_with_children_puts_the_new_item_first_inside_it()
    {
        var device = new Device();

        "Given 'Ideas' with the child 'Draft', and 'Ideas' selected"
            .x(() => device.Write("Ideas", "  Draft").Tap("Ideas"));

        "When the user adds here, types 'Sketch' and is done"
            .x(() => device.AddHere().Type("Sketch").Done());

        "Then 'Sketch' is the first child of 'Ideas'"
            .x(() => device.Outline.ShouldBe("- Ideas\n  - Sketch\n  - Draft"));
    }

    [Scenario]
    public void D_93_Enter_ends_the_editing_and_starts_a_new_line_below_at_the_same_level()
    {
        var device = new Device();

        "Given 'Ideas' with the child 'Draft' being edited"
            .x(() => device.Write("Ideas", "  Draft").Edit("Draft"));

        "When the user presses Enter"
            .x(() => device.Enter());

        "Then an empty new line is being edited below 'Draft' at its level"
            .x(() => device.Outline.ShouldBe("- Ideas\n  - Draft\n  - |"));
    }

    [Scenario]
    public void D_100_An_empty_new_line_is_not_saved_and_disappears()
    {
        var device = new Device();

        "Given a tree with the item 'Ideas'"
            .x(() => device.Write("Ideas"));

        "When the user adds here and is done without typing"
            .x(() => device.AddHere().Done());

        "Then the tree shows only 'Ideas'"
            .x(() => device.Outline.ShouldBe("- Ideas"));
    }

    [Scenario]
    public void D_94_Escape_on_a_new_line_drops_it()
    {
        var device = new Device();

        "Given a tree with the item 'Ideas'"
            .x(() => device.Write("Ideas"));

        "When the user adds here, types 'Travel' and presses Escape"
            .x(() => device.AddHere().Type("Travel").Cancel());

        "Then the tree shows only 'Ideas'"
            .x(() => device.Outline.ShouldBe("- Ideas"));
    }

    [Scenario]
    public void D_93_Leaving_a_new_line_just_saved_by_Enter_keeps_the_next_line_being_edited()
    {
        var device = new Device();

        "Given a new line typed 'Ideas'"
            .x(() => device.AddHere().Type("Ideas"));

        "When the user presses Enter and the field of 'Ideas' then loses the focus"
            .x(() => device.Enter().Leave("Ideas"));

        "Then the next new line is still being edited"
            .x(() => device.Outline.ShouldBe("- Ideas\n- |"));
    }
}
