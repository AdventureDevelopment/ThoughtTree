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
        var phone = new Phone();

        "Given a tree with the items 'Ideas' and 'Reading'"
            .x(() => phone.Write("Ideas", "Reading"));

        "When the user adds here, types 'Travel' and is done"
            .x(() => phone.AddHere().Type("Travel").Done());

        "Then 'Travel' is the last item of the tree"
            .x(() => phone.Outline.ShouldBe("- Ideas\n- Reading\n- Travel"));
    }

    [Scenario]
    public void D_95_Adding_here_on_a_selected_item_without_children_puts_the_new_item_directly_below_it()
    {
        var phone = new Phone();

        "Given a tree with the items 'Ideas' and 'Reading', and 'Ideas' selected"
            .x(() => phone.Write("Ideas", "Reading").Tap("Ideas"));

        "When the user adds here and types 'Travel'"
            .x(() => phone.AddHere().Type("Travel").Done());

        "Then 'Travel' stands between 'Ideas' and 'Reading'"
            .x(() => phone.Outline.ShouldBe("- Ideas\n- Travel\n- Reading"));
    }

    [Scenario]
    public void D_95_Adding_here_on_a_selected_item_with_children_puts_the_new_item_first_inside_it()
    {
        var phone = new Phone();

        "Given 'Ideas' with the child 'Draft', and 'Ideas' selected"
            .x(() => phone.Write("Ideas", "  Draft").Tap("Ideas"));

        "When the user adds here and types 'Sketch'"
            .x(() => phone.AddHere().Type("Sketch").Done());

        "Then 'Sketch' is the first child of 'Ideas'"
            .x(() => phone.Outline.ShouldBe("- Ideas\n  - Sketch\n  - Draft"));
    }

    [Scenario]
    public void D_93_Enter_ends_the_editing_and_starts_a_new_line_below_at_the_same_level()
    {
        var phone = new Phone();

        "Given 'Ideas' with the child 'Draft' being edited"
            .x(() => phone.Write("Ideas", "  Draft").Tap("Draft").Tap("Draft"));

        "When the user presses Enter"
            .x(() => phone.Enter());

        "Then an empty new line is being edited below 'Draft' at its level"
            .x(() => phone.Outline.ShouldBe("- Ideas\n  - Draft\n  - |"));
    }

    [Scenario]
    public void D_100_An_empty_new_line_is_not_saved_and_disappears()
    {
        var phone = new Phone();

        "Given a tree with the item 'Ideas'"
            .x(() => phone.Write("Ideas"));

        "When the user adds here and is done without typing"
            .x(() => phone.AddHere().Done());

        "Then the tree shows only 'Ideas'"
            .x(() => phone.Outline.ShouldBe("- Ideas"));
    }

    [Scenario]
    public void D_94_Escape_on_a_new_line_drops_it()
    {
        var phone = new Phone();

        "Given a tree with the item 'Ideas'"
            .x(() => phone.Write("Ideas"));

        "When the user adds here, types 'Travel' and presses Escape"
            .x(() => phone.AddHere().Type("Travel").Cancel());

        "Then the tree shows only 'Ideas'"
            .x(() => phone.Outline.ShouldBe("- Ideas"));
    }

    [Scenario]
    public void D_93_Leaving_a_new_line_just_saved_by_Enter_keeps_the_next_line_being_edited()
    {
        var phone = new Phone();

        "Given a new line typed 'Ideas'"
            .x(() => phone.AddHere().Type("Ideas"));

        "When the user presses Enter and the field of 'Ideas' then loses the focus"
            .x(() => phone.Enter().Leave("Ideas"));

        "Then the next new line is still being edited"
            .x(() => phone.Outline.ShouldBe("- Ideas\n- |"));
    }
}
