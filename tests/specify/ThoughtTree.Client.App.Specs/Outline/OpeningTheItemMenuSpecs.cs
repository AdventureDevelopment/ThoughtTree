using LambdaTale;
using ThoughtTree.Client.App.Outline;
using ThoughtTree.Client.App.Specs.Support;

namespace ThoughtTree.Client.App.Specs.Outline;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-041")]
public sealed class OpeningTheItemMenuSpecs
{
    [Scenario]
    public void D_167_The_item_menu_opens_on_the_selected_item()
    {
        var device = new Device();

        "Given 'Ideas' selected"
            .x(() => device.Write("Ideas").SelectItem("Ideas"));

        "When the user opens the item menu"
            .x(() => device.OpenItemMenu());

        "Then the item menu is open"
            .x(() => device.ItemMenu.ShouldBe(ItemMenu.Open));
    }

    [Scenario]
    public void D_167_Without_a_selected_item_the_item_menu_stays_closed()
    {
        Device device = default!;

        "Given a tree with the item 'Welcome' and nothing selected"
            .x(() => device = Device.FirstStart("Welcome"));

        "When the user opens the item menu"
            .x(() => device.OpenItemMenu());

        "Then the item menu is closed"
            .x(() => device.ItemMenu.ShouldBe(ItemMenu.Closed));
    }
}
