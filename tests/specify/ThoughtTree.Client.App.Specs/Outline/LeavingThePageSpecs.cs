using LambdaTale;
using ThoughtTree.Client.App.Outline;
using ThoughtTree.Client.App.Specs.Support;

namespace ThoughtTree.Client.App.Specs.Outline;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-041")]
public sealed class LeavingThePageSpecs
{
    [Scenario]
    public void D_54_Leaving_the_page_while_typing_a_new_title_keeps_it_being_typed()
    {
        var device = new Device();

        "Given the item 'Ideas' and 'Plans' typed on a new line below it"
            .x(() => device.Write("Ideas").AddHere().Type("Plans"));

        "When the page goes to the background"
            .x(() => device.LeavePage());

        "Then 'Plans' is still being typed"
            .x(() =>
            {
                device.Outline.ShouldBe("- Ideas\n- Plans|");
                device.Mode.ShouldBe(ScreenMode.Editing);
            });
    }
}
