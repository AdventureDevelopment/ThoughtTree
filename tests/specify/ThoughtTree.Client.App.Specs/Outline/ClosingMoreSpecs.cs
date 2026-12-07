using LambdaTale;
using ThoughtTree.Client.App.Outline;
using ThoughtTree.Client.App.Specs.Support;

namespace ThoughtTree.Client.App.Specs.Outline;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-041")]
[Trait("ADR", "ADR-064")]
public sealed class ClosingMoreSpecs
{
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
}
