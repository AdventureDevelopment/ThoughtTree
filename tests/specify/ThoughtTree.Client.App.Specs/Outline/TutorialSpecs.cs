using LambdaTale;
using ThoughtTree.Client.App.Specs.Support;

namespace ThoughtTree.Client.App.Specs.Outline;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-041")]
public sealed class TutorialSpecs
{
    [Scenario]
    public void D_69_A_first_start_shows_the_tutorial_tree_with_its_items_nested()
    {
        Phone phone = default!;

        "When the app starts for the first time with a tutorial of the lessons 'Welcome' and 'Ready', each with one line"
            .x(() => phone = Phone.FirstStart("Welcome", "  Tap a line to select it", "Ready", "  Write your own thoughts"));

        "Then the outline shows the tutorial's items, nested as in the tutorial"
            .x(() => phone.Outline.ShouldBe("- Welcome\n  - Tap a line to select it\n- Ready\n  - Write your own thoughts"));
    }

    [Scenario]
    public void D_69_The_tutorial_items_are_ordinary_items_the_user_can_rename()
    {
        Phone phone = default!;

        "Given a first start with the tutorial lesson 'Welcome'"
            .x(() => phone = Phone.FirstStart("Welcome"));

        "When the user taps 'Welcome' twice, types 'Hello' and is done"
            .x(() => phone.Tap("Welcome").Tap("Welcome").Type("Hello").Done());

        "Then the item is called 'Hello'"
            .x(() => phone.Outline.ShouldBe("- Hello"));
    }

    [Scenario]
    public void D_95_Adding_here_after_a_first_start_puts_the_new_item_after_the_tutorial()
    {
        Phone phone = default!;

        "Given a first start with the tutorial lessons 'Welcome' and 'Ready'"
            .x(() => phone = Phone.FirstStart("Welcome", "Ready"));

        "When the user adds here, types 'Travel' and is done"
            .x(() => phone.AddHere().Type("Travel").Done());

        "Then 'Travel' is the last item of the tree"
            .x(() => phone.Outline.ShouldBe("- Welcome\n- Ready\n- Travel"));
    }
}
