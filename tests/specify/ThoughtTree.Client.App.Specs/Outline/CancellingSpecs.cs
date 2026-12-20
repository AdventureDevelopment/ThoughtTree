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

    [Scenario]
    public void D_54_A_new_title_saved_when_the_page_left_stays_when_the_typing_is_cancelled()
    {
        var device = new Device();

        "Given the item 'Ideas', 'Plans' typed on a new line below it, and the page left once"
            .x(() => device.Write("Ideas").AddHere().Type("Plans").LeavePage());

        "When the user cancels the typing"
            .x(() => device.Cancel());

        "Then 'Plans' stays as an item"
            .x(() => device.Outline.ShouldBe("- Ideas\n- Plans"));
    }

    [Scenario]
    public void D_54_A_renamed_title_saved_when_the_page_left_stays_when_the_typing_is_cancelled()
    {
        var device = new Device();

        "Given the item 'Ideas' being renamed to 'Ideas and plans', and the page left once"
            .x(() => device.Write("Ideas").Edit("Ideas").Type("Ideas and plans").LeavePage());

        "When the user cancels the typing"
            .x(() => device.Cancel());

        "Then the item keeps the name 'Ideas and plans'"
            .x(() => device.Outline.ShouldBe("- Ideas and plans"));
    }

    [Scenario]
    public void D_54_Cancelling_after_leaving_the_page_twice_while_typing_a_new_title_keeps_one_item()
    {
        var device = new Device();

        "Given the item 'Ideas', 'Plans' typed on a new line below it, the page left once, ' B' typed, and the page left again"
            .x(() => device.Write("Ideas").AddHere().Type("Plans").LeavePage().Type("Plans B").LeavePage());

        "When the user cancels the typing"
            .x(() => device.Cancel());

        "Then there is one item 'Plans B'"
            .x(() => device.Outline.ShouldBe("- Ideas\n- Plans B"));
    }

    [Scenario]
    public void D_94_Cancelling_after_the_page_left_undoes_only_the_typing_since_then()
    {
        var device = new Device();

        "Given the item 'Ideas' renamed to 'Ideas and plans', the page left once, and 'Ideas, plans' typed"
            .x(() => device.Write("Ideas").Edit("Ideas").Type("Ideas and plans").LeavePage().Type("Ideas, plans"));

        "When the user cancels the typing"
            .x(() => device.Cancel());

        "Then the item has the name it had when the page left"
            .x(() => device.Outline.ShouldBe("- Ideas and plans"));
    }

    [Scenario]
    public void D_94_Cancelling_after_the_page_left_keeps_the_moves_made_before()
    {
        var device = new Device();

        "Given the items 'Ideas' and 'Plans', with 'Plans' indented while edited, and the page left once"
            .x(() => device.Write("Ideas", "Plans").Edit("Plans").Indent().LeavePage());

        "When the user cancels the typing"
            .x(() => device.Cancel());

        "Then 'Plans' stays inside 'Ideas'"
            .x(() => device.Outline.ShouldBe("- Ideas\n  - Plans"));
    }
}
