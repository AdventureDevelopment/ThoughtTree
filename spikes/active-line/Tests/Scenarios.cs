using Fluxor;
using LineSpike.App.General;
using LineSpike.App.Harness;
using LineSpike.Domain;
using Microsoft.Extensions.DependencyInjection;
using Shouldly;
using Xunit;

namespace LineSpike.Tests;

/// The same for every variant: what the user sees, and what the log has.
public abstract class Scenarios
{
    private static readonly string[] Everything = ["Ideas", "  Write a book", "Travel", "  Rome", "  Lisbon", "Inbox"];

    private readonly Action<Registry> register;
    private readonly Func<IServiceProvider, IVariant> open;
    private readonly Memory memory = new();
    private readonly List<string> failures = [];
    private IServiceProvider services = default!;
    private IVariant app = default!;

    protected Scenarios(Action<Registry> register, Func<IServiceProvider, IVariant> open)
    {
        SynchronizationContext.SetSynchronizationContext(null);
        this.register = register;
        this.open = open;
        this.Load();
    }

    [Fact]
    public void Rename()
    {
        this.Do(this.app.Rename(new("rome")));
        this.Outline(3, "  [Rome]");
        this.Type("Rome in May");
        this.Press(new Leave());

        this.Outline(3, "  Rome in May");
        this.memory.Written.ShouldBe([new Renamed(new("rome"), "Rome in May")]);
    }

    [Fact]
    public void New_line_between_two_rows()
    {
        this.Do(this.app.NewLineBelow(new("rome")));
        this.Type("Florence");
        this.Outline(3, "  Rome", "  [Florence]", "  Lisbon");
        this.Press(new Leave());

        this.Outline(3, "  Rome", "  Florence", "  Lisbon");
        this.memory.Written.Single().ShouldBeOfType<Created>().At.ShouldBe(new Position(new("travel"), new("rome")));
    }

    [Fact]
    public void An_empty_new_line_leaves_nothing()
    {
        this.Do(this.app.NewLineBelow(new("rome")));
        this.Press(new Leave());

        this.Outline(0, Everything);
        this.memory.Written.ShouldBeEmpty();
    }

    [Fact]
    public void Space_nests_and_backspace_moves_out_until_the_line_goes()
    {
        this.Do(this.app.NewLineBelow(new("rome")));
        this.Type(" ");
        this.Outline(3, "  Rome", "    []", "  Lisbon");
        this.Press(new Backspace());
        this.Outline(3, "  Rome", "  []", "  Lisbon");
        this.Press(new Backspace());
        this.Outline(2, "Travel", "  Rome", "  Lisbon", "[]", "Inbox");
        this.Press(new Backspace());

        this.Outline(0, Everything);
    }

    [Fact]
    public void In_focus_backspace_does_not_move_out_of_the_focused_item()
    {
        this.Do(this.app.Focus(new("travel")));
        this.Do(this.app.NewLineBelow(new("rome")));
        this.Outline(0, "Rome", "[]", "Lisbon");
        this.Press(new Backspace());

        this.Outline(0, "Rome", "Lisbon");
    }

    [Fact]
    public void Typing_goes_on_while_the_line_before_is_being_saved()
    {
        var saved = this.SavesSlowly();
        this.Do(this.app.NewLineBelow(new("rome")));
        this.Type("Florence");
        this.Press(new Enter());
        this.Type("Pisa");
        this.Outline(3, "  Rome", "  Florence…", "  [Pisa]", "  Lisbon");
        this.Press(new Enter());
        this.Type(" ");
        this.Type("Tower");
        this.Outline(3, "  Rome", "  Florence…", "  Pisa…", "    [Tower]", "  Lisbon");
        this.memory.Written.ShouldBeEmpty();
        saved.SetResult();

        this.Outline(3, "  Rome", "  Florence", "  Pisa", "    [Tower]", "  Lisbon");
    }

    [Fact]
    public void What_cannot_be_saved_stays_on_the_screen_and_goes_along_with_the_next_save()
    {
        this.memory.Fails = true;
        this.Do(this.app.NewLineBelow(new("rome")));
        this.Type("Florence");
        this.Press(new Enter());
        this.Type("Pisa");
        this.Outline(3, "  Rome", "  Florence…", "  [Pisa]", "  Lisbon");
        this.memory.Fails = false;
        this.Press(new Leave());

        this.Outline(3, "  Rome", "  Florence", "  Pisa", "  Lisbon");
        this.memory.Written.Count.ShouldBe(2);
    }

    [Fact]
    public void What_is_not_saved_yet_survives_a_reload()
    {
        this.memory.Fails = true;
        this.Do(this.app.NewLineBelow(new("rome")));
        this.Type("Florence");
        this.Do(new PageHidden());
        this.Type("Florence!");
        this.memory.Fails = false;
        this.Load();
        this.Outline(3, "  Rome", "  [Florence!]", "  Lisbon");
        this.Press(new Leave());

        this.Outline(3, "  Rome", "  Florence!", "  Lisbon");
    }

    [Fact]
    public void Escape_after_a_move_brings_back_title_and_place()
    {
        this.Do(this.app.Rename(new("lisbon")));
        this.Type("");
        this.Type(" ");
        this.Outline(3, "  Rome", "    []");
        this.Press(new Backspace());
        this.Press(new Backspace());
        this.Outline(3, "  Rome", "[]", "Inbox");
        this.Type("Porto");
        this.Press(new Escape());

        this.Outline(0, Everything);
    }

    [Fact]
    public void Escape_in_a_new_line_drops_it()
    {
        this.Do(this.app.NewLineBelow(new("rome")));
        this.Type("Florence");
        this.Press(new Escape());

        this.Outline(0, Everything);
    }

    [Fact]
    public void Escape_in_capture_keeps_the_text()
    {
        this.Do(this.app.OpenCapture());
        this.Type("Milk");
        this.Press(new Enter());
        this.Type(" ");
        this.Type("Oat");
        this.app.Capture!.Select(Show(this.app.InCapture)).ShouldBe(["Milk", "  [Oat]"]);
        this.Outline(5, "Inbox", "  Milk");
        this.Press(new Escape());

        this.app.Capture.ShouldBeNull();
        this.Outline(5, "Inbox", "  Milk", "    Oat");
    }

    [Fact]
    public void Leaving_without_a_change_leaves_the_name_from_another_device()
    {
        this.Do(this.app.Rename(new("rome")));
        this.Elsewhere(new Renamed(new("rome"), "Roma"));
        this.Outline(3, "  [Rome]");
        this.Press(new Leave());

        this.Outline(3, "  Roma");
        this.memory.Written.ShouldBeEmpty();
    }

    [Fact]
    public void An_item_archived_elsewhere_keeps_its_line_until_it_is_finished()
    {
        this.Do(this.app.Rename(new("rome")));
        this.Type("Rome in May");
        this.Elsewhere(new Archived(new("travel")));
        this.Outline(0, "Ideas", "  Write a book", "Inbox", "[Rome in May]");
        this.Press(new Leave());

        this.Outline(0, "Ideas", "  Write a book", "Inbox");
        this.memory.Written.ShouldBe([new Renamed(new("rome"), "Rome in May")]);
    }

    [Fact]
    public void A_line_stays_on_the_screen_when_the_view_no_longer_shows_its_place()
    {
        this.Do(this.app.NewLineBelow(new("rome")));
        this.Type("Florence");
        this.Do(this.app.Focus(new("ideas")));

        this.Outline(0, "Write a book", "[Florence]");
    }

    [Fact]
    public void A_focused_item_archived_elsewhere_stays_until_its_title_is_finished()
    {
        this.Do(this.app.Focus(new("rome")));
        this.Do(this.app.RenameHeading());
        this.Type("Rome in May");
        this.Elsewhere(new Archived(new("rome")));
        this.app.Heading.ShouldNotBeNull();
        this.HeadingIs("[Rome in May]");
        this.Press(new Enter());

        this.app.Heading.ShouldBeNull();
        this.memory.Written.ShouldBe([new Renamed(new("rome"), "Rome in May")]);
    }

    [Fact]
    public void The_title_of_the_focus_does_not_move_and_enter_only_ends_it()
    {
        this.Do(this.app.Focus(new("lisbon")));
        this.Do(this.app.RenameHeading());
        this.Type("");
        this.Press(new Backspace());
        this.Type(" ");
        this.Type("Porto");
        this.HeadingIs("[Porto]");
        this.Outline(0);
        this.Press(new Enter());

        this.HeadingIs("Porto");
        this.app.InHeading.ShouldBeNull();
        this.memory.Written.ShouldBe([new Renamed(new("lisbon"), "Porto")]);
    }

    [Fact]
    public void Capture_over_an_open_title_and_back()
    {
        this.Do(this.app.Rename(new("rome")));
        this.Type("Rome in");
        var below = this.app.InOutline!.Item;
        this.Do(this.app.OpenCapture());
        this.memory.Written.ShouldBe([new Renamed(new("rome"), "Rome in")]);
        this.Outline(3, "  [Rome in]");
        this.PressIn(below, new Leave());
        this.Type("Milk");
        this.Press(new Leave());

        this.app.Capture.ShouldBeNull();
        this.Outline(3, "  [Rome in]", "  Lisbon", "Inbox", "  Milk");
        this.Type("Rome in May");
        this.Press(new Leave());
        this.Outline(3, "  Rome in May");
    }

    [Fact]
    public void Capture_over_the_title_of_the_focus_and_back()
    {
        this.Do(this.app.Focus(new("rome")));
        this.Do(this.app.RenameHeading());
        this.Type("Rome in");
        this.Do(this.app.OpenCapture());
        this.Press(new Escape());
        this.Type("Rome in May");
        this.Press(new Enter());

        this.HeadingIs("Rome in May");
    }

    [Fact]
    public void Opening_a_row_saves_and_ends_the_title_of_the_focus_even_if_no_field_reports_that_it_was_left()
    {
        this.Do(this.app.Focus(new("travel")));
        this.Do(this.app.RenameHeading());
        this.Type("Trips");
        this.Do(this.app.Rename(new("rome")));

        this.HeadingIs("Trips");
        this.Outline(0, "[Rome]", "Lisbon");
        this.Do(this.app.Rename(new("lisbon")));
        this.Outline(0, "Rome", "[Lisbon]");
    }

    [Fact]
    public void Asking_for_the_export_sheet_ends_the_line_and_saves_it()
    {
        this.Do(this.app.NewLineBelow(new("rome")));
        this.Type("Florence");
        this.Do(new SheetWanted("export", WantedBy.User));

        this.Sheet.ShouldBe("export");
        this.Outline(4, "  Florence");
    }

    [Fact]
    public void Asking_for_the_export_sheet_with_an_empty_line_leaves_nothing()
    {
        this.Do(this.app.NewLineBelow(new("rome")));
        this.Do(new SheetWanted("export", WantedBy.User));

        this.Sheet.ShouldBe("export");
        this.Outline(0, Everything);
    }

    [Fact]
    public void A_sheet_that_arrives_by_itself_waits_until_the_writing_ends()
    {
        this.Do(this.app.NewLineBelow(new("rome")));
        this.Type("Florence");
        this.Do(new SheetWanted("import", WantedBy.Itself));
        this.Sheet.ShouldBeNull();
        this.Press(new Enter());
        this.Sheet.ShouldBeNull();
        this.Outline(4, "  Florence", "  []");
        this.Press(new Escape());

        this.Sheet.ShouldBe("import");
    }

    [Fact]
    public void A_sheet_waits_while_capture_is_open()
    {
        this.Do(this.app.OpenCapture());
        this.Do(new SheetWanted("import", WantedBy.Itself));
        this.Sheet.ShouldBeNull();
        this.Press(new Escape());

        this.Sheet.ShouldBe("import");
    }

    [Fact]
    public void Hiding_the_page_saves_and_escape_undoes_only_what_came_after()
    {
        this.Do(this.app.NewLineBelow(new("rome")));
        this.Type("Florence");
        this.Do(new PageHidden());
        this.memory.Written.Count.ShouldBe(1);
        this.Outline(4, "  [Florence]");
        this.Type("Florence in May");
        this.Press(new Escape());

        this.Outline(3, "  Rome", "  Florence", "  Lisbon");
        this.memory.Written.Count.ShouldBe(1);
    }

    [Fact]
    public void Hiding_the_page_saves_the_title_of_the_focus_and_the_line_of_capture()
    {
        this.Do(this.app.Focus(new("rome")));
        this.Do(this.app.RenameHeading());
        this.Type("Roma");
        this.Do(new PageHidden());
        this.Press(new Enter());
        this.Do(this.app.OpenCapture());
        this.Type("Milk");
        this.Do(new PageHidden());

        this.memory.Written.Count.ShouldBe(2);
        this.app.Capture!.Select(Show(this.app.InCapture)).ShouldBe(["[Milk]"]);
    }

    [Fact]
    public void A_reload_brings_the_new_line_back_with_text_and_place()
    {
        this.Do(this.app.NewLineBelow(new("rome")));
        this.Type(" ");
        this.Type("Forum");
        this.Load();
        this.Outline(3, "  Rome", "    [Forum]", "  Lisbon");
        this.Press(new Backspace());
        this.Type("Forum at night");
        this.Press(new Enter());

        this.Outline(3, "  Rome", "    Forum at night", "    []", "  Lisbon");
    }

    private string? Sheet => this.services.GetRequiredService<SheetsDisplay>().Shown;

    private Line? Written => this.app.InCapture ?? this.app.InHeading ?? this.app.InOutline;

    private void Load()
    {
        this.services = new ServiceCollection()
            .AddSingleton<ITreeLog>(this.memory).AddSingleton<INames>(this.memory).AddSingleton<IDevice>(this.memory)
            .AddApp(this.register)
            .BuildServiceProvider().CreateScope().ServiceProvider.Started();
        this.app = this.open(this.services);
        var store = this.services.GetRequiredService<IStore>();
        store.UnhandledException += (_, failed) => this.failures.Add(failed.Exception.ToString());
        store.InitializeAsync();
    }

    private void Do(object commandOrEvent)
    {
        this.services.GetRequiredService<IDispatcher>().Dispatch(commandOrEvent);
        this.failures.ShouldBeEmpty();
    }

    private void Type(string text) => this.Press(new Typed(text));

    private void Press(LineKey key) => this.PressIn(this.Written!.Item, key);

    private void PressIn(ItemId item, LineKey key) => this.Do(new LineKeyPressed(item, key));

    private void Elsewhere(TreeEvent happened) => this.services.GetRequiredService<TreeStore>().Receive(happened);

    private TaskCompletionSource SavesSlowly()
    {
        var saved = new TaskCompletionSource();
        this.memory.Slowness = saved.Task;
        return saved;
    }

    /// One line per row: indented by depth, [..] with a field, … when not saved yet.
    private void Outline(int from, params string[] expected) =>
        this.app.Outline.Select(Show(this.app.InOutline)).Skip(from).Take(from == 0 ? int.MaxValue : expected.Length).ShouldBe(expected);

    private void HeadingIs(string expected) =>
        (this.app.InHeading is { } line ? $"[{line.Text}]" : this.app.Heading).ShouldBe(expected);

    private static Func<Row, string> Show(Line? line) => row => new string(' ', 2 * row.Depth) + row.Kind switch
    {
        RowKind.Gap => $"[{line!.Text}]",
        RowKind.NotSavedYet => row.Title + "…",
        _ => row.Title,
    };
}
