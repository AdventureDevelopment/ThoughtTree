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

    [Scenario]
    public void D_54_A_new_title_saved_when_the_page_left_stays_when_the_typing_is_cancelled()
    {
        var device = new Device();

        "Given the item 'Ideas' and 'Plans' typed on a new line below it"
            .x(() => device.Write("Ideas").AddHere().Type("Plans"));

        "When the page goes to the background"
            .x(() => device.LeavePage());

        "And the user cancels the typing"
            .x(() => device.Cancel());

        "Then 'Plans' stays as an item"
            .x(() => device.Outline.ShouldBe("- Ideas\n- Plans"));
    }

    [Scenario]
    public void D_54_A_renamed_title_saved_when_the_page_left_stays_when_the_typing_is_cancelled()
    {
        var device = new Device();

        "Given the item 'Ideas' being renamed to 'Ideas and plans'"
            .x(() => device.Write("Ideas").Edit("Ideas").Type("Ideas and plans"));

        "When the page goes to the background"
            .x(() => device.LeavePage());

        "And the user cancels the typing"
            .x(() => device.Cancel());

        "Then the item keeps the name 'Ideas and plans'"
            .x(() => device.Outline.ShouldBe("- Ideas and plans"));
    }

    [Scenario]
    public void D_54_Leaving_the_page_twice_while_typing_a_new_title_makes_one_item()
    {
        var device = new Device();

        "Given the item 'Ideas' and 'Plans' typed on a new line below it, the page left once and ' B' typed"
            .x(() => device.Write("Ideas").AddHere().Type("Plans").LeavePage().Type("Plans B"));

        "When the page goes to the background again"
            .x(() => device.LeavePage());

        "And the user cancels the typing"
            .x(() => device.Cancel());

        "Then there is one item 'Plans B'"
            .x(() => device.Outline.ShouldBe("- Ideas\n- Plans B"));
    }

    [Scenario]
    public void D_94_Cancelling_after_the_page_left_undoes_only_the_typing_since_then()
    {
        var device = new Device();

        "Given the item 'Ideas' renamed to 'Ideas and plans', the page left once, and 'Ideas, plans' typed"
            .x(() => device.Write("Ideas").Edit("Ideas").Type("Ideas and plans").LeavePage().Type("Ideas, plans"));

        "When the user cancels the typing"
            .x(() => device.Cancel());

        "Then the item has the name it had when the page left"
            .x(() => device.Outline.ShouldBe("- Ideas and plans"));
    }

    [Scenario]
    public void D_94_Cancelling_after_the_page_left_keeps_the_moves_made_before()
    {
        var device = new Device();

        "Given the items 'Ideas' and 'Plans', with 'Plans' indented while edited, and the page left once"
            .x(() => device.Write("Ideas", "Plans").Edit("Plans").Indent().LeavePage());

        "When the user cancels the typing"
            .x(() => device.Cancel());

        "Then 'Plans' stays inside 'Ideas'"
            .x(() => device.Outline.ShouldBe("- Ideas\n  - Plans"));
    }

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
