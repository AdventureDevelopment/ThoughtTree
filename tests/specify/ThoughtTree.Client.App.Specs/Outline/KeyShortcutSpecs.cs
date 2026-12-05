using LambdaTale;
using ThoughtTree.Client.App.Specs.Support;

namespace ThoughtTree.Client.App.Specs.Outline;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-041")]
[Trait("ADR", "ADR-064")]
public sealed class KeyShortcutSpecs
{
    [Scenario]
    public void D_2_A_space_typed_first_in_an_empty_title_nests_the_line_under_the_line_above()
    {
        var phone = new Phone();

        "Given the item 'Ideas' and a new line being edited below it"
            .x(() => phone.Write("Ideas").Tap("Ideas").AddHere());

        "When the user types a space"
            .x(() => phone.Type(" "));

        "Then the empty line is nested under 'Ideas' and still being edited"
            .x(() => phone.Outline.ShouldBe("- Ideas\n  - |"));
    }

    [Scenario]
    public void D_2_A_space_typed_after_the_first_character_stays_in_the_title()
    {
        var phone = new Phone();

        "Given the item 'Ideas' and a new line typed 'Big' below it"
            .x(() => phone.Write("Ideas").Tap("Ideas").AddHere().Type("Big"));

        "When the user types a space"
            .x(() => phone.Type("Big "));

        "Then the line stays at its level with the space in its title"
            .x(() => phone.Outline.ShouldBe("- Ideas\n- Big |"));
    }

    [Scenario]
    public void D_3_D_76_Backspace_in_an_empty_title_places_the_line_directly_after_its_former_parent()
    {
        var phone = new Phone();

        "Given 'Ideas' with the child 'Draft', then 'Reading', and a new empty line being edited as the first child of 'Ideas'"
            .x(() => phone.Write("Ideas", "  Draft", "Reading").Tap("Ideas").AddHere());

        "When the user presses Backspace"
            .x(() => phone.Backspace());

        "Then the empty line stands at the top level between 'Ideas' and 'Reading'"
            .x(() => phone.Outline.ShouldBe("- Ideas\n  - Draft\n- |\n- Reading"));
    }

    [Scenario]
    public void D_3_Backspace_in_an_empty_new_line_at_the_top_level_removes_the_line()
    {
        var phone = new Phone();

        "Given the item 'Ideas' and a new line being edited below it at the top level"
            .x(() => phone.Write("Ideas").Tap("Ideas").AddHere());

        "When the user presses Backspace"
            .x(() => phone.Backspace());

        "Then the empty line is gone and 'Ideas' is selected"
            .x(() =>
            {
                phone.Outline.ShouldBe("- Ideas");
                phone.Selected.ShouldBe("Ideas");
            });
    }

    [Scenario]
    public void D_3_Backspace_in_a_title_with_text_moves_nothing()
    {
        var phone = new Phone();

        "Given 'Ideas' with the child 'Draft', with 'Draft' being edited"
            .x(() => phone.Write("Ideas", "  Draft").Tap("Draft").Tap("Draft"));

        "When the user presses Backspace"
            .x(() => phone.Backspace());

        "Then 'Draft' stays nested under 'Ideas'"
            .x(() => phone.Outline.ShouldBe("- Ideas\n  - Draft|"));
    }

    [Scenario]
    public void D_3_D_76_Backspace_in_the_erased_title_of_a_nested_item_moves_it_after_its_former_parent()
    {
        var phone = new Phone();

        "Given 'Ideas' with the child 'Draft', with 'Draft' being edited and its title erased"
            .x(() => phone.Write("Ideas", "  Draft").Tap("Draft").Tap("Draft").Type(""));

        "When the user presses Backspace, types 'Draft' and is done"
            .x(() => phone.Backspace().Type("Draft").Done());

        "Then 'Draft' stands at the top level after 'Ideas'"
            .x(() => phone.Outline.ShouldBe("- Ideas\n- Draft"));
    }
}
