using Contributions.App.General;
using Contributions.Domain;
using Contributions.Shell;
using Shouldly;
using Xunit;

namespace Contributions.Tests;

public sealed class MultiSelectBehaviour
{
    private static readonly ActionId Elsewhere = new("elsewhere");

    private readonly Screen screen = new();

    [Fact]
    public void While_ticking_the_bar_shows_its_place_and_the_commands_for_several_items()
    {
        this.screen.InTheBar.ShouldBe(["add-here", "select", "saved-view", "focus", "archive", "tag", "star", "export", "map"]);
        this.screen.Choose("select");
        this.screen.TheBarIsFilled.ShouldBeTrue();
        this.screen.InTheBar.ShouldBe(["archive", "tag", "star", "export"]);
        this.screen.Done();

        this.screen.TheBarIsFilled.ShouldBeFalse();
        this.screen.InTheBar.Count().ShouldBe(9);
    }

    [Fact]
    public void All_ticks_what_shows_and_nothing_inside_a_collapsed_item_and_then_reads_None()
    {
        this.screen.TapFold("travel");
        this.screen.Choose("select");
        this.screen.Ticking.ShouldBe("0 All");
        this.screen.All();
        this.screen.Ticking.ShouldBe("6 None");
        this.screen.TapFold("travel");
        this.screen.Ticking.ShouldBe("6 All");
        this.screen.RowsOf(PaneId.Left).Skip(4).ShouldBe(["Travel ●", "  Rome ○", "  Lisbon ○", "Notebook ●"]);
        this.screen.All();
        this.screen.All();

        this.screen.Ticking.ShouldBe("0 All");
    }

    [Fact]
    public void All_in_a_search_ticks_the_rows_of_the_search()
    {
        this.screen.Choose("select");
        this.screen.Search("rome");
        this.screen.All();

        this.screen.Ticking.ShouldBe("2 None");
        this.screen.Search("");
        this.screen.Ticking.ShouldBe("2 All");
    }

    [Fact]
    public void A_line_that_is_not_saved_yet_is_not_ticked_by_All()
    {
        this.screen.GoTo("rome");
        this.screen.Choose("add-here");
        this.screen.Choose("select");
        this.screen.All();

        this.screen.Ticking.ShouldBe("8 None");
    }

    [Fact]
    public void An_item_archived_elsewhere_loses_its_tick()
    {
        this.screen.Choose("select");
        this.screen.All();
        this.screen.Elsewhere(new Archived(Elsewhere, new("travel")));

        this.screen.Ticking.ShouldBe("5 None");
    }

    [Fact]
    public void A_command_from_another_feature_takes_all_ticked_items_in_one_action()
    {
        this.screen.Choose("select");
        this.screen.Tap("rome", Look.EmptyCircle);
        this.screen.Tap("garden", Look.EmptyCircle);
        this.screen.Choose("tag");

        this.screen.Log.Written.Select(one => one.Item.Value).ShouldBe(["rome", "garden"], ignoreOrder: true);
        this.screen.Log.Written.Select(one => one.Action).Distinct().Count().ShouldBe(1);
    }

    [Fact]
    public void Without_multi_select_there_are_no_circles_and_the_bar_keeps_its_contents()
    {
        var app = new Screen("multi-select");
        app.GoTo("rome");
        app.InTheBar.ShouldBe(["add-here", "saved-view", "focus", "archive", "tag", "star", "export", "map"]);
        app.Choose("tag");
        app.RowsOf(PaneId.Left).ElementAt(5).ShouldBe("  Rome #later");
        app.Failures.ShouldBeEmpty();
    }
}
