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
        var device = new Device();

        "Given the item 'Ideas' and a new line being edited below it"
            .x(() => device.Write("Ideas").Tap("Ideas").AddHere());

        "When the user types a space"
            .x(() => device.Type(" "));

        "Then the empty line is nested under 'Ideas' and still being edited"
            .x(() => device.Outline.ShouldBe("- Ideas\n  - |"));
    }

    [Scenario]
    public void D_2_A_space_typed_after_the_first_character_stays_in_the_title()
    {
        var device = new Device();

        "Given the item 'Ideas' and a new line typed 'Big' below it"
            .x(() => device.Write("Ideas").Tap("Ideas").AddHere().Type("Big"));

        "When the user types a space"
            .x(() => device.Type("Big "));

        "Then the line stays at its level with the space in its title"
            .x(() => device.Outline.ShouldBe("- Ideas\n- Big |"));
    }

    [Scenario]
    public void D_3_D_76_Backspace_in_an_empty_title_places_the_line_directly_after_its_former_parent()
    {
        var device = new Device();

        "Given 'Ideas' with the child 'Draft', then 'Reading', and a new empty line being edited as the first child of 'Ideas'"
            .x(() => device.Write("Ideas", "  Draft", "Reading").Tap("Ideas").AddHere());

        "When the user presses Backspace"
            .x(() => device.Backspace());

        "Then the empty line stands at the top level between 'Ideas' and 'Reading'"
            .x(() => device.Outline.ShouldBe("- Ideas\n  - Draft\n- |\n- Reading"));
    }

    [Scenario]
    public void D_3_Backspace_in_an_empty_new_line_at_the_top_level_removes_the_line()
    {
        var device = new Device();

        "Given the item 'Ideas' and a new line being edited below it at the top level"
            .x(() => device.Write("Ideas").Tap("Ideas").AddHere());

        "When the user presses Backspace"
            .x(() => device.Backspace());

        "Then the empty line is gone and 'Ideas' is selected"
            .x(() =>
            {
                device.Outline.ShouldBe("- Ideas");
                device.Selected.ShouldBe("Ideas");
            });
    }

    [Scenario]
    public void D_3_Backspace_in_a_title_with_text_moves_nothing()
    {
        var device = new Device();

        "Given 'Ideas' with the child 'Draft', with 'Draft' being edited"
            .x(() => device.Write("Ideas", "  Draft").Edit("Draft"));

        "When the user presses Backspace"
            .x(() => device.Backspace());

        "Then 'Draft' stays nested under 'Ideas'"
            .x(() => device.Outline.ShouldBe("- Ideas\n  - Draft|"));
    }

    [Scenario]
    public void D_3_D_76_Backspace_in_the_erased_title_of_a_nested_item_moves_it_after_its_former_parent()
    {
        var device = new Device();

        "Given 'Ideas' with the child 'Draft', with 'Draft' being edited and its title erased"
            .x(() => device.Write("Ideas", "  Draft").Edit("Draft").Type(""));

        "When the user presses Backspace, types 'Draft' and is done"
            .x(() => device.Backspace().Type("Draft").Done());

        "Then 'Draft' stands at the top level after 'Ideas'"
            .x(() => device.Outline.ShouldBe("- Ideas\n- Draft"));
    }

    [Scenario]
    [Trait("ADR", "ADR-066")]
    public void D_203_Backspace_in_the_empty_first_line_of_the_sheet_does_nothing()
    {
        var device = new Device();

        "Given the capture sheet with its empty first line"
            .x(() => device.Capture());

        "When the user presses Backspace in the empty line"
            .x(() => device.Backspace());

        "Then the sheet still shows the empty line being typed"
            .x(() => device.CaptureSheet.ShouldBe("- |"));
    }

    [Scenario]
    [Trait("ADR", "ADR-066")]
    public void D_203_Backspace_in_an_empty_line_after_a_captured_item_does_nothing()
    {
        var device = new Device();

        "Given the capture sheet with 'Trip' captured and a new empty line"
            .x(() => device.Capture().Type("Trip").Enter());

        "When the user presses Backspace in the empty line"
            .x(() => device.Backspace());

        "Then the sheet still shows 'Trip' and the empty line being typed"
            .x(() => device.CaptureSheet.ShouldBe("- Trip\n- |"));
    }
}
