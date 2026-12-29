using LambdaTale;
using ThoughtTree.Client.App.Outline;
using ThoughtTree.Client.App.Specs.Support;
using ThoughtTree.Testing.Outline;

namespace ThoughtTree.Client.App.Specs.Outline;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-041")]
public sealed class OpeningTheItemMenuSpecs
{
    [Scenario]
    public void D_167_The_item_menu_opens_on_the_selected_item()
    {
        var device = Device.WithoutFeatures();

        "Given 'Ideas' selected"
            .x(() => device.Write("Ideas").SelectItem("Ideas"));

        "When the user opens the item menu"
            .x(() => device.OpenItemMenu());

        "Then the item menu is open"
            .x(() => device.ItemMenuIsOpenOn.ShouldBe("Ideas"));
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
            .x(() => device.ItemMenu.ShouldBe("closed"));
    }

    [Scenario]
    public void D_202_Opening_the_item_menu_while_editing_a_title_saves_it_and_opens_the_menu_on_its_item()
    {
        var device = Device.WithoutFeatures();

        "Given 'Ideas' and 'Reading', with 'Ideas' being edited to 'Ideas and plans'"
            .x(() => device.Write("Ideas", "Reading").Edit("Ideas").Type("Ideas and plans"));

        "When the user opens the item menu"
            .x(() => device.OpenItemMenu());

        "Then 'Ideas and plans' is saved and selected, with the item menu open"
            .x(() =>
            {
                device.Outline.ShouldBe("- Ideas and plans\n- Reading");
                device.ItemMenuIsOpenOn.ShouldBe("Ideas and plans");
            });
    }

    [Scenario]
    public void D_202_Opening_the_item_menu_while_writing_a_new_title_saves_the_new_item_and_opens_the_menu_on_it()
    {
        var device = Device.WithoutFeatures();

        "Given 'Ideas' selected, and a new line added after it with 'Travel' typed"
            .x(() => device.Write("Ideas").SelectItem("Ideas").AddHere().Type("Travel"));

        "When the user opens the item menu"
            .x(() => device.OpenItemMenu());

        "Then 'Travel' is saved and selected, with the item menu open"
            .x(() =>
            {
                device.Outline.ShouldBe("- Ideas\n- Travel");
                device.ItemMenuIsOpenOn.ShouldBe("Travel");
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

    [Scenario]
    public void D_70_The_item_menu_offers_Open_link_after_Focus_when_the_note_holds_a_link()
    {
        var device = Device.WithAnOfferedEntry();

        "Given 'Ideas' selected, with the note 'Slides: [the talk](https://example.org/talk)'"
            .x(() => device.Write("Ideas").Focus("Ideas").TypeInNote("Slides: [the talk](https://example.org/talk)").GoBack().SelectItem("Ideas"));

        "When the user opens the item menu"
            .x(() => device.OpenItemMenu());

        "Then the item menu offers Open link right after Focus"
            .x(() => device.MenuEntries.Take(2).ShouldBe(["Focus", "Open link"]));
    }

    [Scenario]
    public void D_70_Open_link_opens_the_first_link_of_the_note()
    {
        var device = new Device();

        "Given 'Ideas' selected, with a note that links to two web pages"
            .x(() => device.Write("Ideas").Focus("Ideas")
                .TypeInNote("Plain words first.\n\nSee [the talk](https://example.org/talk) and [the book](https://example.org/book).").GoBack().SelectItem("Ideas"));

        "When the user opens the item menu"
            .x(() => device.OpenItemMenu());

        "Then Open link opens the first link of the note"
            .x(() => device.LinkToOpen.ShouldBe("https://example.org/talk"));
    }

    [Scenario]
    public void D_70_A_note_with_a_link_only_in_a_picture_offers_no_Open_link()
    {
        var device = Device.WithoutFeatures();

        "Given 'Ideas' selected, with the note 'Look: ![a chart](https://example.org/chart.png)'"
            .x(() => device.Write("Ideas").Focus("Ideas").TypeInNote("Look: ![a chart](https://example.org/chart.png)").GoBack().SelectItem("Ideas"));

        "When the user opens the item menu"
            .x(() => device.OpenItemMenu());

        "Then the item menu offers no Open link"
            .x(() => device.MenuEntries.ShouldNotContain("Open link"));
    }

    [Scenario]
    public void D_204_No_second_import_is_offered_while_one_is_being_added()
    {
        var device = Device.WithAnOfferedEntry();
        IReadOnlyList<string> before = [];
        IReadOnlyList<string> offered = [];

        "Given a file being added to 'Ideas' on a slow device"
            .x(async () =>
            {
                before = device.Write("Ideas").SelectItem("Ideas").OpenItemMenu().MenuEntries;
                await device.CloseItemMenu().ChooseFileAsync("Ideas", "many.opml", OpmlText.Wide("Many", 250));
                device.StartASlowImport();
            });

        "When the user opens the item menu"
            .x(() => offered = device.OpenItemMenu().MenuEntries);

        "Then Import is not in it"
            .x(() => before.Except(offered).ShouldBe(["Import"]));
    }

    [Scenario]
    public void D_202_In_Focus_the_item_menu_of_an_item_offers_the_same_entries()
    {
        var device = Device.WithAnOfferedEntry();
        IReadOnlyList<string> inTheOutline = [];

        "Given Focus on 'Ideas' with 'Draft' inside it and 'Draft' selected"
            .x(() =>
            {
                inTheOutline = device.Write("Ideas", "  Draft").SelectItem("Draft").OpenItemMenu().MenuEntries;
                device.CloseItemMenu().Focus("Ideas").SelectItem("Draft");
            });

        "When the user opens the item menu"
            .x(() => device.OpenItemMenu());

        "Then the item menu offers the same entries as in the outline"
            .x(() => device.MenuEntries.ShouldBe(inTheOutline));
    }
}
