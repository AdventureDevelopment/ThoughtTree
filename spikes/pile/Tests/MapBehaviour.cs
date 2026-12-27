using Contributions.App.Core.Writing;
using Contributions.App.Features.Map;
using Contributions.App.Features.MultiSelect;
using Contributions.App.General;
using Contributions.Domain;
using Shouldly;
using Xunit;

namespace Contributions.Tests;

/// A second way of showing, without rows.
public sealed class MapBehaviour
{
    private const string AroundRome = "Rome, Write a book, Notebook, Lisbon";

    private static readonly ActionId Elsewhere = new("elsewhere");

    private readonly Screen screen = new();

    [Fact]
    public void The_first_tap_selects_the_second_puts_it_in_the_middle_and_Back_returns_with_what_was_selected()
    {
        this.OpenOn("rome");
        this.screen.Map.ShouldBe(AroundRome);
        this.Tap("lisbon");
        (this.screen.Map, this.screen.Selected(), this.screen.Keyboard).ShouldBe((AroundRome, "lisbon", "Left map lisbon"));
        this.Tap("lisbon");
        this.screen.Map.ShouldBe("Lisbon, Ideas, Rome");
        this.Tap("ideas");
        this.screen.Back();
        (this.screen.Map, this.screen.Selected(), this.screen.Keyboard).ShouldBe((AroundRome, "lisbon", "Left map lisbon"));
        this.screen.Back();

        this.screen.Map.ShouldBeNull();
        this.screen.Keyboard.ShouldBe("Left rome");
    }

    [Fact]
    public void Ticking_All_and_the_commands_on_ticked_items_work()
    {
        this.OpenOn("rome");
        this.screen.Choose("select");
        this.screen.Map.ShouldBe("Rome○, Write a book○, Notebook○, Lisbon○");
        this.screen.Happens(new DecorationTapped(PaneId.Left, new("lisbon"), TickCircle.Id, ""));
        this.screen.All();
        this.screen.Ticking.ShouldBe("4 None");
        this.screen.Choose("star");
        this.screen.Done();

        this.screen.Map.ShouldBe("Rome★, Write a book★, Notebook★, Lisbon★");
    }

    [Fact]
    public void A_command_without_ticks_is_about_the_selected_node()
    {
        this.OpenOn("rome");
        this.Tap("lisbon");
        this.screen.Choose("tag");

        this.screen.Map.ShouldBe("Rome, Write a book, Notebook, Lisbon#later");
    }

    [Fact]
    public void A_search_and_a_tag_filter_leave_the_middle_and_what_they_find()
    {
        this.OpenOn("rome");
        this.screen.Search("book");
        this.screen.Map.ShouldBe("Rome~, Write a book, Notebook");
        this.screen.Search("");
        this.Tap("lisbon");
        this.screen.Choose("tag");
        this.screen.Happens(new DecorationTapped(PaneId.Left, new("lisbon"), new("tags"), "later"));
        this.screen.Map.ShouldBe("Rome~, Lisbon#later");
        this.screen.Back();

        this.screen.Map.ShouldBe("Rome, Write a book, Notebook, Lisbon#later");
    }

    [Fact]
    public void The_menu_of_a_node_and_the_keyboard_back_on_it()
    {
        this.OpenOn("rome");
        this.Tap("lisbon");
        this.screen.OpenMenu("lisbon");
        this.screen.Keyboard.ShouldBe("menu");
        this.screen.Back();
        this.screen.Keyboard.ShouldBe("Left map lisbon");
        this.screen.OpenMenu("lisbon");
        this.screen.Menu.Choose("archive");

        this.screen.Map.ShouldBe("Rome, Write a book, Notebook");
        this.screen.Keyboard.ShouldBe("Left map rome");
    }

    [Fact]
    public void Archived_elsewhere_a_node_goes_and_with_the_middle_the_map()
    {
        this.OpenOn("rome");
        this.Tap("lisbon");
        this.screen.Elsewhere(new Archived(Elsewhere, new("lisbon")));
        (this.screen.Map, this.screen.Keyboard).ShouldBe(("Rome, Write a book, Notebook", "Left map rome"));
        this.screen.Elsewhere(new Archived(Elsewhere, new("rome")));

        this.screen.Map.ShouldBeNull();
        this.screen.History.ShouldBeEmpty();
        this.screen.Keyboard.ShouldBe("Left travel");
    }

    [Fact]
    public void The_other_pane_and_back()
    {
        this.OpenOn("rome");
        this.screen.Happens(new RowFocused(PaneId.Right, new("travel")));
        this.screen.Keyboard.ShouldBe("Right travel");
        this.Tap("lisbon");

        this.screen.Keyboard.ShouldBe("Left map lisbon");
        this.screen.RowsOf(PaneId.Right).Count().ShouldBe(8);
    }

    /// The outline would open a line that no field shows, and the keyboard would be nowhere.
    [Fact]
    public void No_new_line_can_be_opened_while_the_outline_does_not_show()
    {
        this.OpenOn("rome");

        this.screen.Offers("add-here").ShouldBeFalse();
    }

    /// Does not fit: nobody owns what a pane shows, so the map stays above the Focus that was asked for and shows only what is inside it.
    [Fact]
    public void Focus_from_the_map_puts_its_heading_above_a_map_that_stays()
    {
        this.OpenOn("rome");
        this.screen.Choose("focus");

        this.screen.Heading.ShouldBe("Rome");
        this.screen.Map.ShouldBe("Rome");
    }

    /// Does not fit either: the Focus is still open underneath, and its view leaves out what is outside.
    [Fact]
    public void A_map_opened_in_a_Focus_shows_only_links_inside_it()
    {
        this.screen.GoTo("travel");
        this.screen.Choose("focus");
        this.OpenOn("rome");

        this.screen.Map.ShouldBe("Rome, Lisbon");
    }

    /// The title of a Focus is above the map, so writing there still works.
    [Fact]
    public void Capture_over_the_map_and_back()
    {
        this.OpenOn("rome");
        this.screen.Does(new App.Features.Capture.OpenCapture());
        this.screen.Type("Milk");
        this.screen.Press(new Escape());

        this.screen.Keyboard.ShouldBe("Left map rome");
    }

    [Fact]
    public void Without_the_outline_the_map_runs()
    {
        var app = new Screen("outline");
        app.Choose("map");
        app.Map.ShouldBe("Ideas, Lisbon");
        app.Happens(new RowFocused(PaneId.Left, new("lisbon")));
        app.Choose("select");
        app.All();
        app.Ticking.ShouldBe("2 None");
        app.Done();
        app.Choose("archive");

        app.Map.ShouldBe("Ideas");
        app.Failures.ShouldBeEmpty();
    }

    private void OpenOn(string item)
    {
        this.screen.GoTo(item);
        this.screen.Choose("map");
    }

    private void Tap(string item) => this.screen.Does(new NodeTapped(PaneId.Left, new(item)));
}
