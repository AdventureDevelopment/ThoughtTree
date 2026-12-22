using LambdaTale;
using ThoughtTree.Client.App.Outline;
using ThoughtTree.Client.App.Specs.Support;

namespace ThoughtTree.Client.App.Specs.Outline;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-041")]
[Trait("ADR", "ADR-064")]
public sealed class EditingSpecs
{
    [Scenario]
    public void D_91_A_first_tap_selects_an_item_without_editing_it()
    {
        var device = new Device();

        "Given a tree with the items 'Ideas' and 'Reading'"
            .x(() => device.Write("Ideas", "Reading"));

        "When the user taps 'Ideas'"
            .x(() => device.Tap("Ideas"));

        "Then 'Ideas' is selected and not being edited"
            .x(() =>
            {
                device.Selected.ShouldBe("Ideas");
                device.Outline.ShouldBe("- Ideas\n- Reading");
            });
    }

    [Scenario]
    public void D_91_A_second_tap_on_the_selected_item_opens_its_title_for_editing()
    {
        var device = new Device();

        "Given a tree with the items 'Ideas' and 'Reading', with 'Ideas' selected"
            .x(() => device.Write("Ideas", "Reading").Tap("Ideas"));

        "When the user taps 'Ideas' again"
            .x(() => device.Tap("Ideas"));

        "Then its title is being edited"
            .x(() => device.Outline.ShouldBe("- Ideas|\n- Reading"));
    }

    [Scenario]
    public void D_94_Leaving_the_field_of_the_edited_line_saves_it()
    {
        var device = new Device();

        "Given the item 'Ideas' being edited"
            .x(() => device.Write("Ideas").Edit("Ideas"));

        "When the user types 'Thoughts' and the field loses the focus"
            .x(() => device.Type("Thoughts").Leave("Thoughts"));

        "Then the item is called 'Thoughts'"
            .x(() => device.Outline.ShouldBe("- Thoughts"));
    }

    [Scenario]
    public void D_94_A_line_stays_edited_when_the_field_at_its_old_place_loses_the_focus()
    {
        var device = new Device();

        "Given the item 'Ideas' and a new line typed 'Draft' below it"
            .x(() => device.Write("Ideas").Tap("Ideas").AddHere().Type("Draft"));

        "When the user indents and the field at the line's old place loses the focus"
            .x(() => device.IndentAndLeaveTheOldField());

        "Then 'Draft' is still being edited, nested under 'Ideas'"
            .x(() => device.Outline.ShouldBe("- Ideas\n  - Draft|"));
    }

    [Scenario]
    public void D_93_Leaving_the_previous_line_after_Enter_keeps_the_new_line_being_edited()
    {
        var device = new Device();

        "Given the items 'Ideas' and 'Reading', with 'Ideas' being edited"
            .x(() => device.Write("Ideas", "Reading").Edit("Ideas"));

        "When the user presses Enter and the field of 'Ideas' then loses the focus"
            .x(() => device.Enter().Leave("Ideas"));

        "Then the new line below 'Ideas' is still being edited"
            .x(() => device.Outline.ShouldBe("- Ideas\n- |\n- Reading"));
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

    [Scenario]
    public void D_91_Editing_a_title_puts_the_keyboard_in_its_title_field()
    {
        var device = new Device();

        "Given a tree with the items 'Ideas' and 'Reading', with 'Ideas' selected"
            .x(() => device.Write("Ideas", "Reading").Tap("Ideas"));

        "When the user taps 'Ideas' again"
            .x(() => device.Tap("Ideas"));

        "Then the keyboard is in the title field of 'Ideas'"
            .x(() =>
            {
                device.Focused.ShouldBe("Ideas");
                device.KeyboardTarget.ShouldBe(KeyboardTarget.Title);
            });
    }

    [Scenario]
    public void D_70_A_title_being_edited_keeps_its_markers()
    {
        var device = new Device();

        "Given the item 'Read **slowly**'"
            .x(() => device.Write("Read **slowly**"));

        "When the user edits it"
            .x(() => device.Edit("Read **slowly**"));

        "Then the field holds the title with its markers"
            .x(() => device.Outline.ShouldBe("- Read **slowly**|"));
    }
}
