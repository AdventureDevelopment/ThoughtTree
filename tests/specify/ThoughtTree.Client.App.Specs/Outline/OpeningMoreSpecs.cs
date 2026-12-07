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
    public void D_201_D_79_Opening_More_offers_Collapse_all_first()
    {
        var device = new Device();

        "Given a tree with the item 'Ideas'"
            .x(() => device.Write("Ideas"));

        "When the user opens More"
            .x(() => device.OpenMore());

        "Then More is open with Collapse all highlighted"
            .x(() =>
            {
                device.More.ShouldBe(MoreMenu.Open);
                device.HighlightedInMore.ShouldBe(MoreEntry.CollapseAll);
            });
    }

    [Scenario]
    public void D_201_D_79_Going_down_from_the_first_entry_of_More_highlights_Expand_all()
    {
        var device = new Device();

        "Given More open"
            .x(() => device.OpenMore());

        "When the user goes down"
            .x(() => device.NextInMore());

        "Then Expand all is highlighted"
            .x(() => device.HighlightedInMore.ShouldBe(MoreEntry.ExpandAll));
    }

    [Scenario]
    public void Closing_More_leaves_no_entry_highlighted()
    {
        var device = new Device();

        "Given More open"
            .x(() => device.OpenMore());

        "When the user closes More"
            .x(() => device.CloseMore());

        "Then More is closed and no entry is highlighted"
            .x(() =>
            {
                device.More.ShouldBe(MoreMenu.Closed);
                device.HighlightedInMore.ShouldBeNull();
            });
    }

    [Scenario]
    public void D_201_Going_up_from_the_first_entry_of_More_highlights_the_last()
    {
        var device = new Device();

        "Given More open"
            .x(() => device.OpenMore());

        "When the user goes up"
            .x(() => device.PreviousInMore());

        "Then Expand all is highlighted"
            .x(() => device.HighlightedInMore.ShouldBe(MoreEntry.ExpandAll));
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
