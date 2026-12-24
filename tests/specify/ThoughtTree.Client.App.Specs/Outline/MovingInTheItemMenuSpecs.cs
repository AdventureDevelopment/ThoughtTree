using LambdaTale;
using ThoughtTree.Client.App.Specs.Support;

namespace ThoughtTree.Client.App.Specs.Outline;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-033")]
[Trait("ADR", "ADR-041")]
public sealed class MovingInTheItemMenuSpecs
{
    [Scenario]
    public void D_70_The_next_entry_of_the_item_menu_is_Open_link_after_Focus()
    {
        var device = new Device();

        "Given 'Ideas' with a note that holds a link, and its item menu open"
            .x(() => device.Write("Ideas").Focus("Ideas").TypeInNote("See [the talk](https://example.org/talk)").GoBack().SelectItem("Ideas").OpenItemMenu());

        "When the user moves to the next entry"
            .x(() => device.NextInMenu());

        "Then Open link is highlighted"
            .x(() => device.ItemMenu.ShouldBe("Focus, [Open link], Export, Import"));
    }

    [Scenario]
    public void D_70_Moving_past_the_last_entry_of_the_item_menu_returns_to_the_first()
    {
        var device = new Device();

        "Given 'Ideas' with a note that holds a link, and its item menu open on Import"
            .x(() => device.Write("Ideas").Focus("Ideas").TypeInNote("See [the talk](https://example.org/talk)").GoBack().SelectItem("Ideas").OpenItemMenu().NextInMenu().NextInMenu().NextInMenu());

        "When the user moves to the next entry"
            .x(() => device.NextInMenu());

        "Then Focus is highlighted again"
            .x(() => device.ItemMenu.ShouldBe("[Focus], Open link, Export, Import"));
    }

    [Scenario]
    public void D_70_The_previous_entry_from_Focus_is_the_last_entry()
    {
        var device = new Device();

        "Given 'Ideas' with a note that holds a link, and its item menu open"
            .x(() => device.Write("Ideas").Focus("Ideas").TypeInNote("See [the talk](https://example.org/talk)").GoBack().SelectItem("Ideas").OpenItemMenu());

        "When the user moves to the previous entry"
            .x(() => device.PreviousInMenu());

        "Then Import is highlighted"
            .x(() => device.ItemMenu.ShouldBe("Focus, Open link, Export, [Import]"));
    }
}
