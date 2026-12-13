using LambdaTale;
using ThoughtTree.Client.App.Outline;
using ThoughtTree.Client.App.Specs.Support;

namespace ThoughtTree.Client.App.Specs.Outline;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-041")]
[Trait("ADR", "ADR-064")]
public sealed class DraggingSpecs
{
    [Scenario]
    public void D_89_The_top_third_of_a_row_marks_the_place_above_it()
    {
        var device = new Device();

        "Given 'Ideas' with the child 'Draft', then 'Reading' and 'Travel', with 'Travel' lifted"
            .x(() => device.Write("Ideas", "  Draft", "Reading", "Travel").Lift("Travel"));

        "When the user drags it over the top third of 'Reading'"
            .x(() => device.DragOverTopOf("Reading"));

        "Then 'Reading' shows the landing place above it"
            .x(() => device.StateOf("Reading").ShouldBe(NodeState.LandingAbove));
    }

    [Scenario]
    public void D_89_The_middle_of_a_row_marks_the_place_inside_it()
    {
        var device = new Device();

        "Given 'Ideas' with the child 'Draft', then 'Reading' and 'Travel', with 'Travel' lifted"
            .x(() => device.Write("Ideas", "  Draft", "Reading", "Travel").Lift("Travel"));

        "When the user drags it over the middle of 'Reading'"
            .x(() => device.DragOverMiddleOf("Reading"));

        "Then 'Reading' shows the landing place inside it"
            .x(() => device.StateOf("Reading").ShouldBe(NodeState.LandingInside));
    }

    [Scenario]
    public void D_89_The_bottom_third_of_a_row_marks_the_place_below_it()
    {
        var device = new Device();

        "Given 'Ideas' with the child 'Draft', then 'Reading' and 'Travel', with 'Travel' lifted"
            .x(() => device.Write("Ideas", "  Draft", "Reading", "Travel").Lift("Travel"));

        "When the user drags it over the bottom third of 'Draft'"
            .x(() => device.DragOverBottomOf("Draft"));

        "Then 'Draft' shows the landing place below it"
            .x(() => device.StateOf("Draft").ShouldBe(NodeState.LandingBelow));
    }

    [Scenario]
    public void D_89_The_bottom_third_of_an_expanded_row_with_items_inside_marks_the_place_before_its_first_item()
    {
        var device = new Device();

        "Given 'Ideas' with the child 'Draft', then 'Reading' and 'Travel', with 'Travel' lifted"
            .x(() => device.Write("Ideas", "  Draft", "Reading", "Travel").Lift("Travel"));

        "When the user drags it over the bottom third of 'Ideas'"
            .x(() => device.DragOverBottomOf("Ideas"));

        "Then 'Draft' shows the landing place above it"
            .x(() => device.StateOf("Draft").ShouldBe(NodeState.LandingAbove));

        "And 'Ideas' shows no landing place"
            .x(() => device.StateOf("Ideas").ShouldBe(NodeState.Plain));
    }

    [Scenario]
    public void D_89_The_bottom_third_of_a_collapsed_row_marks_the_place_below_it()
    {
        var device = new Device();

        "Given 'Ideas' with the child 'Draft' collapsed, then 'Reading' and 'Travel', with 'Travel' lifted"
            .x(() => device.Write("Ideas", "  Draft", "Reading", "Travel").TapArrowOf("Ideas").Lift("Travel"));

        "When the user drags it over the bottom third of 'Ideas'"
            .x(() => device.DragOverBottomOf("Ideas"));

        "Then 'Ideas' shows the landing place below it"
            .x(() => device.StateOf("Ideas").ShouldBe(NodeState.LandingBelow));
    }

    [Scenario]
    public void D_89_A_row_of_the_lifted_items_own_branch_shows_no_landing_place()
    {
        var device = new Device();

        "Given 'Ideas' with the child 'Draft', then 'Reading', with 'Ideas' lifted"
            .x(() => device.Write("Ideas", "  Draft", "Reading").Lift("Ideas"));

        "When the user drags it over the middle of 'Draft'"
            .x(() => device.DragOverMiddleOf("Draft"));

        "Then no row shows a landing place"
            .x(() => device.ShowsNoLandingPlace.ShouldBeTrue());
    }

    [Scenario]
    public void D_89_Dragging_outside_the_list_shows_no_landing_place()
    {
        var device = new Device();

        "Given the items 'Ideas', 'Reading' and 'Travel', with 'Travel' lifted and dragged over the middle of 'Ideas'"
            .x(() => device.Write("Ideas", "Reading", "Travel").Lift("Travel").DragOverMiddleOf("Ideas"));

        "When the user drags it outside the list"
            .x(() => device.DragOutside());

        "Then no row shows a landing place"
            .x(() => device.ShowsNoLandingPlace.ShouldBeTrue());
    }

    [Scenario]
    public void D_88_The_lifted_row_keeps_its_place_while_it_is_dragged()
    {
        var device = new Device();

        "Given the items 'Ideas', 'Reading' and 'Travel', with 'Travel' lifted"
            .x(() => device.Write("Ideas", "Reading", "Travel").Lift("Travel"));

        "When the user drags it over the top third of 'Ideas'"
            .x(() => device.DragOverTopOf("Ideas"));

        "Then the outline is unchanged and 'Travel' is still lifted"
            .x(() =>
            {
                device.Outline.ShouldBe("- Ideas\n- Reading\n- Travel");
                device.Lifted.ShouldBe("Travel");
            });
    }
}
