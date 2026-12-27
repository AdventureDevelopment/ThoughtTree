using Contributions.App.General;
using Contributions.Domain;
using Shouldly;
using Xunit;

namespace Contributions.Tests;

public sealed class DraggingBehaviour
{
    private static readonly ActionId Elsewhere = new("elsewhere");

    private readonly Screen screen = new();

    [Theory]
    [InlineData("rome", RowHalf.Upper, "Travel", "  Notebook", "  Rome", "  Lisbon")]
    [InlineData("rome", RowHalf.Lower, "Travel", "  Rome", "  Notebook", "  Lisbon")]
    [InlineData("travel", RowHalf.Lower, "Travel", "  Notebook", "  Rome", "  Lisbon")]
    [InlineData("travel", RowHalf.Upper, "Notebook", "Travel", "  Rome", "  Lisbon")]
    public void An_item_lands_where_it_is_dropped(string over, RowHalf half, params string[] end)
    {
        this.screen.Lift("notebook");
        this.screen.AtTheFinger.ShouldBe("Notebook");
        this.screen.Drop("notebook", over, half);

        this.screen.RowsOf(PaneId.Left).Skip(4).ShouldBe(end);
        this.screen.AtTheFinger.ShouldBeNull();
    }

    [Fact]
    public void A_ticked_item_takes_all_ticked_ones_along_in_their_order_and_in_one_action()
    {
        this.Tick("rome", "garden", "notebook");
        this.screen.Lift("rome");
        this.screen.AtTheFinger.ShouldBe("3 items");
        this.screen.Drop("rome", "ideas", RowHalf.Upper);

        this.screen.RowsOf(PaneId.Right).ShouldBe(["Garden", "Rome", "Notebook", "Ideas", "  Write a book", "    First chapter", "Travel", "  Lisbon"]);
        this.screen.Log.Written.Select(one => one.Action).Distinct().Count().ShouldBe(1);
        this.screen.Ticking.ShouldBe("3 All");
    }

    [Fact]
    public void An_item_that_is_not_ticked_goes_alone()
    {
        this.Tick("rome", "garden");
        this.screen.Lift("notebook");
        this.screen.AtTheFinger.ShouldBe("Notebook");
        this.screen.Drop("notebook", "ideas", RowHalf.Upper);

        this.screen.Log.Written.Select(one => one.Item.Value).ShouldBe(["notebook"]);
    }

    [Fact]
    public void Dropped_after_one_that_moves_too_they_land_before_the_next_that_stays()
    {
        this.Tick("ideas", "notebook");
        this.screen.TapFold("ideas");
        this.screen.Drop("notebook", "ideas", RowHalf.Lower);

        this.screen.RowsOf(PaneId.Right).ShouldBe(["▸Ideas", "Notebook", "Travel", "  Rome", "  Lisbon"]);
    }

    [Fact]
    public void Of_an_item_and_one_below_it_the_lower_one_stays_inside()
    {
        this.Tick("ideas", "chapter");
        this.screen.Drop("ideas", "notebook", RowHalf.Lower);

        this.screen.Log.Written.Select(one => one.Item.Value).ShouldBe(["ideas"]);
    }

    [Theory]
    [InlineData("ideas", "chapter", RowHalf.Lower)]
    [InlineData("ideas", "ideas", RowHalf.Lower)]
    [InlineData("rome", "rome", RowHalf.Upper)]
    [InlineData("rome", "rome", RowHalf.Lower)]
    [InlineData("rome", null, RowHalf.Lower)]
    public void Into_itself_onto_itself_or_onto_nothing_nothing_moves(string item, string? over, RowHalf half)
    {
        this.screen.Lift(item);
        this.screen.Drop(item, over, half);

        this.screen.Log.Written.ShouldBeEmpty();
        this.screen.AtTheFinger.ShouldBeNull();
        this.screen.Failures.ShouldBeEmpty();
    }

    [Fact]
    public void An_item_archived_elsewhere_while_it_is_dragged_does_not_move()
    {
        this.screen.Lift("rome");
        this.screen.Elsewhere(new Archived(Elsewhere, new("rome")));
        this.screen.Drop("rome", "ideas", RowHalf.Upper);

        this.screen.Tree.Find(new("rome"))!.Parent.ShouldBe(new ItemId("travel"));
    }

    /// Bar, menu and dragging ask the same spot.
    [Fact]
    public void The_menu_of_a_ticked_item_is_about_all_ticked_ones_and_of_another_one_about_itself()
    {
        this.Tick("rome", "garden");
        this.screen.OpenMenu("rome");
        this.screen.Menu.Count.ShouldBe(2);
        this.screen.Menu.Lines.Select(line => line.Name).ShouldBe(["archive", "tag", "star", "export"]);
        this.screen.OpenMenu("notebook");
        this.screen.Menu.Count.ShouldBe(1);
        this.screen.Menu.Choose("archive");

        this.screen.Log.Written.Select(one => one.Item.Value).ShouldBe(["notebook"]);
    }

    private void Tick(params string[] items)
    {
        this.screen.Choose("select");
        foreach (var item in items)
        {
            this.screen.Tap(item, Look.EmptyCircle);
        }
    }
}
