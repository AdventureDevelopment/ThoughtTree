using LambdaTale;
using ThoughtTree.Client.App.Outline;
using ThoughtTree.Client.App.Specs.Support;

namespace ThoughtTree.Client.App.Specs.Outline;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-041")]
[Trait("ADR", "ADR-064")]
public sealed class OpeningMoreSpecs
{
    [Scenario]
    public void D_201_D_79_Opening_More_offers_Collapse_all_first_and_then_Expand_all()
    {
        var device = new Device();

        "When the user opens More"
            .x(() => device.OpenMore());

        "Then More is open with Collapse all focused, and Expand all comes next"
            .x(() =>
            {
                device.More.ShouldBe(MoreMenu.Open);
                device.FocusedInMore.ShouldBe(MoreEntry.CollapseAll);
                device.NextInMore().FocusedInMore.ShouldBe(MoreEntry.ExpandAll);
            });
    }

    [Scenario]
    public void D_201_ADR_033_Going_up_from_the_first_entry_of_More_focuses_the_last()
    {
        var device = new Device();

        "Given More open"
            .x(() => device.OpenMore());

        "When the user goes up"
            .x(() => device.PreviousInMore());

        "Then Expand all is focused"
            .x(() => device.FocusedInMore.ShouldBe(MoreEntry.ExpandAll));
    }

    [Scenario]
    public void D_201_Opening_More_while_a_line_is_edited_saves_the_line()
    {
        var device = new Device();

        "Given 'Ideas' being edited as 'Ideas and plans'"
            .x(() => device.Write("Ideas").Edit("Ideas").Type("Ideas and plans"));

        "When the user opens More"
            .x(() => device.OpenMore());

        "Then 'Ideas and plans' is saved"
            .x(() => device.Outline.ShouldBe("- Ideas and plans"));
    }
}
