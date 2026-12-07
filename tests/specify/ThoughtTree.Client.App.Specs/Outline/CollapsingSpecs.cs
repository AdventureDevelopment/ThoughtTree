using LambdaTale;
using ThoughtTree.Client.App.Outline;
using ThoughtTree.Client.App.Specs.Support;

namespace ThoughtTree.Client.App.Specs.Outline;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-013")]
[Trait("ADR", "ADR-041")]
[Trait("ADR", "ADR-064")]
public sealed class CollapsingSpecs
{
    [Scenario]
    public void D_71_Collapsing_an_item_hides_its_children_and_counts_the_items_directly_inside()
    {
        var device = new Device();

        "Given 'Ideas' with the children 'Draft' and 'Sketch', and 'Draft' with the child 'Notes'"
            .x(() => device.Write("Ideas", "  Draft", "    Notes", "  Sketch", "Reading"));

        "When the user taps the arrow of 'Ideas'"
            .x(() => device.ToggleArrowOf("Ideas"));

        "Then the children of 'Ideas' are hidden"
            .x(() => device.Outline.ShouldBe("- Ideas\n- Reading"));

        "And 'Ideas' is collapsed with two items directly inside"
            .x(() =>
            {
                device.BranchOf("Ideas").ShouldBe(NodeBranch.Collapsed);
                device.ItemsInside("Ideas").ShouldBe(2);
            });
    }

    [Scenario]
    public void D_71_An_item_without_children_has_no_arrow_to_collapse()
    {
        var device = new Device();

        "Given the items 'Ideas' and 'Reading'"
            .x(() => device.Write("Ideas", "Reading"));

        "When the user taps the dot of 'Ideas'"
            .x(() => device.ToggleArrowOf("Ideas"));

        "Then 'Ideas' stays an item without children"
            .x(() => device.BranchOf("Ideas").ShouldBe(NodeBranch.None));
    }

    [Scenario]
    public void D_201_Collapsing_the_item_around_the_selected_line_selects_that_item()
    {
        var device = new Device();

        "Given 'Ideas' with the child 'Draft', and 'Draft' selected"
            .x(() => device.Write("Ideas", "  Draft").Tap("Draft"));

        "When the user taps the arrow of 'Ideas'"
            .x(() => device.ToggleArrowOf("Ideas"));

        "Then 'Ideas' is selected"
            .x(() => device.Selected.ShouldBe("Ideas"));
    }

    [Scenario]
    public void D_201_Collapsing_another_item_while_a_line_is_edited_saves_that_line()
    {
        var device = new Device();

        "Given 'Ideas' with the child 'Draft', and 'Reading' being edited"
            .x(() => device.Write("Ideas", "  Draft", "Reading").Edit("Reading").Type("Reading list"));

        "When the user taps the arrow of 'Ideas'"
            .x(() => device.ToggleArrowOf("Ideas"));

        "Then 'Reading list' is saved and 'Ideas' is collapsed"
            .x(() => device.Outline.ShouldBe("- Ideas\n- Reading list"));
    }

    [Scenario]
    public void D_79_Collapse_all_collapses_every_item_with_children_in_the_view()
    {
        var device = new Device();

        "Given 'Ideas' with the child 'Draft' that has the child 'Notes', and 'Reading' with the child 'Article'"
            .x(() => device.Write("Ideas", "  Draft", "    Notes", "Reading", "  Article"));

        "When the user chooses Collapse all"
            .x(() => device.CollapseAll());

        "Then only the top-level items show, each collapsed"
            .x(() =>
            {
                device.Outline.ShouldBe("- Ideas\n- Reading");
                device.BranchOf("Ideas").ShouldBe(NodeBranch.Collapsed);
                device.BranchOf("Reading").ShouldBe(NodeBranch.Collapsed);
            });
    }

    [Scenario]
    public void D_201_Collapse_all_selects_the_top_level_item_around_the_selected_line()
    {
        var device = new Device();

        "Given 'Ideas' with the child 'Draft' that has the child 'Notes', and 'Notes' selected"
            .x(() => device.Write("Ideas", "  Draft", "    Notes").Tap("Notes"));

        "When the user chooses Collapse all"
            .x(() => device.CollapseAll());

        "Then 'Ideas' is selected"
            .x(() => device.Selected.ShouldBe("Ideas"));
    }
}
