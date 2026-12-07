using LambdaTale;
using ThoughtTree.Client.App.Specs.Support;

namespace ThoughtTree.Client.App.Specs.Focus;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-033")]
[Trait("ADR", "ADR-041")]
public sealed class MovingInFocusSpecs
{
    [Scenario]
    public void D_151_The_arrow_keys_stay_inside_the_focused_branch()
    {
        var device = new Device();

        "Given Focus on 'Ideas' with 'Draft' inside, 'Reading' after 'Ideas', and 'Draft' selected"
            .x(() => device.Write("Ideas", "  Draft", "Reading").Focus("Ideas").SelectItem("Draft"));

        "When the user presses the up, left and down arrow keys"
            .x(() => device.Up().Left().Down());

        "Then 'Draft' is still selected"
            .x(() => device.Selected.ShouldBe("Draft"));
    }
}
