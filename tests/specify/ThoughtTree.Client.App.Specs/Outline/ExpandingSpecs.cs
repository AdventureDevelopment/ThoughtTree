using LambdaTale;
using ThoughtTree.Client.App.Outline;
using ThoughtTree.Client.App.Specs.Support;

namespace ThoughtTree.Client.App.Specs.Outline;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-013")]
[Trait("ADR", "ADR-041")]
[Trait("ADR", "ADR-064")]
public sealed class ExpandingSpecs
{
    [Scenario]
    public void D_71_Expanding_a_collapsed_item_shows_its_children_again()
    {
        var device = new Device();

        "Given 'Ideas' with the child 'Draft', collapsed"
            .x(() => device.Write("Ideas", "  Draft", "Reading").ToggleArrowOf("Ideas"));

        "When the user taps the arrow of 'Ideas' again"
            .x(() => device.ToggleArrowOf("Ideas"));

        "Then 'Draft' shows again inside the expanded 'Ideas'"
            .x(() =>
            {
                device.Outline.ShouldBe("- Ideas\n  - Draft\n- Reading");
                device.BranchOf("Ideas").ShouldBe(NodeBranch.Expanded);
            });
    }

    [Scenario]
    public void D_71_Collapsed_items_inside_stay_collapsed_when_their_parent_is_expanded()
    {
        var device = new Device();

        "Given 'Ideas' with the child 'Draft' that has the child 'Notes', both collapsed"
            .x(() => device.Write("Ideas", "  Draft", "    Notes").ToggleArrowOf("Draft").ToggleArrowOf("Ideas"));

        "When the user taps the arrow of 'Ideas'"
            .x(() => device.ToggleArrowOf("Ideas"));

        "Then 'Draft' shows, still collapsed"
            .x(() =>
            {
                device.Outline.ShouldBe("- Ideas\n  - Draft");
                device.BranchOf("Draft").ShouldBe(NodeBranch.Collapsed);
            });
    }

    [Scenario]
    public void D_79_Expand_all_expands_every_collapsed_item_in_the_view()
    {
        var device = new Device();

        "Given 'Ideas' with the child 'Draft' that has the child 'Notes', all collapsed"
            .x(() => device.Write("Ideas", "  Draft", "    Notes").CollapseAll());

        "When the user chooses Expand all"
            .x(() => device.ExpandAll());

        "Then every item shows"
            .x(() => device.Outline.ShouldBe("- Ideas\n  - Draft\n    - Notes"));
    }
}
