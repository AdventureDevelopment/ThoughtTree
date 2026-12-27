using Contributions.App.Features.Focus;
using Contributions.App.Features.SavedViews;
using Contributions.App.General;
using Contributions.Domain;
using Shouldly;
using Xunit;

namespace Contributions.Tests;

/// What is collapsed belongs to the view.
public sealed class CollapsedBehaviour
{
    private readonly Screen screen = new();

    [Fact]
    public void A_saved_view_keeps_for_itself_what_is_collapsed()
    {
        this.screen.TapFold("travel");
        this.screen.Choose("saved-view");
        this.Left("Ideas", "  Write a book", "    First chapter", "  Garden", "Travel", "  Rome", "Notebook");
        this.screen.TapFold("book");
        this.screen.Choose("saved-view");
        this.Left("Ideas", "  Write a book", "    First chapter", "  Garden", "▸Travel", "Notebook");
        this.screen.Choose("saved-view");

        this.Left("Ideas", "  ▸Write a book", "  Garden", "Travel", "  Rome", "Notebook");
    }

    [Fact]
    public void Two_panes_with_the_same_view_share_it_and_with_different_ones_do_not()
    {
        this.screen.TapFold("travel");
        this.screen.RowsOf(PaneId.Right).ShouldContain("▸Travel");
        this.screen.Choose("saved-view");
        this.screen.TapFold("ideas");
        this.screen.RowsOf(PaneId.Right).ShouldContain("Ideas");
        this.screen.Happens(new SavedViewToggled(PaneId.Right));

        this.screen.RowsOf(PaneId.Right).ShouldBe(["▸Ideas", "Travel", "  Rome", "Notebook"]);
    }

    [Fact]
    public void Focus_belongs_to_the_whole_tree()
    {
        this.screen.GoTo("ideas");
        this.screen.Choose("focus");
        this.screen.TapFold("book");
        this.screen.LeaveFocus();

        this.Left("Ideas", "  ▸Write a book", "  Garden", "Travel", "  Rome", "  Lisbon", "Notebook");
    }

    [Fact]
    public void A_search_opens_whatever_has_a_match_and_leaves_nothing_behind()
    {
        this.screen.TapFold("travel");
        this.screen.Search("rom");
        this.Left("~Travel", "  *Rom*e");
        this.screen.TapFold("travel");
        this.Left("~▸Travel".Replace("~▸", "▸~"));
        this.screen.Search("rome");
        this.Left("~Travel", "  *Rome*");
        this.screen.TapFold("travel");
        this.screen.Search("");
        this.Left("Ideas", "  Write a book", "    First chapter", "  Garden", "▸Travel", "Notebook");
        this.screen.Search("rome");

        this.Left("~Travel", "  *Rome*");
        this.screen.CollapsedViews.ShouldBe([""]);
    }

    [Fact]
    public void Writing_in_a_search_leaves_nothing_behind_either()
    {
        this.screen.TapFold("travel");
        this.screen.Search("rome");
        this.screen.OpenTitle("rome");
        this.screen.Type("Rome!");
        this.screen.Finish();
        this.screen.Search("");

        this.Left("Ideas", "  Write a book", "    First chapter", "  Garden", "▸Travel", "Notebook");
    }

    private void Left(params string[] rows) => this.screen.RowsOf(PaneId.Left).ShouldBe(rows);
}
