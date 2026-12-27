using Contributions.App.Core.Writing;
using Contributions.App.Features.Map;
using Contributions.App.General;
using Contributions.App.Parts.History;
using Contributions.Domain;
using Shouldly;
using Xunit;

namespace Contributions.Tests;

/// The pile of pages each pane has: rows, map, the rows of one item. The top one shows.
public sealed class PileBehaviour
{
    private const string AroundRome = "Rome, Write a book, Notebook, Lisbon";

    private static readonly ActionId Elsewhere = new("elsewhere");

    private readonly Screen screen = new();

    [Theory]
    [InlineData(PaneId.Left, PaneId.Right)]
    [InlineData(PaneId.Right, PaneId.Left)]
    public void Focus_from_the_map_and_back_to_the_node_of_before(PaneId pane, PaneId other)
    {
        this.Open("map", "rome", pane);
        this.Tap("lisbon", pane);
        this.screen.Choose("focus", pane);
        (this.screen.HeadingOf(pane), this.screen.MapOf(pane)).ShouldBe(("Lisbon", null));
        this.screen.RowsOf(pane).ShouldBeEmpty();
        this.screen.PileOf(pane).ShouldBe(["map rome", "rows lisbon"]);
        this.screen.PileOf(other).ShouldBeEmpty();
        this.screen.RowsOf(other).Count().ShouldBe(8);
        this.screen.Back();
        (this.screen.HeadingOf(pane), this.screen.MapOf(pane), this.screen.Keyboard).ShouldBe((null, AroundRome, $"{pane} map lisbon"));
        this.screen.Back();

        this.screen.Keyboard.ShouldBe($"{pane} rome");
        this.screen.Failures.ShouldBeEmpty();
    }

    [Theory]
    [InlineData(PaneId.Left)]
    [InlineData(PaneId.Right)]
    public void A_map_from_inside_a_Focus_shows_all_links_and_Back_returns_into_the_Focus(PaneId pane)
    {
        this.Open("focus", "travel", pane);
        this.Open("map", "lisbon", pane);
        this.screen.MapOf(pane).ShouldBe("Lisbon, Ideas, Rome");
        this.screen.HeadingOf(pane).ShouldBeNull();
        this.Tap("ideas", pane);
        this.screen.Back();
        (this.screen.HeadingOf(pane), this.screen.Keyboard).ShouldBe(("Travel", $"{pane} lisbon"));
        this.screen.RowsOf(pane).ShouldBe(["Rome", "Lisbon"]);
        this.screen.Back();

        this.screen.Keyboard.ShouldBe($"{pane} travel");
    }

    [Fact]
    public void Each_page_has_its_own_position_in_the_list()
    {
        this.screen.Scroll(300);
        this.screen.Scroll(70, PaneId.Right);
        this.Open("map", "rome");
        this.screen.ScrolledTo().ShouldBeNull();
        this.screen.Back();
        this.screen.ScrolledTo().ShouldBe(300);
        this.Open("focus", "travel");
        this.screen.ScrolledTo().ShouldBe(0);
        this.screen.Scroll(20);
        this.Open("map", "lisbon");
        this.screen.Back();
        this.screen.ScrolledTo().ShouldBe(20);
        this.screen.Back();

        this.screen.ScrolledTo().ShouldBe(300);
        this.screen.ScrolledTo(PaneId.Right).ShouldBe(70);
    }

    [Fact]
    public void Back_at_the_top_of_the_list_the_position_inside_a_Focus_is_not_kept()
    {
        this.Open("focus", "travel");
        this.screen.Scroll(20);
        this.screen.Back();

        this.screen.ScrolledTo().ShouldBe(0);
    }

    [Fact]
    public void A_search_on_a_page_gives_the_position_back_and_then_the_page_its_own()
    {
        this.screen.Scroll(300);
        this.Open("focus", "ideas");
        this.screen.Scroll(20);
        this.screen.Search("book");
        this.screen.Scroll(5);
        this.screen.Search("");
        this.screen.ScrolledTo().ShouldBe(20);
        this.screen.Back();

        this.screen.ScrolledTo().ShouldBe(300);
    }

    /// It belongs to the page it was begun on.
    [Fact]
    public void A_search_that_ends_while_another_page_lies_over_it_returns_on_its_own_page()
    {
        this.screen.GoTo("notebook");
        this.screen.Scroll(300);
        this.screen.Search("r");
        this.Open("focus", "travel");
        this.screen.GoTo("rome");
        this.screen.Search("");
        this.screen.Selected().ShouldBe("rome");
        this.screen.Back();

        this.screen.Selected().ShouldBe("notebook");
        this.screen.ScrolledTo().ShouldBe(300);
    }

    [Fact]
    public void The_item_of_a_page_below_is_archived_elsewhere_and_Back_skips_it()
    {
        this.screen.Scroll(300);
        this.Open("focus", "garden");
        this.Open("map", "ideas");
        this.Tap("lisbon");
        this.Tap("lisbon");
        this.screen.PileOf().ShouldBe(["rows garden", "map ideas", "map lisbon"]);
        this.screen.Elsewhere(new Archived(Elsewhere, new("garden")));
        this.screen.PileOf().ShouldBe(["map ideas", "map lisbon"]);
        this.screen.Selected().ShouldBe("lisbon");
        this.screen.Back();
        (this.screen.Map, this.screen.Selected()).ShouldBe(("Ideas, Lisbon", "lisbon"));
        this.screen.Back();

        this.screen.Heading.ShouldBeNull();
        (this.screen.Selected(), this.screen.ScrolledTo()).ShouldBe(("ideas", 300));
        this.screen.HistoryEntries.ShouldBeEmpty();
    }

    /// The row of before went while other pages lay over it, so its neighbours are not known any more: what it stood in, otherwise the first row, as under a sheet.
    [Fact]
    public void One_archived_item_can_take_several_pages_from_the_pile_the_top_one_included()
    {
        this.Open("focus", "travel");
        this.Open("map", "rome");
        this.Open("focus", "lisbon");
        this.screen.Elsewhere(new Archived(Elsewhere, new("travel")));

        this.screen.PileOf().ShouldBeEmpty();
        this.screen.HistoryEntries.ShouldBeEmpty();
        this.screen.RowsOf(PaneId.Left).Count().ShouldBe(5);
        this.screen.Keyboard.ShouldBe("Left ideas");
    }

    [Fact]
    public void What_is_written_is_saved_before_a_page_opens_over_it()
    {
        this.screen.GoTo("rome");
        this.screen.Choose("add-here");
        this.screen.Type("Florence");
        this.screen.Happens(new PageWanted(PaneId.Left, MapDisplay.Map, new("rome")));

        this.screen.Lines.Written.ShouldBeNull();
        this.screen.Keyboard.ShouldBe("Left map rome");
        this.screen.Back();
        this.screen.RowsOf(PaneId.Left).ElementAt(6).ShouldBe("  Florence");
        this.screen.Selected()!.ShouldStartWith("new-");
    }

    /// Seen here, decided by nobody: only the title of a page keeps it open. Whoever writes among its rows finds themselves in the whole tree, with their text.
    [Fact]
    public void A_Focus_archived_elsewhere_goes_while_somebody_writes_among_its_rows()
    {
        this.Open("focus", "travel");
        this.screen.GoTo("rome");
        this.screen.Choose("add-here");
        this.screen.Type("Florence");
        this.screen.Elsewhere(new Archived(Elsewhere, new("travel")));

        this.screen.Heading.ShouldBeNull();
        this.screen.RowsOf(PaneId.Left).ShouldBe(["Ideas", "  Write a book", "    First chapter", "  Garden", "Notebook", "[Florence]"]);
        this.screen.Keyboard.ShouldBe("outline Left field");
    }

    /// Two changes to one pile while events wait: the Focus goes because its title is finished, the map comes.
    [Fact]
    public void A_page_that_goes_and_one_that_comes_at_the_same_time_do_not_undo_each_other()
    {
        this.Open("focus", "rome");
        this.screen.Happens(new App.Features.Focus.HeadingTapped(PaneId.Left));
        this.screen.Type("Roma");
        this.screen.Elsewhere(new Archived(Elsewhere, new("rome")));
        this.screen.PileOf().ShouldBe(["rows rome"]);
        this.screen.Happens(new PageWanted(PaneId.Left, MapDisplay.Map, new("lisbon")));

        this.screen.PileOf().ShouldBe(["map lisbon"]);
        this.screen.Tree.Find(new("rome"))!.Title.ShouldBe("Roma");
        this.screen.Log.Written.Count.ShouldBe(1);
    }

    /// Seen here, decided by nobody: words and filters belong to the pane, so they also narrow the page that opens over them.
    [Fact]
    public void A_search_also_narrows_the_page_that_opens_over_it()
    {
        this.screen.Search("rome");
        this.Open("focus", "travel");
        this.screen.RowsOf(PaneId.Left).ShouldBe(["*Rome*"]);
        this.Open("map", "rome");

        this.screen.Map.ShouldBe("Rome");
    }

    /// History keeps names, the pile keeps pages. Within one pane both have the pages in the same order, whatever happens.
    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(4)]
    [InlineData(5)]
    public void Pile_and_History_never_disagree(int seed)
    {
        var random = new Random(seed);
        string[] items = ["ideas", "book", "chapter", "garden", "travel", "rome", "lisbon", "notebook"];
        for (var step = 0; step < 300; step++)
        {
            var (pane, item) = ((PaneId)random.Next(2), new ItemId(items[random.Next(items.Length)]));
            switch (random.Next(12))
            {
                case <= 1 when this.screen.Tree.Shows(item): this.screen.Happens(new PageWanted(pane, Page.Rows, item)); break;
                case <= 3 when this.screen.Tree.Shows(item): this.screen.Happens(new PageWanted(pane, MapDisplay.Map, item)); break;
                case <= 6: this.screen.Back(); break;
                case 7: this.screen.Happens(App.Features.Search.SearchInput.Of(pane, random.Next(2) == 0 ? "" : "o")); break;
                case 8: this.screen.OpenMenu(item.Value); break;
                case 9: this.screen.GoTo(item.Value, pane); break;
                case 10 when this.screen.HeadingOf(PaneId.Left) is not null: this.screen.Happens(new App.Features.Focus.HeadingTapped(PaneId.Left)); break;
                case 11 when step % 60 == 0: this.screen.Elsewhere(new Archived(Elsewhere, item)); break;
            }

            foreach (var one in Enum.GetValues<PaneId>())
            {
                var (pile, inHistory) = this.screen.PagesIn(one);
                inHistory.ShouldBe(pile);
            }

            this.screen.Keyboard.ShouldNotContain(" and ");
        }

        while (this.screen.HistoryEntries.Count > 0)
        {
            var before = this.screen.HistoryEntries.Count;
            this.screen.Back();
            this.screen.HistoryEntries.Count.ShouldBeLessThan(before);
        }

        this.screen.PileOf(PaneId.Left).Concat(this.screen.PileOf(PaneId.Right)).ShouldBeEmpty();
        this.screen.Failures.ShouldBeEmpty();
    }

    /// Why History cannot do without the names. Opened: a Focus on the left, a search on the right, a map on the left.
    [Fact]
    public void Told_only_the_top_page_of_each_pane_History_would_close_things_in_a_wrong_order()
    {
        OpenThing focus = new(new("focus"), PaneId.Left), search = new(new("search"), PaneId.Right), map = new(new("map"), PaneId.Left);
        var entries = HistoryState.Following(HistoryState.Following(HistoryState.Following([], [focus]), [focus, search]), [search, map]);
        entries.ShouldBe([search, map]);

        HistoryState.Following(entries, [focus, search]).ShouldBe([search, focus]);
        HistoryState.Following(HistoryState.Following([focus, search], [focus, search, map]), [focus, search]).ShouldBe([focus, search]);
    }

    private void Open(string command, string item, PaneId pane = PaneId.Left)
    {
        this.screen.GoTo(item, pane);
        this.screen.Choose(command, pane);
    }

    private void Tap(string item, PaneId pane = PaneId.Left) => this.screen.Does(new NodeTapped(pane, new(item)));
}
