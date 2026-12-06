using LambdaTale;
using ThoughtTree.Client.App.Outline;
using ThoughtTree.Client.App.Specs.Support;

namespace ThoughtTree.Client.App.Specs.Outline;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-041")]
[Trait("ADR", "ADR-064")]
public sealed class ChoosingInMoreSpecs
{
    [Scenario]
    public void D_201_Choosing_an_entry_of_More_closes_More()
    {
        var device = new Device();

        "Given 'Ideas' with the child 'Draft'"
            .x(() => device.Write("Ideas", "  Draft"));

        "When the user chooses Collapse all in More"
            .x(() => device.CollapseAll());

        "Then More is closed"
            .x(() => device.More.ShouldBe(MoreMenu.Closed));
    }
}
