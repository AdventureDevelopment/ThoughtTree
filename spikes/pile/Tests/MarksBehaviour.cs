using Contributions.App.Core.Writing;
using Contributions.App.Features.Capture;
using Contributions.App.Features.Focus;
using Contributions.App.General;
using Contributions.Domain;
using Shouldly;
using Xunit;

namespace Contributions.Tests;

/// The fourth contribution: what a mark in a title means.
public sealed class MarksBehaviour
{
    private readonly Screen screen = new();

    [Theory]
    [InlineData("Paper ## beats screens", "Paper", "beats screens")]
    [InlineData("Paper##beats screens", "Paper", "beats screens")]
    [InlineData(@"Paper \## beats screens", @"Paper \## beats screens", "")]
    [InlineData(@"Paper \## slow ## and warm", @"Paper \## slow", "and warm")]
    [InlineData("Paper ##", "Paper", "")]
    public void What_stands_after_the_note_mark_goes_to_the_note(string typed, string title, string note)
    {
        var item = this.Write(typed);

        (item.Title, item.Note).ShouldBe((title, note));
    }

    [Fact]
    public void An_item_that_has_a_note_gets_the_text_at_its_end()
    {
        this.Write("Paper ## beats screens");
        this.screen.OpenTitle(this.screen.Log.Written[0].Item.Value);
        this.screen.Type("Paper ## for drafts");
        this.screen.Finish();

        this.screen.Tree.Find(this.screen.Log.Written[0].Item)!.Note.ShouldBe("beats screens\nfor drafts");
        this.screen.Log.Written.OfType<Renamed>().ShouldBeEmpty();
    }

    [Fact]
    public void A_template_sets_the_title_and_brings_a_child()
    {
        this.screen.GoTo("rome");
        this.screen.Choose("add-here");
        this.screen.Type("::");
        this.screen.Suggestions.ShouldBe(["trip", "person"]);
        this.screen.Type("::t");
        this.screen.TakeSuggestion("trip");
        this.screen.Suggestions.ShouldBeEmpty();
        this.screen.Type(this.screen.Lines.Written!.Line.Text + "Siena ## in May");
        this.screen.Finish();

        this.screen.RowsOf(PaneId.Left).Skip(5).Take(3).ShouldBe(["  Rome", "  Trip to Siena", "    What stayed with me"]);
        this.screen.Tree.Find(this.screen.Log.Written[0].Item)!.Note.ShouldBe("in May");
        this.screen.Log.Written.Select(one => one.Action).Distinct().Count().ShouldBe(1);
    }

    [Theory]
    [InlineData("::nothing Siena")]
    [InlineData(@"\::trip Siena")]
    [InlineData("Siena ::trip")]
    public void An_unknown_template_or_one_not_at_the_start_stays_text(string typed) => this.Write(typed).Title.ShouldBe(typed);

    [Fact]
    public void In_Capture_they_mean_the_same()
    {
        this.screen.Does(new OpenCapture());
        this.screen.Type("::trip Siena ## in May");
        this.screen.Press(new Enter());

        this.screen.Capture.ShouldBe(["Trip to Siena", "[]"]);
        this.screen.RowsOf(PaneId.Left).Skip(7).ShouldBe(["Notebook", "  Trip to Siena", "    What stayed with me"]);
    }

    [Fact]
    public void In_the_title_of_a_Focus_note_and_tag_mean_the_same_and_a_template_nothing()
    {
        this.screen.GoTo("rome");
        this.screen.Choose("focus");
        this.screen.Happens(new HeadingTapped(PaneId.Left));
        this.screen.Type("::t");
        this.screen.Suggestions.ShouldBeEmpty();
        this.screen.Type("::trip Rome ## in May @@later");
        this.screen.Press(new Enter());

        this.screen.Heading.ShouldBe("::trip Rome");
        this.screen.RowsOf(PaneId.Left).ShouldBeEmpty();
        this.screen.Tree.Find(new("rome"))!.ShouldSatisfyAllConditions(item => item.Note.ShouldBe("in May"), item => item.Tags.ShouldBe(["later"]));
    }

    /// D-108.
    [Fact]
    public void A_template_works_in_a_new_line_only()
    {
        this.screen.OpenTitle("rome");
        this.screen.Type("::");
        this.screen.Suggestions.ShouldBeEmpty();
        this.screen.Type("::trip Rome");
        this.screen.Finish();

        this.screen.Tree.Find(new("rome"))!.Title.ShouldBe("::trip Rome");
        this.screen.RowsOf(PaneId.Left).Count().ShouldBe(8);
    }

    /// D-94: saved as typed; only finishing makes something of it, and all of that is one action.
    [Fact]
    public void In_the_background_the_marks_stay_in_the_title_and_take_effect_when_it_is_finished()
    {
        this.screen.GoTo("rome");
        this.screen.Choose("add-here");
        this.screen.Type("::trip Siena ## in M");
        this.screen.GoToTheBackground();
        var item = this.screen.Log.Written.ShouldHaveSingleItem().Item;
        this.screen.Tree.Find(item)!.ShouldSatisfyAllConditions(one => one.Title.ShouldBe("::trip Siena ## in M"), one => one.Note.ShouldBeEmpty());
        this.screen.Lines.Written!.Line.Text.ShouldBe("::trip Siena ## in M");
        this.screen.Type("::trip Siena ## in May @@later");
        this.screen.Finish();

        this.screen.Tree.Find(item)!.ShouldSatisfyAllConditions(one => one.Title.ShouldBe("Trip to Siena"), one => one.Note.ShouldBe("in May"), one => one.Tags.ShouldBe(["later"]));
        this.screen.RowsOf(PaneId.Left).ElementAt(7).ShouldBe("    What stayed with me");
        this.screen.Log.Written.Skip(1).Select(one => one.Action).Distinct().Count().ShouldBe(1);
    }

    [Fact]
    public void Finished_without_another_letter_after_the_background_they_take_effect_too()
    {
        this.screen.OpenTitle("rome");
        this.screen.Type("Roma @@later");
        this.screen.GoToTheBackground();
        this.screen.GoToTheBackground();
        this.screen.Log.Written.Count.ShouldBe(1);
        this.screen.Press(new Leave());

        this.screen.Tree.Find(new("rome"))!.ShouldSatisfyAllConditions(one => one.Title.ShouldBe("Roma"), one => one.Tags.ShouldBe(["later"]));
    }

    /// D-94: Escape undoes only what changed since the page was hidden, so the mark is then text in the title.
    [Fact]
    public void Escape_after_the_background_leaves_the_title_as_it_was_typed_then()
    {
        this.screen.OpenTitle("rome");
        this.screen.Type("Roma @@la");
        this.screen.GoToTheBackground();
        this.screen.Type("Roma @@later and more");
        this.screen.Press(new Escape());

        this.screen.Tree.Find(new("rome"))!.ShouldSatisfyAllConditions(one => one.Title.ShouldBe("Roma @@la"), one => one.Tags.ShouldBeEmpty());
    }

    /// A mark that is text stays text as long as nobody changes the title.
    [Fact]
    public void Opened_and_left_unchanged_a_title_with_a_mark_in_it_stays()
    {
        this.screen.Elsewhere(new Renamed(new("elsewhere"), new("rome"), "Rome ## the city"));
        this.screen.OpenTitle("rome");
        this.screen.GoToTheBackground();
        this.screen.OpenMenu("rome");
        this.screen.CloseOverlay("menu");
        this.screen.Press(new Leave());

        this.screen.Log.Written.ShouldBeEmpty();
        this.screen.Tree.Find(new("rome"))!.Title.ShouldBe("Rome ## the city");
    }

    /// The space before the next word is not lost.
    [Fact]
    public void In_the_background_the_text_in_the_field_stays_as_it_is()
    {
        this.screen.OpenTitle("rome");
        this.screen.Type("Rome in ");
        this.screen.GoToTheBackground();

        this.screen.Lines.Written!.Line.Text.ShouldBe("Rome in ");
        this.screen.Tree.Find(new("rome"))!.Title.ShouldBe("Rome in");
    }

    [Fact]
    public void Menu_and_Capture_over_the_line_are_no_finishing_either()
    {
        this.screen.OpenTitle("rome");
        this.screen.Type("Roma @@la");
        this.screen.OpenMenu("rome");
        this.screen.CloseOverlay("menu");
        this.screen.Does(new OpenCapture());
        this.screen.Press(new Escape());
        this.screen.Tree.Find(new("rome"))!.ShouldSatisfyAllConditions(one => one.Title.ShouldBe("Roma @@la"), one => one.Tags.ShouldBeEmpty());
        this.screen.Type("Roma @@later");
        this.screen.Finish();

        this.screen.Tree.Find(new("rome"))!.Tags.ShouldBe(["later"]);
    }

    /// Seen here, decided by nobody: a command from the menu gets the title with its marks.
    [Fact]
    public void A_command_from_the_menu_over_the_line_sees_the_marks()
    {
        this.screen.OpenTitle("rome");
        this.screen.Type("Roma @@later");
        this.screen.OpenMenu("rome");
        this.screen.Menu.Choose("export");

        this.screen.ExportText.ShouldBe("Roma @@later");
    }

    /// Seen here, decided by nobody: archiving ends the line, so its marks take effect after the archive, as an action of their own.
    [Fact]
    public void Archived_from_the_menu_the_marks_take_effect_in_a_second_action_after_it()
    {
        this.screen.OpenTitle("rome");
        this.screen.Type("Roma @@later");
        this.screen.OpenMenu("rome");
        this.screen.Menu.Choose("archive");

        this.screen.Log.Written.Select(one => one.GetType().Name).ShouldBe(["Renamed", "Archived", "Renamed", "Tagged"]);
        this.screen.Log.Written.Select(one => one.Action).Distinct().Count().ShouldBe(3);
    }

    [Theory]
    [InlineData("select")]
    [InlineData("focus")]
    public void What_ends_the_writing_finishes_the_title(string command)
    {
        this.screen.OpenTitle("rome");
        this.screen.Type("Roma @@later");
        this.screen.OpenMenu("rome");
        this.screen.Menu.Choose(command);

        this.screen.Tree.Find(new("rome"))!.ShouldSatisfyAllConditions(one => one.Title.ShouldBe("Roma"), one => one.Tags.ShouldBe(["later"]));
    }

    /// Marks alone, in a new line: an item without a title.
    [Fact]
    public void With_a_mark_and_no_title_the_item_has_none() => this.Write("## only a note").ShouldSatisfyAllConditions(item => item.Title.ShouldBeEmpty(), item => item.Note.ShouldBe("only a note"));

    [Theory]
    [InlineData("Paper ## beats screens @@Essays", "Paper", "beats screens", "Essays")]
    [InlineData("@@Essays Paper", "Paper", "", "Essays")]
    [InlineData("Paper @@Essays wins @@quiet", "Paper wins", "", "Essays,quiet")]
    [InlineData("::trip Rom @@Essays ## im Mai", "Trip to Rom", "im Mai", "Essays")]
    [InlineData(@"Paper \@@Essays", @"Paper \@@Essays", "", "")]
    [InlineData("Paper @@ wins", "Paper @@ wins", "", "")]
    [InlineData("me@@home", "me", "", "home")]
    public void A_tag_mark_works_anywhere_and_all_of_it_is_one_action(string typed, string title, string note, string tags)
    {
        var item = this.Write(typed);

        (item.Title, item.Note, string.Join(",", item.Tags)).ShouldBe((title, note, tags));
        this.screen.Log.Written.Select(one => one.Action).Distinct().Count().ShouldBe(1);
    }

    [Fact]
    public void Existing_tags_are_suggested_and_taken_as_they_are_written()
    {
        this.Write("Silence @@Essays");
        this.screen.OpenTitle("lisbon");
        this.screen.Type("Lisbon ## in spring @@e");
        this.screen.Suggestions.ShouldBe(["Essays"]);
        this.screen.TakeSuggestion("Essays");
        this.screen.Lines.Written!.Line.Text.ShouldBe("Lisbon ## in spring @@Essays ");
        this.screen.Finish();
        this.screen.OpenTitle("rome");
        this.screen.Type("Rome @@essays");
        this.screen.Finish();

        this.screen.Tree.Find(new("rome"))!.Tags.ShouldBe(["Essays"]);
        this.screen.Tree.Find(new("lisbon"))!.Note.ShouldBe("in spring");
    }

    [Theory]
    [InlineData("tags", "Paper ## warm @@Essays", "Paper", "warm @@Essays")]
    [InlineData("note", "Paper ## warm", "Paper ## warm", "")]
    [InlineData("templates", "::trip Rom", "::trip Rom", "")]
    public void Without_a_feature_its_mark_is_text(string without, string typed, string title, string note)
    {
        var app = new Screen(without);
        app.GoTo("rome");
        app.Choose("add-here");
        app.Type(typed);
        app.Finish();
        var item = app.Tree.Find(app.Log.Written[0].Item)!;

        (item.Title, item.Note).ShouldBe((title, note));
    }

    private Item Write(string text)
    {
        this.screen.GoTo("rome");
        this.screen.Choose("add-here");
        this.screen.Type(text);
        this.screen.Finish();
        this.screen.Failures.ShouldBeEmpty();
        return this.screen.Tree.Find(this.screen.Log.Written[0].Item)!;
    }
}
