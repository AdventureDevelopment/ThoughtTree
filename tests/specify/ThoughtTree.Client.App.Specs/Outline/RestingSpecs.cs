using LambdaTale;
using ThoughtTree.Client.App.Outline;
using ThoughtTree.Client.App.Specs.Support;

namespace ThoughtTree.Client.App.Specs.Outline;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-041")]
[Trait("ADR", "ADR-064")]
public sealed class RestingSpecs
{
    [Scenario]
    public void D_89_Resting_in_the_middle_of_a_collapsed_row_opens_it()
    {
        var device = new Device();

        "Given 'Ideas' with the child 'Draft' collapsed, then 'Travel', with 'Travel' lifted and dragged over the middle of 'Ideas'"
            .x(() => device.Write("Ideas", "  Draft", "Travel").TapArrowOf("Ideas").Lift("Travel").DragOverMiddleOf("Ideas"));

        "When the finger rests on 'Ideas'"
            .x(() => device.RestOn("Ideas"));

        "Then 'Ideas' is open and still shows the landing place inside it"
            .x(() =>
            {
                device.MarkOf("Ideas").ShouldBe(Mark.Expanded);
                device.StateOf("Ideas").ShouldBe(NodeState.LandingInside);
            });
    }

    [Scenario]
    public void D_89_Resting_on_a_row_that_shows_no_landing_place_inside_leaves_it_collapsed()
    {
        var device = new Device();

        "Given 'Ideas' with the child 'Draft' collapsed, then 'Travel', with 'Travel' lifted and dragged over the top third of 'Ideas'"
            .x(() => device.Write("Ideas", "  Draft", "Travel").TapArrowOf("Ideas").Lift("Travel").DragOverTopOf("Ideas"));

        "When the finger rests on 'Ideas'"
            .x(() => device.RestOn("Ideas"));

        "Then 'Ideas' stays collapsed"
            .x(() => device.MarkOf("Ideas").ShouldBe(Mark.Collapsed));
    }
}
