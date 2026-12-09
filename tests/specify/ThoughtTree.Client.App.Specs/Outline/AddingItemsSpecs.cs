using LambdaTale;
using ThoughtTree.Client.App.Specs.Support;

namespace ThoughtTree.Client.App.Specs.Outline;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-041")]
[Trait("ADR", "ADR-064")]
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
    public void D_93_A_line_break_typed_into_a_title_ends_the_editing_without_the_break_and_starts_a_new_line_below()
    {
        var device = new Device();

        "Given the items 'Ideas' and 'Reading', with 'Ideas' being edited"
            .x(() => device.Write("Ideas", "Reading").Edit("Ideas"));

        "When the user types a line break in the middle of 'Ideas'"
            .x(() => device.Type("Ide\nas"));

        "Then 'Ideas' keeps its title without the break and an empty new line is being edited below it"
            .x(() => device.Outline.ShouldBe("- Ideas\n- |\n- Reading"));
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
    public void D_91_D_93_Enter_after_editing_a_line_leaves_no_other_line_selected_than_the_new_one()
    {
        var device = new Device();

        "Given the items 'Ideas' and 'Reading', with 'Ideas' being edited"
            .x(() => device.Write("Ideas", "Reading").Edit("Ideas"));

        "When the user presses Enter"
            .x(() => device.Enter());

        "Then the empty new line below 'Ideas' is being edited and no other line is selected"
            .x(() =>
            {
                device.Outline.ShouldBe("- Ideas\n- |\n- Reading");
                device.Selected.ShouldBeNull();
            });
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
    public void D_95_Adding_here_on_a_selected_collapsed_item_puts_the_new_item_directly_below_it()
    {
        var device = new Device();

        "Given 'Ideas' with the child 'Draft', collapsed and selected, and 'Reading' below"
            .x(() => device.Write("Ideas", "  Draft", "Reading").Tap("Ideas").TapArrowOf("Ideas"));

        "When the user adds here, types 'Travel' and is done"
            .x(() => device.AddHere().Type("Travel").Done());

        "Then 'Travel' stands between 'Ideas' and 'Reading', and 'Ideas' stays collapsed"
            .x(() => device.Outline.ShouldBe("- Ideas\n- Travel\n- Reading"));
    }

    [Scenario]
    public void D_95_Adding_here_on_a_selected_child_without_children_puts_the_new_item_directly_below_it_under_the_same_parent()
    {
        var device = new Device();

        "Given 'Ideas' with the child 'Draft', and 'Draft' selected"
            .x(() => device.Write("Ideas", "  Draft").Tap("Draft"));

        "When the user adds here, types 'Sketch' and is done"
            .x(() => device.AddHere().Type("Sketch").Done());

        "Then 'Sketch' is the child of 'Ideas' after 'Draft'"
            .x(() => device.Outline.ShouldBe("- Ideas\n  - Draft\n  - Sketch"));
    }

    [Scenario]
    public void D_95_Adding_here_in_an_empty_tree_puts_the_new_item_first_at_the_top_level()
    {
        var device = new Device();

        "When the user adds here in an empty tree, types 'Ideas' and is done"
            .x(() => device.AddHere().Type("Ideas").Done());

        "Then 'Ideas' is the only item of the tree"
            .x(() => device.Outline.ShouldBe("- Ideas"));
    }

    [Scenario]
    [Trait("ADR", "ADR-066")]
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
}
