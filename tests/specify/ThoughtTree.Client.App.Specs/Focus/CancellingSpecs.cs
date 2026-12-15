using LambdaTale;
using ThoughtTree.Client.App.Focus;
using ThoughtTree.Client.App.Outline;
using ThoughtTree.Client.App.Specs.Support;

namespace ThoughtTree.Client.App.Specs.Focus;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-041")]
public sealed class CancellingSpecs
{

    [Scenario]
    public void D_94_Cancelling_the_title_after_the_page_left_brings_back_the_title_saved_then()
    {
        var device = new Device();

        "Given Focus on 'Ideas' with 'Ideas and plans' typed as its title, the page left once, and 'Ideas, plans' typed"
            .x(() => device.Write("Ideas").Focus("Ideas").StartWritingTitle().WriteTitle("Ideas and plans").LeavePage().WriteTitle("Ideas, plans"));

        "When the user cancels the title"
            .x(() => device.CancelTitle());

        "Then the title reads 'Ideas and plans'"
            .x(() => device.FocusTitle.ShouldBe("Ideas and plans"));
    }
}
