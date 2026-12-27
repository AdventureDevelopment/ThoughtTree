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
    [InlineData("Socks ## the grey ones", "Socks", "the grey ones")]
    [InlineData("Socks##the grey ones", "Socks", "the grey ones")]
    [InlineData(@"Socks \## the grey ones", @"Socks \## the grey ones", "")]
    [InlineData(@"Socks \## grey ## and warm", @"Socks \## grey", "and warm")]
    [InlineData("Socks ##", "Socks", "")]
    public void What_stands_after_the_note_mark_goes_to_the_note(string typed, string title, string note)
    {
        var item = this.Write(typed);

        (item.Title, item.Note).ShouldBe((title, note));
    }

    [Fact]
    public void An_item_that_has_a_note_gets_the_text_at_its_end()
    {
        this.Write("Socks ## the grey ones");
        this.screen.OpenTitle(this.screen.Log.Written[0].Item.Value);
        this.screen.Type("Socks ## size 40");
        this.screen.Finish();

        this.screen.Tree.Find(this.screen.Log.Written[0].Item)!.Note.ShouldBe("the grey ones\nsize 40");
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

        this.screen.RowsOf(PaneId.Left).Skip(5).Take(3).ShouldBe(["  Rome", "  Trip to Siena", "    Packing list"]);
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
        this.screen.RowsOf(PaneId.Left).Skip(7).ShouldBe(["Notebook", "  Trip to Siena", "    Packing list"]);
    }

    /// D-108 speaks of a new item only; the coordinator's text wants the same in the title of a Focus.
    [Fact]
    public void In_the_title_of_a_Focus_they_mean_the_same()
    {
        this.screen.GoTo("rome");
        this.screen.Choose("focus");
        this.screen.Happens(new HeadingTapped(PaneId.Left));
        this.screen.Type("::trip Rome ## in May");
        this.screen.Press(new Enter());

        this.screen.Heading.ShouldBe("Trip to Rome");
        this.screen.RowsOf(PaneId.Left).ShouldBe(["Packing list"]);
        this.screen.Tree.Find(new("rome"))!.Note.ShouldBe("in May");
    }

    /// D-94: saved as on leaving the field, so what is half typed counts.
    [Fact]
    public void In_the_background_the_marks_are_taken_out_and_the_line_goes_on_with_the_title()
    {
        this.screen.GoTo("rome");
        this.screen.Choose("add-here");
        this.screen.Type("Socks ## the gr");
        this.screen.Happens(new PageHidden());
        this.screen.Lines.Written!.Line.Text.ShouldBe("Socks");
        this.screen.Finish();

        this.screen.Tree.Find(this.screen.Log.Written[0].Item)!.Note.ShouldBe("the gr");
        this.screen.Log.Written.Count.ShouldBe(2);
    }

    /// Marks alone, in a new line: an item without a title.
    [Fact]
    public void With_a_mark_and_no_title_the_item_has_none() => this.Write("## only a note").ShouldSatisfyAllConditions(item => item.Title.ShouldBeEmpty(), item => item.Note.ShouldBe("only a note"));

    [Theory]
    [InlineData("Socken ## the grey ones @@Einkauf", "Socken", "the grey ones", "Einkauf")]
    [InlineData("@@Einkauf Socken", "Socken", "", "Einkauf")]
    [InlineData("Socken @@Einkauf kaufen @@bald", "Socken kaufen", "", "bald,Einkauf")]
    [InlineData("::trip Rom @@Einkauf ## im Mai", "Trip to Rom", "im Mai", "Einkauf")]
    [InlineData(@"Socken \@@Einkauf", @"Socken \@@Einkauf", "", "")]
    [InlineData("Socken @@ kaufen", "Socken @@ kaufen", "", "")]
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
        this.Write("Milk @@Einkauf");
        this.screen.OpenTitle("lisbon");
        this.screen.Type("Lisbon ## in spring @@e");
        this.screen.Suggestions.ShouldBe(["Einkauf"]);
        this.screen.TakeSuggestion("Einkauf");
        this.screen.Lines.Written!.Line.Text.ShouldBe("Lisbon ## in spring @@Einkauf ");
        this.screen.Finish();
        this.screen.OpenTitle("rome");
        this.screen.Type("Rome @@einkauf");
        this.screen.Finish();

        this.screen.Tree.Find(new("rome"))!.Tags.ShouldBe(["Einkauf"]);
        this.screen.Tree.Find(new("lisbon"))!.Note.ShouldBe("in spring");
    }

    [Theory]
    [InlineData("tags", "Socken ## warm @@Einkauf", "Socken", "warm @@Einkauf")]
    [InlineData("note", "Socken ## warm", "Socken ## warm", "")]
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
