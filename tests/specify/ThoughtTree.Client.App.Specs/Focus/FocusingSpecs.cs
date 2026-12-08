using LambdaTale;
using ThoughtTree.Client.App.Focus;
using ThoughtTree.Client.App.Outline;
using ThoughtTree.Client.App.Specs.Support;

namespace ThoughtTree.Client.App.Specs.Focus;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-041")]
[Trait("ADR", "ADR-072")]
public sealed class FocusingSpecs
{
    [Scenario]
    public void D_202_D_151_Focus_shows_the_item_with_its_title_its_note_ready_to_write_and_its_branch()
    {
        var device = new Device();

        "Given 'Ideas' with the item 'Draft' inside, and the item menu open on 'Ideas'"
            .x(() => device.Write("Ideas", "  Draft").SelectItem("Ideas").OpenItemMenu());

        "When the user chooses Focus"
            .x(() => device.ChooseFocusAt(ScrollOffset.Top));

        "Then the page shows 'Ideas' as its title, an empty note being written, and 'Draft' below"
            .x(() =>
            {
                device.FocusTitle.ShouldBe("Ideas");
                device.Note.ShouldBe("");
                device.Writing.ShouldBe(Writing.Note);
                device.Branch.ShouldBe("- Draft");
            });

        "And the item menu is closed and the screen shows the note's toolbar"
            .x(() =>
            {
                device.ItemMenu.ShouldBe(ItemMenu.Closed);
                device.Mode.ShouldBe(ScreenMode.Writing);
            });
    }

    [Scenario]
    public void D_77_Focus_on_an_item_inside_a_focused_item_goes_one_level_deeper()
    {
        var device = new Device();

        "Given Focus on 'Ideas' with 'Draft' and its item 'Sketch' inside"
            .x(() => device.Write("Ideas", "  Draft", "    Sketch").Focus("Ideas"));

        "When the user focuses 'Draft'"
            .x(() => device.Focus("Draft"));

        "Then the page shows 'Draft' with 'Sketch' below"
            .x(() =>
            {
                device.FocusTitle.ShouldBe("Draft");
                device.Branch.ShouldBe("- Sketch");
            });
    }
}
