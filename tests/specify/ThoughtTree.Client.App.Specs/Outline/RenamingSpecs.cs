using LambdaTale;
using ThoughtTree.Client.App.Specs.Support;

namespace ThoughtTree.Client.App.Specs.Outline;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-041")]
public sealed class RenamingSpecs
{
    [Scenario]
    public void D_91_A_first_tap_selects_an_item_and_a_second_tap_opens_its_title_for_editing()
    {
        var phone = new Phone();

        "Given a tree with the items 'Ideas' and 'Reading'"
            .x(() => phone.Write("Ideas", "Reading"));

        "When the user taps 'Ideas'"
            .x(() => phone.Tap("Ideas"));

        "Then 'Ideas' is selected and not being edited"
            .x(() =>
            {
                phone.Selected.ShouldBe("Ideas");
                phone.Outline.ShouldBe("- Ideas\n- Reading");
            });

        "And when the user taps 'Ideas' again"
            .x(() => phone.Tap("Ideas"));

        "Then its title is being edited"
            .x(() => phone.Outline.ShouldBe("- Ideas|\n- Reading"));
    }

    [Scenario]
    public void D_94_Leaving_the_title_saves_the_new_title()
    {
        var phone = new Phone();

        "Given the item 'Ideas' being edited"
            .x(() => phone.Write("Ideas").Tap("Ideas").Tap("Ideas"));

        "When the user types 'Thoughts' and is done"
            .x(() => phone.Type("Thoughts").Done());

        "Then the item is called 'Thoughts' and stays selected"
            .x(() =>
            {
                phone.Outline.ShouldBe("- Thoughts");
                phone.Selected.ShouldBe("Thoughts");
            });
    }

    [Scenario]
    public void D_94_Escape_cancels_the_edit_and_brings_back_the_previous_title()
    {
        var phone = new Phone();

        "Given the item 'Ideas' being edited"
            .x(() => phone.Write("Ideas").Tap("Ideas").Tap("Ideas"));

        "When the user types 'Thoughts' and presses Escape"
            .x(() => phone.Type("Thoughts").Cancel());

        "Then the item is still called 'Ideas'"
            .x(() => phone.Outline.ShouldBe("- Ideas"));
    }

    [Scenario]
    public void D_100_An_item_whose_title_is_erased_stays_as_untitled()
    {
        var phone = new Phone();

        "Given 'Ideas' with the child 'Draft', and 'Ideas' being edited"
            .x(() => phone.Write("Ideas", "  Draft").Tap("Ideas").Tap("Ideas"));

        "When the user erases the title and is done"
            .x(() => phone.Type("").Done());

        "Then the item stays with its child, untitled"
            .x(() => phone.Outline.ShouldBe("- (untitled)\n  - Draft"));
    }

    [Scenario]
    public void D_93_Leaving_the_previous_line_after_Enter_keeps_the_new_line_being_edited()
    {
        var phone = new Phone();

        "Given the items 'Ideas' and 'Reading', with 'Ideas' being edited"
            .x(() => phone.Write("Ideas", "Reading").Tap("Ideas").Tap("Ideas"));

        "When the user presses Enter and the field of 'Ideas' then loses the focus"
            .x(() => phone.Enter().Leave("Ideas"));

        "Then the new line below 'Ideas' is still being edited"
            .x(() => phone.Outline.ShouldBe("- Ideas\n- |\n- Reading"));
    }

    [Scenario]
    public void D_94_Leaving_the_field_of_the_edited_line_saves_it()
    {
        var phone = new Phone();

        "Given the item 'Ideas' being edited"
            .x(() => phone.Write("Ideas").Tap("Ideas").Tap("Ideas"));

        "When the user types 'Thoughts' and the field loses the focus"
            .x(() => phone.Type("Thoughts").Leave("Thoughts"));

        "Then the item is called 'Thoughts'"
            .x(() => phone.Outline.ShouldBe("- Thoughts"));
    }
}
