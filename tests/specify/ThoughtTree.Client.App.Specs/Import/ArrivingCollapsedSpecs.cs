using LambdaTale;
using ThoughtTree.Client.App.Outline;
using ThoughtTree.Client.App.Specs.Support;

namespace ThoughtTree.Client.App.Specs.Import;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-013")]
[Trait("ADR", "ADR-080")]
public sealed class ArrivingCollapsedSpecs
{
    private const string ThreeLevels = """<opml><body><outline text="Plan"><outline text="Step"><outline text="Detail"/></outline><outline text="Goal"/></outline></body></opml>""";

    [Scenario]
    public void D_204_The_copy_arrives_as_one_collapsed_line()
    {
        var device = new Device();

        "Given 'Ideas' with 'Draft' inside"
            .x(() => device.Write("Ideas", "  Draft"));

        "When the user imports a file with three levels into it"
            .x(async () => await device.ImportFileAsync("Ideas", "plan.opml", ThreeLevels));

        "Then 'Ideas' stays expanded and shows the copy as one line"
            .x(() => device.Outline.ShouldBe("- Ideas\n  - Plan\n  - Draft"));

        "And the copy is collapsed and counts what is directly inside"
            .x(() => (device.MarkOf("Plan"), device.ItemsInside("Plan")).ShouldBe((Mark.Collapsed, 2)));

        "And 'Ideas' keeps the selection and the keyboard"
            .x(() => (device.Selected, device.Focused).ShouldBe(("Ideas", "Ideas")));
    }

    [Scenario]
    public void D_204_Expanding_the_copy_shows_its_first_level_with_everything_below_collapsed()
    {
        var device = new Device();

        "Given a file with three levels imported into 'Ideas'"
            .x(async () => await device.Write("Ideas").ImportFileAsync("Ideas", "plan.opml", ThreeLevels));

        "When the user expands the copy"
            .x(() => device.TapArrowOf("Plan"));

        "Then its first level shows"
            .x(() => device.Outline.ShouldBe("- Ideas\n  - Plan\n    - Step\n    - Goal"));

        "And an item with items inside is collapsed, one without has a dot"
            .x(() => (device.MarkOf("Step"), device.MarkOf("Goal")).ShouldBe((Mark.Collapsed, Mark.Dot)));
    }

    [Scenario]
    public void D_204_The_report_stands_inside_the_collapsed_copy()
    {
        var device = new Device();

        "Given 'Ideas'"
            .x(() => device.Write("Ideas"));

        "When the user imports a single item with a detail left out"
            .x(async () => await device.ImportFileAsync("Ideas", "plan.opml", """<opml><body><outline text="Plan" created="1"/></body></opml>"""));

        "Then the item is collapsed with the report inside"
            .x(() => (device.Outline, device.MarkOf("Plan"), device.ItemsInside("Plan")).ShouldBe(("- Ideas\n  - Plan", Mark.Collapsed, 1)));
    }

    [Scenario]
    public void D_204_The_copy_arrives_collapsed_on_the_Focus_page_too()
    {
        var device = new Device();

        "Given 'Ideas' open in Focus, with 'Draft' inside"
            .x(() => device.Write("Ideas", "  Draft").Focus("Ideas"));

        "When the user imports a file with three levels into 'Draft'"
            .x(async () => await device.ImportFileAsync("Draft", "plan.opml", ThreeLevels));

        "Then the page shows the copy as one line, and 'Draft' stays selected"
            .x(() => (device.Branch, device.Selected).ShouldBe(("- Draft\n  - Plan", "Draft")));
    }
}
