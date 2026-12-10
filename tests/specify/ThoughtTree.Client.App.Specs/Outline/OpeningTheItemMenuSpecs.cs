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

    [Scenario]
    public void D_202_Opening_the_item_menu_while_editing_a_title_saves_it_and_opens_the_menu_on_its_item()
    {
        var device = new Device();

        "Given 'Ideas' and 'Reading', with 'Ideas' being edited to 'Ideas and plans'"
            .x(() => device.Write("Ideas", "Reading").Edit("Ideas").Type("Ideas and plans"));

        "When the user opens the item menu"
            .x(() => device.OpenItemMenu());

        "Then 'Ideas and plans' is saved and selected, with the item menu open"
            .x(() =>
            {
                device.Outline.ShouldBe("- Ideas and plans\n- Reading");
                device.Selected.ShouldBe("Ideas and plans");
                device.ItemMenu.ShouldBe(ItemMenu.Open);
            });
    }

    [Scenario]
    public void D_202_Opening_the_item_menu_while_writing_a_new_title_saves_the_new_item_and_opens_the_menu_on_it()
    {
        var device = new Device();

        "Given 'Ideas' selected, and a new line added after it with 'Travel' typed"
            .x(() => device.Write("Ideas").SelectItem("Ideas").AddHere().Type("Travel"));

        "When the user opens the item menu"
            .x(() => device.OpenItemMenu());

        "Then 'Travel' is saved and selected, with the item menu open"
            .x(() =>
            {
                device.Outline.ShouldBe("- Ideas\n- Travel");
                device.Selected.ShouldBe("Travel");
                device.ItemMenu.ShouldBe(ItemMenu.Open);
            });
    }

    [Scenario]
    public void D_202_Opening_the_item_menu_puts_the_keyboard_on_the_menu()
    {
        var device = new Device();

        "Given 'Ideas' selected"
            .x(() => device.Write("Ideas").SelectItem("Ideas"));

        "When the user opens the item menu"
            .x(() => device.OpenItemMenu());

        "Then the keyboard is on the item menu of 'Ideas'"
            .x(() =>
            {
                device.Focused.ShouldBe("Ideas");
                device.KeyboardTarget.ShouldBe(KeyboardTarget.ItemMenu);
            });
    }
}
