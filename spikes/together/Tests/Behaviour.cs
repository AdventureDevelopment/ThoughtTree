using Contributions.App.General;
using Contributions.Domain;
using Contributions.Shell;
using Shouldly;
using Xunit;

namespace Contributions.Tests;

public sealed class Behaviour
{
    private static readonly ActionId Elsewhere = new("elsewhere");

    private readonly Screen screen = new();

    [Fact]
    public void The_whole_tree_shows_every_item() => this.Shows("Ideas", "  Write a book", "    First chapter", "  Garden", "Travel", "  Rome", "  Lisbon", "Notebook");

    [Fact]
    public void Focus_shows_what_is_inside_one_item_and_leaves_again()
    {
        this.screen.GoTo("ideas");
        this.screen.Choose("focus");

        this.screen.Heading.ShouldBe("Ideas");
        this.Shows("Write a book", "  First chapter", "Garden");
        this.screen.RowsOf(PaneId.Right).Count().ShouldBe(8);
        this.screen.LeaveFocus();
        this.screen.RowsOf(PaneId.Left).Count().ShouldBe(8);
    }

    [Fact]
    public void Search_shows_matches_with_their_ancestors_and_highlights_the_word()
    {
        this.screen.Search("book");

        this.Shows("~Ideas", "  Write a *book*", "Note*book*");
    }

    [Fact]
    public void Search_finds_what_is_inside_a_collapsed_item_and_leaves_it_collapsed()
    {
        this.screen.TapFold("travel");
        this.screen.Search("rome");
        this.Shows("~Travel", "  *Rome*");
        this.screen.Search("");

        this.Shows("Ideas", "  Write a book", "    First chapter", "  Garden", "▸Travel", "Notebook");
    }

    [Fact]
    public void Search_in_focus_stays_inside_the_branch()
    {
        this.screen.GoTo("ideas");
        this.screen.Choose("focus");
        this.screen.Search("book");

        this.Shows("Write a *book*");
    }

    [Fact]
    public void A_new_line_opens_directly_below_and_becomes_an_item_there()
    {
        this.screen.GoTo("rome");
        this.screen.Choose("add-here");
        this.screen.Type("Flor");
        this.Shows("Ideas", "  Write a book", "    First chapter", "  Garden", "Travel", "  Rome", "  [Flor]", "  Lisbon", "Notebook");
        this.screen.Type("Florence");
        this.screen.Finish();

        this.Shows("Ideas", "  Write a book", "    First chapter", "  Garden", "Travel", "  Rome", "  Florence", "  Lisbon", "Notebook");
    }

    [Theory]
    [InlineData("travel", false, "Travel", "  []", "  Rome", "  Lisbon", "Notebook")]
    [InlineData("travel", true, "▸Travel", "[]", "Notebook")]
    [InlineData("notebook", false, "Travel", "  Rome", "  Lisbon", "Notebook", "[]")]
    public void Where_a_new_line_opens_follows_the_chosen_row(string item, bool collapsed, params string[] end)
    {
        if (collapsed)
        {
            this.screen.TapFold(item);
        }

        this.screen.GoTo(item);
        this.screen.Choose("add-here");

        this.screen.RowsOf(PaneId.Left).Skip(4).ShouldBe(end);
    }

    [Fact]
    public void With_nothing_chosen_a_new_line_goes_to_the_end_of_an_empty_focus()
    {
        this.screen.GoTo("rome");
        this.screen.Choose("focus");
        this.Shows();
        this.screen.Choose("add-here");
        this.screen.Type("Forum");
        this.screen.Finish();

        this.Shows("Forum");
        this.screen.Tree.Find(this.screen.Log.Written.Single().Item)!.Parent.ShouldBe(new ItemId("rome"));
    }

    [Fact]
    public void A_dropped_or_empty_new_line_leaves_nothing()
    {
        this.screen.GoTo("rome");
        this.screen.Choose("add-here");
        this.screen.Type("Florence");
        this.screen.Drop();
        this.screen.Choose("add-here");
        this.screen.Finish();

        this.screen.RowsOf(PaneId.Left).Count().ShouldBe(8);
        this.screen.Log.Written.ShouldBeEmpty();
        this.screen.Outline.Face(new("rome"), PaneStanding.Active).Standing.ShouldBe(App.Features.Outline.RowStanding.Current);
    }

    [Fact]
    public void Renaming_changes_the_row_in_place()
    {
        this.screen.OpenTitle("rome");
        this.screen.Type("Rome in May");
        this.screen.RowsOf(PaneId.Left).ElementAt(5).ShouldBe("  [Rome in May]");
        this.screen.RowsOf(PaneId.Right).ElementAt(5).ShouldBe("  Rome");
        this.screen.Finish();

        this.screen.RowsOf(PaneId.Right).ElementAt(5).ShouldBe("  Rome in May");
    }

    /// The tree shows an event at once, so the row is there; it is saved with the next write.
    [Fact]
    public void A_new_line_that_cannot_be_saved_shows_and_is_saved_with_the_next_one()
    {
        this.screen.GoTo("rome");
        this.screen.Choose("add-here");
        this.screen.Type("Florence");
        this.screen.Log.Fails = true;
        this.screen.Finish();
        this.screen.RowsOf(PaneId.Left).ElementAt(6).ShouldBe("  Florence");
        this.screen.Log.Written.ShouldBeEmpty();
        this.screen.Unsaved.Count.ShouldBe(1);
        this.screen.Log.Fails = false;
        this.screen.Choose("star");
        this.screen.Choose("tag");

        this.screen.Log.Written.Count.ShouldBe(2);
    }

    /// D-201: the title is saved first.
    [Fact]
    public void Collapsing_while_writing_saves_the_line_and_selects_what_hides_it()
    {
        this.screen.GoTo("rome");
        this.screen.Choose("add-here");
        this.screen.Type("Florence");
        this.screen.TapFold("travel");
        this.Shows("Ideas", "  Write a book", "    First chapter", "  Garden", "▸Travel", "Notebook");
        this.screen.Keyboard.ShouldBe("Left travel");
        this.screen.TapFold("travel");

        this.screen.RowsOf(PaneId.Left).ElementAt(6).ShouldBe("  Florence");
    }

    [Fact]
    public void A_title_being_written_stays_when_its_item_is_archived_elsewhere()
    {
        this.screen.OpenTitle("rome");
        this.screen.Type("Rome in May");
        this.screen.Elsewhere(new Archived(Elsewhere, new("travel")));

        this.Shows("Ideas", "  Write a book", "    First chapter", "  Garden", "Notebook", "[Rome in May]");
    }

    /// Found by the spike: the line ends, the item is there, and the search does not show it.
    [Fact]
    public void A_new_item_that_does_not_match_is_gone_from_a_search_at_once()
    {
        this.screen.Search("rome");
        this.screen.GoTo("rome");
        this.screen.Choose("add-here");
        this.screen.Type("Florence");
        this.Shows("~Travel", "  *Rome*", "  [Florence]");
        this.screen.Finish();

        this.Shows("~Travel", "  *Rome*");
    }

    /// Found by the spike: whether a tick on a row that a view leaves out still counts, nobody has decided.
    [Fact]
    public void Ticked_items_that_a_search_hides_are_archived_too()
    {
        this.screen.Choose("select");
        this.screen.Tap("notebook", Look.EmptyCircle);
        this.screen.Search("rome");
        this.screen.Tap("rome", Look.EmptyCircle);
        this.screen.Choose("archive");

        this.screen.Log.Written.Select(one => one.Item.Value).ShouldBe(["notebook", "rome"], ignoreOrder: true);
    }

    [Fact]
    public void Circles_show_only_while_selecting()
    {
        this.screen.Rows.ShouldNotContain("○");
        this.screen.Choose("select");
        this.screen.Tap("rome", Look.EmptyCircle);
        this.screen.RowsOf(PaneId.Left).Skip(4).ShouldBe(["Travel ○", "  Rome ●", "  Lisbon ○", "Notebook ○"]);
        this.screen.Done();

        this.screen.Rows.ShouldNotContain("○");
        this.screen.Rows.ShouldNotContain("●");
    }

    [Fact]
    public void Only_the_rows_that_look_different_are_told()
    {
        this.TellsRowsWhen(() => this.screen.Choose("select")).ShouldBe(8);
        this.TellsRowsWhen(() => this.screen.Tap("rome", Look.EmptyCircle)).ShouldBe(1);
        this.TellsRowsWhen(() => this.screen.OpenTitle("rome")).ShouldBe(0);
        this.TellsRowsWhen(() => this.screen.Type("R")).ShouldBe(0);
        this.TellsRowsWhen(() => this.screen.Drop()).ShouldBe(0);
        this.TellsRowsWhen(() => this.screen.All()).ShouldBe(7);
        this.TellsRowsWhen(() => this.screen.Done()).ShouldBe(8);
        this.TellsRowsWhen(() => this.screen.Search("rome")).ShouldBe(2);
    }

    [Fact]
    public void A_star_is_told_to_the_row_in_each_pane()
    {
        this.screen.GoTo("rome");
        this.TellsRowsWhen(() => this.screen.Choose("star")).ShouldBe(2);
    }

    /// The circle's name holds the title, so a rename changes a look; the search word moves inside the title.
    [Fact]
    public void A_rename_elsewhere_reaches_the_looks()
    {
        this.screen.Search("rome");
        this.screen.Elsewhere(new Renamed(Elsewhere, new("rome"), "Ancient Rome"));

        this.Shows("~Travel", "  Ancient *Rome*");
    }

    [Fact]
    public void A_star_gives_way_to_the_circle_while_selecting()
    {
        this.screen.GoTo("rome");
        this.screen.Choose("star");
        this.screen.RowsOf(PaneId.Right).ElementAt(5).ShouldBe("  Rome ★");
        this.screen.Choose("select");
        this.screen.RowsOf(PaneId.Left).ElementAt(5).ShouldBe("  Rome ○");
        this.screen.RowsOf(PaneId.Right).ElementAt(5).ShouldBe("  Rome ★");
        this.screen.Done();
        this.screen.Tap("rome", Look.Star);

        this.screen.RowsOf(PaneId.Left).ElementAt(5).ShouldBe("  Rome");
    }

    [Fact]
    public void Of_an_item_and_one_below_it_only_the_upper_one_is_archived()
    {
        this.screen.Choose("select");
        this.screen.Tap("chapter", Look.EmptyCircle);
        this.screen.Tap("ideas", Look.EmptyCircle);
        this.screen.Tap("rome", Look.EmptyCircle);
        this.screen.RowsOf(PaneId.Left).ElementAt(1).ShouldBe("  Write a book ○");
        this.screen.Choose("archive");

        this.screen.Log.Written.Select(one => one.Item.Value).ShouldBe(["ideas", "rome"], ignoreOrder: true);
        this.screen.Offers("archive").ShouldBeFalse();
    }

    [Fact]
    public void A_tick_goes_when_another_device_archives_its_item()
    {
        this.screen.Choose("select");
        this.screen.Tap("rome", Look.EmptyCircle);
        this.screen.Elsewhere(new Archived(Elsewhere, new("travel")));

        this.screen.Offers("archive").ShouldBeFalse();
    }

    [Fact]
    public void While_selecting_a_title_still_opens()
    {
        this.screen.Choose("select");
        this.screen.OpenTitle("rome");

        this.screen.RowsOf(PaneId.Left).ElementAt(5).ShouldBe("  [Rome] ○");
    }

    public static TheoryData<string> Entries => [.. AppEntries.Features.Concat(AppEntries.Parts).Select(entry => entry.Name)];

    [Theory]
    [MemberData(nameof(Entries))]
    public void Without_one_entry_the_rest_still_works(string without)
    {
        if (without == "outline")
        {
            var rest = new Screen(without);
            rest.Search("rome");
            rest.OpenMenu("rome");
            rest.Menu.Choose("archive");
            rest.Tree.Shows(new("rome")).ShouldBeFalse();
            rest.Back();
            rest.Failures.ShouldBeEmpty();
            return;
        }

        if (without is "bar" or "targets")
        {
            new Screen(without).RowsOf(PaneId.Left).Count().ShouldBe(8);
            return;
        }

        var app = new Screen(without);
        app.GoTo("rome");
        app.Choose("add-here");
        app.Type("Florence");
        app.Finish();
        app.RowsOf(PaneId.Left).ElementAt(6).ShouldBe("  Florence");
        app.GoTo("travel");
        app.Choose("focus");
        app.RowsOf(PaneId.Left).Count().ShouldBe(without == "focus" ? 9 : 3);
        app.Search("rome");
        app.Rows.Contains("*Rome*").ShouldBe(without is not "search" and not "decorations");
        app.Search("");
        app.GoTo("lisbon");
        app.Offers("archive").ShouldBe(without != "archive");
        app.Choose("archive");
        app.Rows.Contains("Lisbon").ShouldBe(without == "archive");
        app.Failures.ShouldBeEmpty();
    }

    private int TellsRowsWhen(Action happens)
    {
        this.screen.Told.Clear();
        happens();
        return this.screen.Told.Count;
    }

    private void Shows(params string[] rows)
    {
        this.screen.RowsOf(PaneId.Left).ShouldBe(rows);
        this.screen.Failures.ShouldBeEmpty();
    }
}
