using LambdaTale;
using ThoughtTree.Client.App.Specs.Support;

namespace ThoughtTree.Client.App.Specs.Outline;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-041")]
public sealed class MovingSpecs
{
    [Scenario]
    public void D_54_Moving_up_swaps_the_item_with_the_one_above_it()
    {
        var phone = new Phone();

        "Given the items 'Ideas', 'Reading' and 'Travel', with 'Travel' being edited"
            .x(() => phone.Write("Ideas", "Reading", "Travel").Tap("Travel").Tap("Travel"));

        "When the user moves it up"
            .x(() => phone.MoveUp().Done());

        "Then 'Travel' stands between 'Ideas' and 'Reading'"
            .x(() => phone.Outline.ShouldBe("- Ideas\n- Travel\n- Reading"));
    }

    [Scenario]
    public void D_54_Moving_down_swaps_the_item_with_the_one_below_it()
    {
        var phone = new Phone();

        "Given the items 'Ideas', 'Reading' and 'Travel', with 'Ideas' being edited"
            .x(() => phone.Write("Ideas", "Reading", "Travel").Tap("Ideas").Tap("Ideas"));

        "When the user moves it down"
            .x(() => phone.MoveDown().Done());

        "Then 'Ideas' stands between 'Reading' and 'Travel'"
            .x(() => phone.Outline.ShouldBe("- Reading\n- Ideas\n- Travel"));
    }

    [Scenario]
    public void D_54_An_item_moves_only_among_the_items_of_its_level_and_takes_its_children_along()
    {
        var phone = new Phone();

        "Given 'Ideas' with the child 'Draft', then 'Reading', with 'Ideas' being edited"
            .x(() => phone.Write("Ideas", "  Draft", "Reading").Tap("Ideas").Tap("Ideas"));

        "When the user moves it down twice"
            .x(() => phone.MoveDown().MoveDown().Done());

        "Then 'Ideas' with its child stands after 'Reading'"
            .x(() => phone.Outline.ShouldBe("- Reading\n- Ideas\n  - Draft"));
    }

    [Scenario]
    public void D_54_A_new_line_moves_up_before_it_is_typed()
    {
        var phone = new Phone();

        "Given the items 'Ideas' and 'Reading', and a new line being edited below 'Reading'"
            .x(() => phone.Write("Ideas", "Reading").Tap("Reading").AddHere());

        "When the user moves it up and types 'Travel'"
            .x(() => phone.MoveUp().Type("Travel").Done());

        "Then 'Travel' stands between 'Ideas' and 'Reading'"
            .x(() => phone.Outline.ShouldBe("- Ideas\n- Travel\n- Reading"));
    }
}
