using LambdaTale;
using ThoughtTree.Client.App.Outline;
using ThoughtTree.Client.App.Specs.Support;

namespace ThoughtTree.Client.App.Specs.Outline;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-033")]
[Trait("ADR", "ADR-041")]
[Trait("ADR", "ADR-064")]
public sealed class KeyboardNavigationSpecs
{
    [Scenario]
    public void Down_selects_the_next_visible_line_and_Up_the_one_before()
    {
        var device = new Device();

        "Given 'Ideas' with the child 'Draft', then 'Reading', with 'Ideas' selected"
            .x(() => device.Write("Ideas", "  Draft", "Reading").Tap("Ideas"));

        "When the user goes down twice and up once"
            .x(() => device.Down().Down().Up());

        "Then 'Draft' is selected and holds the focus"
            .x(() =>
            {
                device.Selected.ShouldBe("Draft");
                device.Focused.ShouldBe("Draft");
            });
    }

    [Scenario]
    public void Down_with_nothing_selected_selects_the_first_line()
    {
        Device device = default!;

        "Given a first start with the tutorial lessons 'Welcome' and 'Ready', nothing selected"
            .x(() => device = Device.FirstStart("Welcome", "Ready"));

        "When the user goes down"
            .x(() => device.Down());

        "Then 'Welcome' is selected"
            .x(() => device.Selected.ShouldBe("Welcome"));
    }

    [Scenario]
    public void Right_selects_the_first_child_and_Left_the_parent()
    {
        var device = new Device();

        "Given 'Ideas' with the children 'Draft' and 'Sketch', with 'Sketch' selected"
            .x(() => device.Write("Ideas", "  Draft", "  Sketch").Tap("Ideas").Tap("Sketch"));

        "When the user goes left and then right"
            .x(() => device.Left().Right());

        "Then the first child 'Draft' is selected"
            .x(() => device.Selected.ShouldBe("Draft"));
    }

    [Scenario]
    public void Home_selects_the_first_visible_line()
    {
        var device = new Device();

        "Given 'Ideas' with the child 'Draft', then 'Reading', with 'Draft' selected"
            .x(() => device.Write("Ideas", "  Draft", "Reading").Tap("Draft"));

        "When the user goes to the first line"
            .x(() => device.Home());

        "Then 'Ideas' is selected"
            .x(() => device.Selected.ShouldBe("Ideas"));
    }

    [Scenario]
    public void End_selects_the_last_visible_line()
    {
        var device = new Device();

        "Given 'Ideas' with the child 'Draft', then 'Reading', with 'Ideas' selected"
            .x(() => device.Write("Ideas", "  Draft", "Reading").Tap("Ideas"));

        "When the user goes to the last line"
            .x(() => device.End());

        "Then the inbox, the last line, is selected"
            .x(() => device.Selected.ShouldBe("Inbox"));
    }

    [Scenario]
    public void D_91_Opening_the_selected_line_edits_its_title()
    {
        var device = new Device();

        "Given the items 'Ideas' and 'Reading', with 'Reading' selected"
            .x(() => device.Write("Ideas", "Reading").Tap("Ideas").Tap("Reading"));

        "When the user opens the selected line"
            .x(() => device.Open());

        "Then the title of 'Reading' is being edited and its field holds the focus"
            .x(() =>
            {
                device.Outline.ShouldBe("- Ideas\n- Reading|");
                device.Focused.ShouldBe("Reading");
            });
    }

    [Scenario]
    public void D_91_Enter_pressed_and_released_on_the_selected_line_edits_its_title()
    {
        var device = new Device();

        "Given the items 'Ideas' and 'Reading', with 'Reading' selected"
            .x(() => device.Write("Ideas", "Reading").Tap("Ideas").Tap("Reading"));

        "When the user presses Enter on the selected line and lets it go"
            .x(() => device.PressEnter().ReleaseEnter());

        "Then the title of 'Reading' is being edited and no new line was added"
            .x(() => device.Outline.ShouldBe("- Ideas\n- Reading|"));
    }

    [Scenario]
    public void D_91_Letting_go_of_an_Enter_pressed_elsewhere_leaves_the_selected_line_closed()
    {
        var device = new Device();

        "Given the items 'Ideas' and 'Reading', with 'Reading' selected"
            .x(() => device.Write("Ideas", "Reading").Tap("Ideas").Tap("Reading"));

        "When the user lets go of an Enter that was pressed outside the line"
            .x(() => device.ReleaseEnter());

        "Then no title is being edited and 'Reading' stays selected"
            .x(() =>
            {
                device.Outline.ShouldBe("- Ideas\n- Reading");
                device.Selected.ShouldBe("Reading");
            });
    }

    [Scenario]
    public void D_94_When_editing_ends_the_focus_returns_to_the_line()
    {
        var device = new Device();

        "Given the items 'Ideas' and 'Reading', with 'Ideas' being edited"
            .x(() => device.Write("Ideas", "Reading").Edit("Ideas"));

        "When the user presses Escape"
            .x(() => device.Cancel());

        "Then 'Ideas' is selected and holds the focus"
            .x(() =>
            {
                device.Selected.ShouldBe("Ideas");
                device.Focused.ShouldBe("Ideas");
            });
    }

    [Scenario]
    public void The_outline_is_one_tab_stop_on_the_selected_line_or_else_the_first()
    {
        Device device = default!;
        var before = "";

        "Given a first start with the tutorial lessons 'Welcome' and 'Ready', nothing selected"
            .x(() => device = Device.FirstStart("Welcome", "Ready"));

        "When the user notes the tab stop and then taps 'Ready'"
            .x(() =>
            {
                before = device.TabStop!;
                device.Tap("Ready");
            });

        "Then the tab stop moved from 'Welcome' to 'Ready'"
            .x(() =>
            {
                before.ShouldBe("Welcome");
                device.TabStop.ShouldBe("Ready");
            });
    }

    [Scenario]
    public void D_196_After_Tab_the_title_field_loses_the_focus_and_the_line_stays_edited()
    {
        var device = new Device();

        "Given the item 'Ideas' being edited"
            .x(() => device.Write("Ideas").Edit("Ideas"));

        "When the user presses Tab and the title field loses the focus to the editing toolbar"
            .x(() => device.TabFromTitleField().Leave("Ideas"));

        "Then 'Ideas' is still being edited"
            .x(() => device.Outline.ShouldBe("- Ideas|"));
    }

    [Scenario]
    public void D_196_D_94_Leaving_the_title_field_again_after_Tab_saves_the_line()
    {
        var device = new Device();

        "Given the item 'Ideas' being edited as 'Thoughts', after Tab moved the focus to the editing toolbar"
            .x(() => device.Write("Ideas").Edit("Ideas").Type("Thoughts").TabFromTitleField().Leave("Thoughts"));

        "When the title field loses the focus again"
            .x(() => device.Leave("Thoughts"));

        "Then the item is called 'Thoughts' and holds the focus"
            .x(() =>
            {
                device.Outline.ShouldBe("- Thoughts");
                device.Focused.ShouldBe("Thoughts");
            });
    }

    [Scenario]
    public void D_196_D_94_Shift_Tab_from_the_title_field_saves_the_line_and_gives_the_focus_to_it()
    {
        var device = new Device();

        "Given the item 'Ideas' being edited as 'Thoughts'"
            .x(() => device.Write("Ideas").Edit("Ideas").Type("Thoughts"));

        "When the user presses Shift+Tab and the title field loses the focus"
            .x(() => device.ShiftTabFromTitleField().Leave("Thoughts"));

        "Then the item is called 'Thoughts', is selected and holds the focus"
            .x(() =>
            {
                device.Outline.ShouldBe("- Thoughts");
                device.Selected.ShouldBe("Thoughts");
                device.Focused.ShouldBe("Thoughts");
            });
    }

    [Scenario]
    public void D_196_D_94_Shift_Tab_after_a_Tab_that_did_not_leave_the_title_field_still_saves_the_line()
    {
        var device = new Device();

        "Given the item 'Ideas' being edited as 'Thoughts', after a Tab that did not move the focus out of the title field"
            .x(() => device.Write("Ideas").Edit("Ideas").Type("Thoughts").TabFromTitleField());

        "When the user presses Shift+Tab and the title field loses the focus"
            .x(() => device.ShiftTabFromTitleField().Leave("Thoughts"));

        "Then the item is called 'Thoughts' and holds the focus"
            .x(() =>
            {
                device.Outline.ShouldBe("- Thoughts");
                device.Focused.ShouldBe("Thoughts");
            });
    }

    [Scenario]
    public void D_201_Left_on_a_selected_expanded_item_collapses_it()
    {
        var device = new Device();

        "Given 'Ideas' with the child 'Draft', and 'Ideas' selected"
            .x(() => device.Write("Ideas", "  Draft").Tap("Ideas"));

        "When the user goes left"
            .x(() => device.Left());

        "Then 'Ideas' is collapsed and stays selected"
            .x(() =>
            {
                device.Outline.ShouldBe("- Ideas");
                device.Selected.ShouldBe("Ideas");
            });
    }

    [Scenario]
    public void D_201_Right_on_a_selected_collapsed_item_expands_it()
    {
        var device = new Device();

        "Given 'Ideas' with the child 'Draft', collapsed and selected"
            .x(() => device.Write("Ideas", "  Draft").Tap("Ideas").TapArrowOf("Ideas"));

        "When the user goes right"
            .x(() => device.Right());

        "Then 'Ideas' is expanded and stays selected"
            .x(() =>
            {
                device.Outline.ShouldBe("- Ideas\n  - Draft");
                device.Selected.ShouldBe("Ideas");
            });
    }

    [Scenario]
    public void Down_skips_the_children_of_a_collapsed_item()
    {
        var device = new Device();

        "Given 'Ideas' with the child 'Draft', collapsed and selected, and 'Reading' below"
            .x(() => device.Write("Ideas", "  Draft", "Reading").Tap("Ideas").TapArrowOf("Ideas"));

        "When the user goes down"
            .x(() => device.Down());

        "Then 'Reading' is selected"
            .x(() => device.Selected.ShouldBe("Reading"));
    }

    [Scenario]
    public void Selecting_a_line_puts_the_keyboard_on_that_line()
    {
        var device = new Device();

        "Given 'Ideas' and 'Reading', with 'Ideas' selected"
            .x(() => device.Write("Ideas", "Reading").Tap("Ideas"));

        "When the user goes down"
            .x(() => device.Down());

        "Then the keyboard is on the line of 'Reading'"
            .x(() =>
            {
                device.Focused.ShouldBe("Reading");
                device.KeyboardTarget.ShouldBe(KeyboardTarget.Line);
            });
    }

    [Scenario]
    public void D_89_Moving_the_selection_with_the_arrow_keys_takes_the_message_of_the_last_drop_away()
    {
        var device = new Device();

        "Given the items 'Ideas', 'Reading' and 'Travel', with 'Travel' dropped inside 'Ideas'"
            .x(() => device.Write("Ideas", "Reading", "Travel").Lift("Travel").DragOverMiddleOf("Ideas").Drop());

        "When the user presses arrow down"
            .x(() => device.Down());

        "Then no message is shown"
            .x(() => device.Message.ShouldBeNull());
    }
}
