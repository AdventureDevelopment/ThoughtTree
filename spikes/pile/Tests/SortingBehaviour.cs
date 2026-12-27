using Contributions.App.Core.Writing;
using Contributions.App.Features.Capture;
using Contributions.App.Features.Focus;
using Contributions.App.Features.MultiSelect;
using Contributions.App.General;
using Contributions.Domain;
using Shouldly;
using Xunit;

namespace Contributions.Tests;

/// Multi-select only says that sorting is on (D-88); line, outline and Capture each know what that means for them.
public sealed class SortingBehaviour
{
    private readonly Screen screen = new();

    [Fact]
    public void Beginning_to_sort_saves_the_open_title_once_and_ends_it()
    {
        this.screen.OpenTitle("rome");
        this.screen.Type("Roma");
        this.screen.Choose("select");

        this.screen.Lines.Written.ShouldBeNull();
        this.screen.RowsOf(PaneId.Left).ElementAt(5).ShouldBe("  Roma ○");
        this.screen.Log.Written.Count.ShouldBe(1);
    }

    [Fact]
    public void Beginning_to_sort_makes_an_item_of_a_new_line_and_of_an_empty_one_nothing()
    {
        this.screen.GoTo("rome");
        this.screen.Choose("add-here");
        this.screen.Type("Florence");
        this.screen.Choose("select");
        this.screen.RowsOf(PaneId.Left).ElementAt(6).ShouldBe("  Florence ○");
        this.screen.Log.Written.Count.ShouldBe(1);
        this.screen.Done();
        this.screen.Choose("add-here");
        this.screen.Choose("select");

        this.screen.RowsOf(PaneId.Left).Count().ShouldBe(9);
        this.screen.Failures.ShouldBeEmpty();
    }

    [Fact]
    public void From_the_menu_of_the_row_written_in_too()
    {
        this.screen.OpenTitle("rome");
        this.screen.Type("Roma");
        this.screen.OpenMenu("rome");
        this.screen.Menu.Choose("select");

        this.screen.Lines.Written.ShouldBeNull();
        this.screen.RowsOf(PaneId.Left).ElementAt(5).ShouldBe("  Roma ○");
        this.screen.Keyboard.ShouldBe("Left rome");
    }

    [Fact]
    public void A_tap_on_the_title_ticks_an_item_without_children_and_a_second_one_unticks_it()
    {
        this.screen.Choose("select");
        this.screen.OpenTitle("rome");
        this.screen.RowsOf(PaneId.Left).ElementAt(5).ShouldBe("  Rome ●");
        this.screen.OpenTitle("rome");

        this.screen.RowsOf(PaneId.Left).ElementAt(5).ShouldBe("  Rome ○");
        this.screen.Lines.Written.ShouldBeNull();
    }

    [Fact]
    public void A_tap_on_the_title_expands_or_collapses_an_item_with_children_and_its_circle_ticks_it()
    {
        this.screen.Choose("select");
        this.screen.OpenTitle("travel");
        this.screen.RowsOf(PaneId.Left).Skip(4).ShouldBe(["▸Travel ○", "Notebook ○"]);
        this.screen.Tap("travel", Look.EmptyCircle);
        this.screen.OpenTitle("travel");

        this.screen.RowsOf(PaneId.Left).Skip(4).ShouldBe(["Travel ●", "  Rome ○", "  Lisbon ○", "Notebook ○"]);
    }

    /// Seen here, decided by nobody: "without children" is taken as the row shows it.
    [Fact]
    public void In_a_search_that_hides_the_children_a_tap_ticks()
    {
        this.screen.Search("travel");
        this.screen.Choose("select");
        this.screen.OpenTitle("travel");

        this.screen.RowsOf(PaneId.Left).ShouldBe(["*Travel* ●"]);
    }

    [Fact]
    public void Nothing_opens_a_line_while_sorting_and_everything_does_afterwards()
    {
        this.Focus("travel");
        this.screen.Choose("select");
        this.screen.HasCaptureButton.ShouldBeFalse();
        this.screen.Does(new OpenCapture());
        this.screen.Capture.ShouldBeNull();
        this.screen.Happens(new HeadingTapped(PaneId.Left));
        this.screen.Heading.ShouldBe("Travel");
        this.screen.Done();
        this.screen.HasCaptureButton.ShouldBeTrue();
        this.screen.Happens(new HeadingTapped(PaneId.Left));
        this.screen.Heading.ShouldBe("[Travel]");
    }

    /// The line and Capture are there once, so sorting on the left ends the writing on the right. Decided by nobody.
    [Fact]
    public void Sorting_in_one_pane_ends_the_writing_in_the_other_and_a_title_there_only_gets_selected()
    {
        this.screen.OpenTitle("lisbon", PaneId.Right);
        this.screen.Happens(new TickingBegan(PaneId.Left));
        this.screen.Lines.Written.ShouldBeNull();
        this.screen.GoTo("garden", PaneId.Right);
        this.screen.OpenTitle("garden", PaneId.Right);

        this.screen.Lines.Written.ShouldBeNull();
        this.screen.RowsOf(PaneId.Right).ElementAt(3).ShouldBe("  Garden");
        this.screen.RowsOf(PaneId.Left).ElementAt(3).ShouldBe("  Garden ○");
        this.screen.Keyboard.ShouldBe("Right garden");
    }

    [Fact]
    public void Dragging_and_the_commands_go_on()
    {
        this.screen.Choose("select");
        this.screen.OpenTitle("rome");
        this.screen.OpenTitle("garden");
        this.screen.Drop("rome", "notebook", RowHalf.Lower);
        this.screen.RowsOf(PaneId.Right).ShouldBe(["Ideas", "  Write a book", "    First chapter", "Travel", "  Lisbon", "Notebook", "Garden", "Rome"]);
        this.screen.Choose("archive");

        this.screen.Ticking.ShouldBe("0 All");
    }

    /// The sorting goes on on the page that opens; the ticks are those of the pane. Decided by nobody.
    [Fact]
    public void A_page_that_opens_while_sorting_shows_circles_too()
    {
        this.screen.Choose("select");
        this.screen.OpenTitle("notebook");
        this.screen.Happens(new PageWanted(PaneId.Left, Page.Rows, new("travel")));

        this.screen.RowsOf(PaneId.Left).ShouldBe(["Rome ○", "Lisbon ○"]);
        this.screen.Ticking.ShouldBe("1 All");
    }

    [Fact]
    public void Without_multi_select_sorting_is_never_on()
    {
        var app = new Screen("multi-select");
        app.HasCaptureButton.ShouldBeTrue();
        app.OpenTitle("travel");

        app.RowsOf(PaneId.Left).ElementAt(4).ShouldBe("[Travel]");
    }

    private void Focus(string item)
    {
        this.screen.GoTo(item);
        this.screen.Choose("focus");
    }
}
