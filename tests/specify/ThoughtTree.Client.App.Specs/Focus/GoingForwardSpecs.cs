using LambdaTale;
using ThoughtTree.Client.App.Outline;
using ThoughtTree.Client.App.Specs.Support;

namespace ThoughtTree.Client.App.Specs.Focus;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-041")]
public sealed class GoingForwardSpecs
{
    [Scenario]
    public void D_94_Going_forward_to_a_Focus_page_while_editing_a_title_saves_the_title()
    {
        var device = new Device();

        "Given Focus on 'Reading' left with back, and 'Ideas' edited to 'Plans'"
            .x(() => device.Write("Reading", "Ideas").Focus("Reading").GoBack().Edit("Ideas").Type("Plans"));

        "When the user goes forward to the page of 'Reading'"
            .x(() => device.GoForwardToThePageOf("Reading"));

        "Then the page of 'Reading' shows"
            .x(() => device.FocusTitle.ShouldBe("Reading"));

        "And the page is browsed, with no line edited"
            .x(() => device.Mode.ShouldBe(ScreenMode.Browsing));

        "And 'Plans' is saved in the outline"
            .x(() => device.Outline.ShouldBe("- Reading\n- Plans"));
    }
}
