using LambdaTale;
using ThoughtTree.Client.App.Outline;
using ThoughtTree.Client.App.Specs.Support;

namespace ThoughtTree.Client.App.Specs.Outline;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-041")]
[Trait("ADR", "ADR-059")]
[Trait("ADR", "ADR-064")]
public sealed class CancellingSpecs
{
    [Scenario]
    public void D_94_Escape_after_moving_an_item_brings_it_back_to_its_place_with_its_title()
    {
        var device = new Device();

        "Given 'Ideas' with the child 'Draft', then 'Reading' and 'Travel', with 'Travel' being edited"
            .x(() => device.Write("Ideas", "  Draft", "Reading", "Travel").Edit("Travel"));

        "When the user moves it up, indents it, types 'Trips' and presses Escape"
            .x(() => device.MoveUp().Indent().Type("Trips").Cancel());

        "Then 'Travel' stands last at the top level again, with its title"
            .x(() => device.Outline.ShouldBe("- Ideas\n  - Draft\n- Reading\n- Travel"));
    }

    [Scenario]
    public void D_3_D_94_Escape_after_Backspace_moved_an_erased_item_out_brings_it_back()
    {
        var device = new Device();

        "Given 'Ideas' with the child 'Draft', with 'Draft' being edited and its title erased"
            .x(() => device.Write("Ideas", "  Draft").Edit("Draft").Type(""));

        "When the user presses Backspace and then Escape"
            .x(() => device.Backspace().Cancel());

        "Then 'Draft' is nested under 'Ideas' again, with its title"
            .x(() => device.Outline.ShouldBe("- Ideas\n  - Draft"));
    }

    [Scenario]
    public void D_94_Escape_on_a_moved_new_line_leaves_the_tree_as_it_was()
    {
        var device = new Device();

        "Given the items 'Ideas' and 'Reading', and a new line being edited below 'Reading'"
            .x(() => device.Write("Ideas", "Reading").Tap("Reading").AddHere());

        "When the user moves it up, types 'Travel' and presses Escape"
            .x(() => device.MoveUp().Type("Travel").Cancel());

        "Then the tree is as it was"
            .x(() => device.Outline.ShouldBe("- Ideas\n- Reading"));
    }

    [Scenario]
    public void Escape_while_dragging_puts_the_item_back_and_selects_what_was_selected()
    {
        var device = new Device();

        "Given the items 'Ideas', 'Reading' and 'Travel', with 'Ideas' selected and 'Travel' dragged over the middle of 'Ideas'"
            .x(() => device.Write("Ideas", "Reading", "Travel").Tap("Ideas").Lift("Travel").DragOverMiddleOf("Ideas"));

        "When the user presses Escape"
            .x(() => device.Cancel());

        "Then nothing moved and nothing is lifted"
            .x(() =>
            {
                device.Outline.ShouldBe("- Ideas\n- Reading\n- Travel");
                device.Lifted.ShouldBeNull();
            });

        "And 'Ideas' is selected again"
            .x(() => device.Selected.ShouldBe("Ideas"));
    }

    [Scenario]
    public void D_89_A_row_opened_while_dragging_stays_open_after_Escape()
    {
        var device = new Device();

        "Given 'Ideas' with the child 'Draft' collapsed, then 'Travel', with 'Travel' lifted and resting on the middle of 'Ideas'"
            .x(() => device.Write("Ideas", "  Draft", "Travel").TapArrowOf("Ideas").Lift("Travel").DragOverMiddleOf("Ideas").RestOn("Ideas"));

        "When the user presses Escape"
            .x(() => device.Cancel());

        "Then 'Ideas' stays open"
            .x(() => device.MarkOf("Ideas").ShouldBe(Mark.Expanded));
    }
}
