using LambdaTale;
using ThoughtTree.Client.App.Focus;
using ThoughtTree.Client.App.Outline;
using ThoughtTree.Client.App.Specs.Support;

namespace ThoughtTree.Client.App.Specs.Outline;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-041")]
public sealed class ReturningToThePageSpecs
{
    [Scenario]
    public void D_54_Returning_without_the_on_screen_keyboard_ends_typing_the_title()
    {
        var device = new Device();

        "Given the item 'Ideas' being renamed to 'Ideas and plans' and the page in the background"
            .x(() => device.Write("Ideas").Edit("Ideas").Type("Ideas and plans").LeavePage());

        "When the user returns and the on-screen keyboard stays closed"
            .x(() => device.ReturnToPage(KeyboardReturn.Closed));

        "Then the item is named 'Ideas and plans' and nothing is typed any more"
            .x(() =>
            {
                device.Outline.ShouldBe("- Ideas and plans");
                device.Mode.ShouldBe(ScreenMode.Browsing);
            });
    }

    [Scenario]
    public void D_54_Returning_with_a_usable_keyboard_goes_on_typing_the_title()
    {
        var device = new Device();

        "Given the item 'Ideas' being renamed to 'Ideas and plans' and the page in the background"
            .x(() => device.Write("Ideas").Edit("Ideas").Type("Ideas and plans").LeavePage());

        "When the user returns and the keyboard can be used"
            .x(() => device.ReturnToPage(KeyboardReturn.Usable));

        "Then the title is still being typed"
            .x(() => device.Mode.ShouldBe(ScreenMode.Editing));
    }
}
