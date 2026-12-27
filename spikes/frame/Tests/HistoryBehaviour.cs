using Contributions.App.General;
using Contributions.App.Parts.History;
using Contributions.Domain;
using Shouldly;
using Xunit;

namespace Contributions.Tests;

public sealed class HistoryBehaviour
{
    private static readonly ActionId Elsewhere = new("elsewhere");

    private readonly Screen screen = new();

    [Fact]
    public void Back_closes_what_was_opened_last_one_after_the_other()
    {
        this.screen.GoTo("ideas");
        this.screen.Choose("focus");
        this.screen.Search("book");
        this.screen.OpenMenu("book");
        this.screen.History.ShouldBe(["focus", "search", "menu"]);

        this.screen.Back();
        this.screen.Overlays.ShouldBeEmpty();
        this.screen.RowsOf(PaneId.Left).ShouldBe(["Write a *book*"]);
        this.screen.Back();
        this.screen.RowsOf(PaneId.Left).Count().ShouldBe(3);
        this.screen.Back();
        this.screen.Heading.ShouldBeNull();
        this.screen.History.ShouldBeEmpty();
    }

    [Fact]
    public void Back_at_the_start_says_so_and_changes_nothing()
    {
        this.screen.Back();
        this.screen.Notice.ShouldBe(Notice.AtTheStart);
        this.screen.Search("rome");

        this.screen.Notice.ShouldBe(Notice.None);
    }

    [Fact]
    public void Back_returns_to_the_item_the_user_was_on()
    {
        this.screen.GoTo("ideas");
        this.screen.Choose("focus");
        this.screen.GoTo("chapter");
        this.screen.Back();

        this.screen.Selected().ShouldBe("ideas");
        this.screen.Keyboard.ShouldBe("Left ideas");
    }

    [Fact]
    public void Closing_it_another_way_returns_there_too()
    {
        this.screen.GoTo("notebook");
        this.screen.Search("rome");
        this.screen.Selected().ShouldNotBe("notebook");
        this.screen.Search("");

        this.screen.Selected().ShouldBe("notebook");
        this.screen.History.ShouldBeEmpty();
    }

    [Fact]
    public void An_entry_goes_from_the_middle()
    {
        this.screen.GoTo("ideas");
        this.screen.Choose("focus");
        this.screen.Search("book");
        this.screen.LeaveFocus();
        this.screen.History.ShouldBe(["search"]);
        this.screen.Back();

        this.screen.RowsOf(PaneId.Left).Count().ShouldBe(8);
        this.screen.History.ShouldBeEmpty();
    }

    [Fact]
    public void A_focus_inside_a_focus_goes_back_to_the_outer_one()
    {
        this.screen.GoTo("ideas");
        this.screen.Choose("focus");
        this.screen.GoTo("book");
        this.screen.Choose("focus");
        this.screen.Heading.ShouldBe("Write a book");
        this.screen.Back();

        this.screen.Heading.ShouldBe("Ideas");
        this.screen.Selected().ShouldBe("book");
    }

    [Fact]
    public void A_focus_whose_item_is_archived_elsewhere_leaves_no_dead_entry()
    {
        this.screen.GoTo("travel");
        this.screen.Choose("focus");
        this.screen.Elsewhere(new Archived(Elsewhere, new("travel")));

        this.screen.Heading.ShouldBeNull();
        this.screen.History.ShouldBeEmpty();
    }

    [Fact]
    public void Two_panes_share_one_history_and_the_user_ends_up_where_it_closed_something()
    {
        this.screen.Happens(new RowFocused(PaneId.Right, new("travel")));
        this.screen.Happens(new App.Features.Search.SearchTyped(PaneId.Right, "rome"));
        this.screen.GoTo("ideas");
        this.screen.Choose("focus");
        this.screen.Back();
        this.screen.Keyboard.ShouldBe("Left ideas");
        this.screen.Back();

        this.screen.Keyboard.ShouldBe("Right travel");
        this.screen.RowsOf(PaneId.Right).Count().ShouldBe(8);
    }

    [Fact]
    public void A_name_nobody_answers_to_costs_one_press_and_blocks_nothing()
    {
        this.screen.Search("rome");
        this.screen.Happens(new NobodyCloses(new("nobody"), PaneId.Left));
        this.screen.Back();
        this.screen.History.ShouldBe(["search"]);
        this.screen.Back();

        this.screen.RowsOf(PaneId.Left).Count().ShouldBe(8);
    }

    /// Found by the spike: D-131 wants a filter closed by Back, but the tag filter changes on the general tap on a chip and has no event of its own that could take the form. Nothing else notices.
    [Fact]
    public void A_filter_that_changes_on_somebody_elses_event_is_missing_in_the_history()
    {
        this.screen.GoTo("rome");
        this.screen.Choose("tag");
        this.screen.Tap("rome", Look.Chip);
        this.screen.RowsOf(PaneId.Left).Count().ShouldBe(2);

        this.screen.History.ShouldBeEmpty();
    }

    [Theory]
    [InlineData("focus", "book")]
    [InlineData("add-here", "new")]
    public void A_command_from_the_menu_starts_from_the_page_as_it_was(string command, string selected)
    {
        this.screen.GoTo("ideas");
        this.screen.OpenMenu("ideas");
        this.screen.Keyboard.ShouldBe("menu");
        this.screen.Menu.Choose(command);

        this.screen.Overlays.ShouldBeEmpty();
        this.screen.Selected()!.ShouldStartWith(selected);
    }

    [Fact]
    public void A_sheet_over_the_page_has_the_keyboard_and_gives_it_back()
    {
        this.screen.GoTo("rome");
        this.screen.Choose("export");
        this.screen.Keyboard.ShouldBe("export");
        this.screen.CloseOverlay("export");
        this.screen.Keyboard.ShouldBe("Left rome");
        this.screen.Choose("export");
        this.screen.Back();

        this.screen.Keyboard.ShouldBe("Left rome");
    }

    private sealed record NobodyCloses(OpenedName Name, PaneId Pane) : IOpened;
}
