using LambdaTale;
using ThoughtTree.Client.App.Specs.Support;

namespace ThoughtTree.Client.App.Specs.Focus;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-041")]
public sealed class AddingInFocusSpecs
{
    [Scenario]
    public void D_151_Add_here_in_Focus_without_a_selection_adds_at_the_end_of_the_branch()
    {
        var device = new Device();

        "Given Focus on 'Ideas' with 'Draft' inside, and 'Reading' after 'Ideas'"
            .x(() => device.Write("Ideas", "  Draft", "Reading").Focus("Ideas").Done());

        "When the user taps Add here and writes 'Sketch'"
            .x(() => device.AddHere().Type("Sketch").Done());

        "Then 'Sketch' stands after 'Draft' inside 'Ideas'"
            .x(() => device.Branch.ShouldBe("- Draft\n- Sketch"));
    }
}
