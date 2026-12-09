using LambdaTale;
using ThoughtTree.Client.App.Specs.Support;

namespace ThoughtTree.Client.App.Specs.Outline;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-041")]
[Trait("ADR", "ADR-064")]
public sealed class RenamingSpecs
{

    [Scenario]
    public void D_94_Leaving_the_title_saves_the_new_title()
    {
        var device = new Device();

        "Given the item 'Ideas' being edited"
            .x(() => device.Write("Ideas").Edit("Ideas"));

        "When the user types 'Thoughts' and is done"
            .x(() => device.Type("Thoughts").Done());

        "Then the item is called 'Thoughts' and stays selected"
            .x(() =>
            {
                device.Outline.ShouldBe("- Thoughts\n- Inbox");
                device.Selected.ShouldBe("Thoughts");
            });
    }

    [Scenario]
    public void D_94_Escape_cancels_the_edit_and_brings_back_the_previous_title()
    {
        var device = new Device();

        "Given the item 'Ideas' being edited"
            .x(() => device.Write("Ideas").Edit("Ideas"));

        "When the user types 'Thoughts' and presses Escape"
            .x(() => device.Type("Thoughts").Cancel());

        "Then the item is still called 'Ideas'"
            .x(() => device.Outline.ShouldBe("- Ideas\n- Inbox"));
    }

    [Scenario]
    public void D_100_An_item_whose_title_is_erased_stays_as_untitled()
    {
        var device = new Device();

        "Given 'Ideas' with the child 'Draft', and 'Ideas' being edited"
            .x(() => device.Write("Ideas", "  Draft").Edit("Ideas"));

        "When the user erases the title and is done"
            .x(() => device.Type("").Done());

        "Then the item stays with its child, untitled"
            .x(() => device.Outline.ShouldBe("- (untitled)\n  - Draft\n- Inbox"));
    }
}
