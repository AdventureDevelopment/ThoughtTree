using LambdaTale;
using ThoughtTree.Client.App.Outline;
using ThoughtTree.Client.App.Specs.Support;

namespace ThoughtTree.Client.App.Specs.Outline;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-041")]
[Trait("ADR", "ADR-064")]
public sealed class MovingInMoreSpecs
{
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
}
