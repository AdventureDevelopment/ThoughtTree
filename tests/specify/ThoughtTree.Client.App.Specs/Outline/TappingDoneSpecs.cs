using LambdaTale;
using ThoughtTree.Client.App.Specs.Support;

namespace ThoughtTree.Client.App.Specs.Outline;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-041")]
public sealed class TappingDoneSpecs
{

    [Scenario]
    public void D_100_A_new_title_saved_when_the_page_left_and_then_erased_stays_as_untitled()
    {
        var device = new Device();

        "Given the item 'Ideas' and 'Plans' typed on a new line below it, the page left once, and the title erased"
            .x(() => device.Write("Ideas").AddHere().Type("Plans").LeavePage().Type(""));

        "When the user taps Done"
            .x(() => device.Done());

        "Then the item stays, untitled"
            .x(() => device.Outline.ShouldBe("- Ideas\n- (untitled)"));
    }
}
