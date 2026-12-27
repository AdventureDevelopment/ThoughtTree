using Contributions.App.Core.Writing;
using Contributions.App.Features.Capture;
using Contributions.App.General;
using Contributions.App.Harness;
using Contributions.App.Parts.History;
using Contributions.Domain;
using Shouldly;
using Xunit;

namespace Contributions.Tests;

/// What happens to a line with typed text when something else begins or ends, and where the keyboard is then.
public sealed class MeetingBehaviour
{
    private static readonly ActionId Elsewhere = new("elsewhere");

    private readonly Screen screen = new();

    [Fact]
    public void Enter_goes_on_in_the_next_line_space_nests_and_Backspace_moves_out()
    {
        this.WriteBelow("rome", "Florence");
        this.screen.Press(new Enter());
        this.screen.Type(" ");
        this.screen.Type("Uffizi");
        this.Left(5, "  Rome", "  Florence", "    [Uffizi]", "  Lisbon");
        this.screen.Type("");
        this.screen.Press(new Backspace());
        this.screen.Press(new Backspace());
        this.Left(5, "  Rome", "  Florence", "  Lisbon", "[]", "Notebook");
        this.screen.Press(new Backspace());

        this.Left(5, "  Rome", "  Florence", "  Lisbon", "Notebook");
        this.screen.Failures.ShouldBeEmpty();
    }

    /// D-201 (4).
    [Fact]
    public void A_line_nested_into_a_collapsed_item_opens_it()
    {
        this.screen.TapFold("travel");
        this.screen.GoTo("travel");
        this.screen.Choose("add-here");
        this.screen.Type(" ");
        this.Left(4, "Travel", "  Rome", "  Lisbon", "  []", "Notebook");
    }

    [Fact]
    public void Back_with_nothing_open_leaves_the_line_alone()
    {
        this.WriteBelow("rome", "Florence");
        this.screen.Back();

        this.screen.Notice.ShouldBe(Notice.AtTheStart);
        this.Left(6, "  [Florence]");
        this.screen.Keyboard.ShouldBe("outline Left field");
    }

    [Fact]
    public void Back_out_of_a_Focus_saves_the_line_and_returns_to_the_row_of_before()
    {
        this.screen.GoTo("travel");
        this.screen.Choose("focus");
        this.WriteBelow("rome", "Florence");
        this.screen.Back();

        this.Left(4, "Travel", "  Rome", "  Florence", "  Lisbon", "Notebook");
        this.screen.Keyboard.ShouldBe("Left travel");
    }

    [Fact]
    public void Back_out_of_a_Focus_saves_its_title()
    {
        this.WriteTheTitleOfTheFocus("rome", "Roma");
        this.screen.Back();

        this.Left(5, "  Roma");
        this.screen.Lines.Written.ShouldBeNull();
    }

    [Fact]
    public void A_tap_into_the_other_pane_saves_and_goes_there()
    {
        this.WriteBelow("rome", "Florence");
        this.screen.Press(new Leave());
        this.screen.Happens(new RowFocused(PaneId.Right, new("travel")));

        this.screen.Keyboard.ShouldBe("Right travel");
        this.Left(6, "  Florence");
    }

    /// By a link; no field reports that it was left.
    [Fact]
    public void A_jump_into_the_other_pane_saves_too()
    {
        this.WriteBelow("rome", "Florence");
        this.screen.Happens(new RowFocused(PaneId.Right, new("travel")));

        this.screen.Keyboard.ShouldBe("Right travel");
        this.Left(6, "  Florence");
    }

    /// D-88 has no editing while sorting; the draft lets the title do what it always does. Built: the draft.
    [Fact]
    public void Ticking_that_begins_leaves_the_line_open_and_the_row_can_be_ticked()
    {
        this.WriteTitle("rome", "Roma");
        this.screen.Choose("select");
        this.screen.Tap("rome", Look.EmptyCircle);

        this.Left(5, "  [Roma] ●", "  Lisbon ○");
        this.screen.Keyboard.ShouldBe("outline Left field");
    }

    [Fact]
    public void Another_row_that_is_dragged_leaves_the_line_open()
    {
        this.WriteBelow("rome", "Florence");
        this.screen.Lift("notebook");
        this.screen.Drop("notebook", "rome", RowHalf.Upper);

        this.Left(4, "Travel", "  Notebook", "  Rome", "  [Florence]", "  Lisbon");
        this.screen.Keyboard.ShouldBe("outline Left field");
    }

    [Fact]
    public void The_row_written_in_is_dragged_with_its_text()
    {
        this.WriteTitle("lisbon", "Lisboa");
        this.screen.Lift("lisbon");
        this.screen.AtTheFinger.ShouldBe("Lisbon");
        this.screen.Drop("lisbon", "ideas", RowHalf.Upper);

        this.Left(0, "[Lisboa]", "Ideas");
        this.screen.Finish();
        this.Left(0, "Lisboa", "Ideas");
    }

    /// The line is named after a row that now stands elsewhere.
    [Fact]
    public void When_the_row_above_a_new_line_is_dragged_away_the_item_lands_where_the_line_stood()
    {
        this.WriteBelow("rome", "Florence");
        this.screen.Drop("rome", "ideas", RowHalf.Upper);
        this.Left(5, "Travel", "  Lisbon", "  [Florence]", "Notebook");
        this.screen.Finish();

        this.Left(5, "Travel", "  Lisbon", "  Florence", "Notebook");
    }

    [Fact]
    public void A_new_line_can_be_neither_dragged_nor_dropped_on()
    {
        this.WriteBelow("rome", "Florence");
        var line = this.screen.Lines.Written!.Line.Item.Value;
        this.screen.Lift(line);
        this.screen.Drop(line, "ideas", RowHalf.Upper);
        this.screen.Drop("notebook", line, RowHalf.Upper);

        this.screen.Log.Written.ShouldBeEmpty();
        this.Left(6, "  [Florence]");
        this.screen.Failures.ShouldBeEmpty();
    }

    [Fact]
    public void A_menu_over_the_line_saves_it_and_gives_the_keyboard_back_to_the_field()
    {
        this.WriteTitle("rome", "Roma");
        this.screen.OpenMenu("rome");
        this.screen.Keyboard.ShouldBe("menu");
        this.screen.Log.Written.OfType<Renamed>().Single().Title.ShouldBe("Roma");
        this.screen.Press(new Leave());
        this.screen.CloseOverlay("menu");

        this.screen.Keyboard.ShouldBe("outline Left field");
        this.screen.Type("Roma!");
        this.screen.Back();
        this.Left(5, "  [Roma!]");
    }

    [Theory]
    [InlineData("export")]
    [InlineData("star")]
    public void After_a_command_from_the_menu_that_leaves_the_item_there_the_line_goes_on(string command)
    {
        this.WriteTitle("rome", "Roma");
        this.screen.OpenMenu("rome");
        this.screen.Menu.Choose(command);
        if (command == "export")
        {
            this.screen.Keyboard.ShouldBe("export");
            this.screen.Back();
        }

        this.screen.Keyboard.ShouldBe("outline Left field");
    }

    [Fact]
    public void Archived_from_the_menu_the_line_ends_and_the_text_is_kept()
    {
        this.WriteTitle("rome", "Roma");
        this.screen.OpenMenu("rome");
        this.screen.Menu.Choose("archive");

        this.screen.Lines.Written.ShouldBeNull();
        this.screen.Tree.Find(new("rome"))!.Title.ShouldBe("Roma");
        this.screen.Keyboard.ShouldBe("Left travel");
    }

    [Fact]
    public void Focus_from_the_menu_ends_the_line()
    {
        this.WriteTitle("travel", "Travels");
        this.screen.OpenMenu("travel");
        this.screen.Menu.Choose("focus");

        this.screen.Heading.ShouldBe("Travels");
        this.Left(0, "Rome", "Lisbon");
        this.screen.Lines.Written.ShouldBeNull();
    }

    [Fact]
    public void Capture_over_an_open_title_and_back_to_it()
    {
        this.WriteTitle("rome", "Rome in");
        this.Capture();
        this.screen.Keyboard.ShouldBe("capture field");
        this.screen.History.ShouldBe(["capture"]);
        this.screen.Type("Milk");
        this.screen.Press(new Enter());
        this.screen.Type(" ");
        this.screen.Type("Oat");
        this.screen.Capture.ShouldBe(["Milk", "  [Oat]"]);
        this.Left(5, "  [Rome in]", "  Lisbon", "Notebook", "  Milk");
        this.screen.Press(new Escape());

        this.screen.Capture.ShouldBeNull();
        this.screen.History.ShouldBeEmpty();
        this.screen.Keyboard.ShouldBe("outline Left field");
        this.Left(5, "  [Rome in]", "  Lisbon", "Notebook", "  Milk", "    Oat");
    }

    [Fact]
    public void Back_closes_Capture_keeps_its_text_and_goes_on_below()
    {
        this.WriteTitle("rome", "Rome in");
        this.Capture();
        this.screen.Type("Milk");
        this.screen.Back();

        this.screen.Capture.ShouldBeNull();
        this.screen.Keyboard.ShouldBe("outline Left field");
        this.Left(8, "  Milk");
    }

    /// D-203: the next line goes below, and Backspace at the top does nothing.
    [Fact]
    public void Capture_keeps_the_order_and_its_line()
    {
        this.screen.GoTo("rome");
        this.Capture();
        this.screen.Type("Milk");
        this.screen.Press(new Enter());
        this.screen.Press(new Backspace());
        this.screen.Capture.ShouldBe(["Milk", "[]"]);
        this.screen.Type("Bread");
        this.screen.Press(new Enter());
        this.screen.Press(new Enter());

        this.screen.Capture.ShouldBeNull();
        this.Left(7, "Notebook", "  Milk", "  Bread");
        this.screen.Keyboard.ShouldBe("Left rome");
    }

    [Fact]
    public void Capture_over_the_title_of_a_Focus_and_back()
    {
        this.WriteTheTitleOfTheFocus("rome", "Rome in");
        this.Capture();
        this.screen.Press(new Escape());
        this.screen.Type("Rome in May");
        this.screen.Press(new Enter());

        this.screen.Heading.ShouldBe("Rome in May");
    }

    /// A tap on a chip leaves the keyboard in the field.
    [Fact]
    public void A_filter_that_would_hide_the_row_keeps_it_at_the_end_until_it_is_finished()
    {
        this.screen.GoTo("lisbon");
        this.screen.Choose("tag");
        this.WriteTitle("rome", "Roma");
        this.screen.Tap("lisbon", Look.Chip);
        this.screen.RowsOf(PaneId.Left).ShouldBe(["~Travel", "  Lisbon #later", "~[Roma]"]);
        this.screen.Keyboard.ShouldBe("outline Left field");
        this.screen.Tap("lisbon", Look.Chip);
        this.Left(5, "  [Roma]", "  Lisbon #later");
        this.screen.Tap("lisbon", Look.Chip);
        this.screen.Press(new Leave());

        this.screen.RowsOf(PaneId.Left).ShouldBe(["~Travel", "  Lisbon #later"]);
        this.screen.Tree.Find(new("rome"))!.Title.ShouldBe("Roma");
    }

    [Fact]
    public void Archived_elsewhere_the_line_stays_until_it_is_finished()
    {
        this.WriteTitle("rome", "Roma");
        this.screen.Elsewhere(new Archived(Elsewhere, new("rome")));
        this.Left(6, "Notebook", "[Roma]");
        this.screen.Keyboard.ShouldBe("outline Left field");
        this.screen.Finish();

        this.screen.Tree.Find(new("rome")).ShouldBe(new Item(new("rome"), "Roma", new("travel"), true));
        this.screen.Keyboard.ShouldNotBeEmpty();
    }

    [Fact]
    public void Moved_elsewhere_the_line_goes_along()
    {
        this.WriteTitle("rome", "Roma");
        this.screen.Elsewhere(new Moved(Elsewhere, new("rome"), new(null, null)));

        this.Left(0, "[Roma]", "Ideas");
        this.screen.Keyboard.ShouldBe("outline Left field");
    }

    /// What it was to stand in is archived: the item is made where the line shows, not inside something nobody sees.
    [Fact]
    public void A_new_line_inside_something_archived_elsewhere_becomes_an_item_that_shows()
    {
        this.WriteBelow("rome", "Florence");
        this.screen.Elsewhere(new Archived(Elsewhere, new("travel")));
        this.Left(4, "Notebook", "[Florence]");
        this.screen.Finish();

        this.Left(4, "Notebook", "Florence");
    }

    [Fact]
    public void When_the_row_above_a_new_line_is_archived_elsewhere_the_line_stays_where_it_is()
    {
        this.WriteBelow("rome", "Florence");
        this.screen.Elsewhere(new Archived(Elsewhere, new("rome")));
        this.Left(4, "Travel", "  [Florence]", "  Lisbon");
        this.screen.Finish();

        this.Left(4, "Travel", "  Florence", "  Lisbon");
    }

    [Fact]
    public void A_focused_item_archived_elsewhere_stays_until_its_title_is_finished()
    {
        this.WriteTheTitleOfTheFocus("rome", "Roma");
        this.screen.Elsewhere(new Archived(Elsewhere, new("rome")));
        this.screen.Heading.ShouldBe("[Roma]");
        this.screen.Press(new Enter());

        this.screen.Heading.ShouldBeNull();
        this.screen.History.ShouldBeEmpty();
    }

    [Fact]
    public void A_sheet_that_arrives_waits_and_Back_does_not_close_what_nobody_sees()
    {
        this.WriteBelow("rome", "Florence");
        this.screen.Happens(new SheetArrived());
        this.screen.Overlays.ShouldBeEmpty();
        this.screen.History.ShouldBeEmpty();
        this.screen.Press(new Enter());
        this.screen.Overlays.ShouldBeEmpty();
        this.screen.Press(new Escape());
        this.screen.Overlays.ShouldBe(["arrived"]);
        this.screen.Keyboard.ShouldBe("arrived");
        this.screen.History.ShouldBe(["arrived"]);
        this.screen.Back();

        this.screen.Overlays.ShouldBeEmpty();
        this.screen.Keyboard.ShouldStartWith("Left new-");
    }

    [Fact]
    public void The_page_goes_to_the_background_saved_and_the_line_goes_on()
    {
        this.WriteBelow("rome", "Florence");
        this.screen.Happens(new PageHidden());
        this.screen.Log.Written.Count.ShouldBe(1);
        this.screen.Type("Florence in May");
        this.screen.Press(new Escape());

        this.Left(6, "  Florence");
    }

    private void WriteBelow(string item, string text)
    {
        this.screen.GoTo(item);
        this.screen.Choose("add-here");
        this.screen.Type(text);
    }

    private void WriteTitle(string item, string text)
    {
        this.screen.OpenTitle(item);
        this.screen.Type(text);
    }

    private void WriteTheTitleOfTheFocus(string item, string text)
    {
        this.screen.GoTo(item);
        this.screen.Choose("focus");
        this.screen.Happens(new App.Features.Focus.HeadingTapped(PaneId.Left));
        this.screen.Type(text);
    }

    private void Capture() => this.screen.Does(new OpenCapture());

    private void Left(int from, params string[] rows) => this.screen.RowsOf(PaneId.Left).Skip(from).Take(from == 0 && rows.Length > 3 ? int.MaxValue : rows.Length).ShouldBe(rows);
}
