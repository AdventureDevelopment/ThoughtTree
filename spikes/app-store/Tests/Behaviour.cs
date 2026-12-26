using AppStore.Shared;
using AppStore.Shared.Features.Import;
using AppStore.Shared.States;
using AppStore.Shared.Tree;
using Shouldly;
using Xunit;

namespace AppStore.Tests;

public sealed class OwnBehaviour : Behaviour<OwnVersion>;

public sealed class FluxBehaviour : Behaviour<FluxVersion>;

/// Written once, run against both versions. Everything asserted is what the screen or the tree's log shows.
public abstract class Behaviour<TVersion>
    where TVersion : IVersion
{
    private static readonly ActionId Elsewhere = new("elsewhere");

    private readonly Device device = new();
    private IRunningApp app;

    protected Behaviour()
    {
        SynchronizationContext.SetSynchronizationContext(null);
        var seed = new ActionId("seed");
        this.device.Seed(
            new Created(seed, new("a"), "Ideas", null),
            new Created(seed, new("a1"), "Draft", new ItemId("a")),
            new Created(seed, new("b"), "Travel", null),
            new Created(seed, new("c"), "Books", null),
            new Created(seed, new("d"), "Garden", null));
        this.app = this.Reload();
    }

    [Fact]
    public void Each_pane_has_its_own_ticks()
    {
        this.app.User.Tick(PaneId.Left, this.app.Item("Travel"));
        this.app.User.Tick(PaneId.Right, this.app.Item("Books"));

        this.app.Ticks(PaneId.Left).ShouldBe(["Travel"]);
        this.app.Ticks(PaneId.Right).ShouldBe(["Books"]);
    }

    [Fact]
    public void Archiving_three_ticked_items_is_one_action_with_one_message()
    {
        this.TickThreeAndArchive();

        this.app.Titles().ShouldBe(["Ideas", "Draft"]);
        this.app.View.Message.ShouldBe("Archived 3 thoughts");
        var archived = this.device.Log.OfType<Archived>().ToList();
        archived.Count.ShouldBe(3);
        archived.Select(next => next.Action).Distinct().Count().ShouldBe(1);
        this.app.Ticks(PaneId.Left).ShouldBeEmpty();
    }

    [Fact]
    public void Undo_brings_the_three_back_and_takes_the_message_away()
    {
        this.TickThreeAndArchive();
        this.app.User.Undo();

        this.app.Titles().ShouldBe(["Ideas", "Draft", "Travel", "Books", "Garden"]);
        this.app.View.Message.ShouldBeNull();
    }

    [Fact]
    public void Archiving_twice_while_the_first_is_being_saved_archives_once()
    {
        this.device.TreeSaves.Open = false;
        this.TickThreeAndArchive();
        this.app.User.ArchiveTicked(PaneId.Left);
        this.device.TreeSaves.Release();

        this.device.Log.OfType<Archived>().Count().ShouldBe(3);
        this.app.View.Message.ShouldBe("Archived 3 thoughts");
    }

    [Fact]
    public void An_archive_from_another_device_takes_the_tick_and_shows_no_message()
    {
        this.app.User.Tick(PaneId.Left, this.app.Item("Travel"));
        this.app.User.Tick(PaneId.Left, this.app.Item("Books"));
        this.app.Arrives(new Archived(Elsewhere, new("b")));

        this.app.Ticks(PaneId.Left).ShouldBe(["Books"]);
        this.app.View.Message.ShouldBeNull();
        this.app.User.ArchiveTicked(PaneId.Left);
        this.app.View.Message.ShouldBe("Archived 1 thought");
    }

    [Fact]
    public void A_tick_goes_when_the_item_above_it_is_archived()
    {
        this.app.User.Tick(PaneId.Right, this.app.Item("Draft"));
        this.app.Arrives(new Archived(Elsewhere, new("a")));
        this.app.Arrives(new Unarchived(Elsewhere, new("a")));

        this.app.Ticks(PaneId.Right).ShouldBeEmpty();
    }

    [Fact]
    public void A_draft_is_still_there_after_a_reload()
    {
        this.Write("Travel", "Travel to Rome");
        this.app = this.Reload();

        this.app.View.Left.Rows.Single(row => row.Writing).Title.ShouldBe("Travel to Rome");
        this.device.Log.OfType<Renamed>().ShouldBeEmpty();
        this.app.User.FinishWriting();
        this.app.Titles().ShouldContain("Travel to Rome");
        this.app.View.Left.Rows.ShouldAllBe(row => !row.Writing);
    }

    [Fact]
    public void Ticks_and_focus_come_back_except_on_items_that_are_gone()
    {
        this.app.User.Tick(PaneId.Left, this.app.Item("Travel"));
        this.app.User.Tick(PaneId.Left, this.app.Item("Books"));
        this.app.User.Focus(PaneId.Left, this.app.Item("Travel"));
        this.app.User.Focus(PaneId.Right, this.app.Item("Books"));
        this.device.Seed(new Archived(Elsewhere, new("b")));
        this.app = this.Reload();

        this.app.Ticks(PaneId.Left).ShouldBe(["Books"]);
        this.app.View.Left.Rows.ShouldAllBe(row => !row.Focused);
        this.app.View.Right.Rows.Single(row => row.Focused).Title.ShouldBe("Books");
    }

    [Fact]
    public void Saved_state_of_another_version_is_left_alone()
    {
        this.Write("Travel", "Travel to Rome");
        foreach (var key in this.device.Slices.Keys.ToList())
        {
            this.device.Slices[key] = this.device.Slices[key].Replace("\"Version\":1", "\"Version\":99");
        }

        this.app = this.Reload();

        this.app.View.Left.Rows.ShouldAllBe(row => !row.Writing);
        this.app.Failures.ShouldBeEmpty();
    }

    [Fact]
    public void Typing_does_not_wait_for_a_save_and_the_last_text_is_saved()
    {
        this.app.User.BeginWriting(PaneId.Left, this.app.Item("Travel"));
        var before = this.device.SliceSaveCount;
        this.device.SliceSaves.Open = false;
        foreach (var text in new[] { "T", "Tr", "Tra", "Tram" })
        {
            this.app.User.Type(text);
            this.app.Titles().ShouldContain(text);
        }

        this.device.SliceSaves.Release();

        (this.device.SliceSaveCount - before).ShouldBe(2);
        this.Reload().Titles().ShouldContain("Tram");
    }

    [Fact]
    public void A_title_that_cannot_be_saved_stays_as_a_draft()
    {
        this.Write("Travel", "Travel to Rome");
        this.device.TreeSaveFails = true;
        this.app.User.FinishWriting();

        this.app.View.Left.Rows.Single(row => row.Writing).Title.ShouldBe("Travel to Rome");
        this.device.Log.OfType<Renamed>().ShouldBeEmpty();
    }

    [Fact]
    public void A_yes_imports_everything_at_once()
    {
        this.device.Turns.Open = false;
        this.app.User.StartImport();
        this.app.View.Sheet.ShouldBe(ImportPreparation.Sheet);
        this.app.View.AskedCount.ShouldBe(5000);
        this.app.User.AnswerImport(true);
        this.device.Turns.LetOnePass();
        this.app.View.Import!.Text.ShouldBe($"Preparing {500:N0} of {5000:N0}");
        this.app.Titles().Length.ShouldBe(5);
        this.device.Turns.Release();

        this.app.Titles().Length.ShouldBe(5005);
        this.device.Log.OfType<Created>().Count(created => created.Title.StartsWith("Imported")).ShouldBe(5000);
        this.app.View.Import.ShouldBeNull();
    }

    [Fact]
    public void A_no_leaves_the_tree_unchanged()
    {
        this.app.User.StartImport();
        this.app.User.AnswerImport(false);

        this.TreeIsUntouched();
    }

    [Fact]
    public void Cancelling_in_the_middle_leaves_the_tree_unchanged()
    {
        this.ImportHalfWay();
        this.app.User.CancelImport();
        this.device.Turns.Release();

        this.TreeIsUntouched();
    }

    [Fact]
    public void Cancelling_while_the_file_is_read_opens_no_sheet()
    {
        this.device.FileReads.Open = false;
        this.app.User.StartImport();
        this.app.User.CancelImport();
        this.device.FileReads.Release();

        this.TreeIsUntouched();
    }

    [Fact]
    public void A_cancelled_import_does_not_disturb_the_next_one()
    {
        this.ImportHalfWay();
        this.app.User.CancelImport();
        this.app.User.StartImport();
        this.app.User.AnswerImport(true);
        this.device.Turns.Release();

        this.app.Titles().Length.ShouldBe(5005);
        this.app.Titles().Distinct().Count().ShouldBe(5005);
    }

    [Fact]
    public void The_user_goes_on_working_and_the_import_takes_the_change_into_account()
    {
        this.ImportHalfWay();
        this.Write("Travel", "Imported 42");
        this.app.User.FinishWriting();
        this.app.Titles().ShouldContain("Imported 42");
        this.device.Turns.Release();

        this.app.Titles().Length.ShouldBe(5005);
        this.app.Titles().Count(title => title == "Imported 42").ShouldBe(1);
        this.app.Titles().ShouldContain("Imported 42 (2)");
    }

    [Fact]
    public void A_change_that_is_saved_just_before_the_import_goes_in_is_taken_into_account()
    {
        this.app.User.StartImport();
        this.device.Turns.Open = false;
        this.app.User.AnswerImport(true);
        for (var part = 0; part < 10; part++)
        {
            this.device.Turns.LetOnePass();
        }

        this.device.TreeSaves.Open = false;
        this.app.Arrives(new Renamed(Elsewhere, new("b"), "Imported 42"));
        this.device.Turns.LetOnePass();
        this.device.TreeSaves.Release();
        this.device.Turns.Release();

        this.app.Titles().Length.ShouldBe(5005);
        this.app.Titles().ShouldContain("Imported 42 (2)");
    }

    [Fact]
    public void A_sheet_waits_until_the_title_is_written()
    {
        this.device.FileReads.Open = false;
        this.app.User.StartImport();
        this.Write("Travel", "Travel to Rome");
        this.device.FileReads.Release();
        this.app.View.Sheet.ShouldBeNull();
        this.app.User.FinishWriting();

        this.app.View.Sheet.ShouldBe(ImportPreparation.Sheet);
    }

    [Fact]
    public void No_title_is_written_under_an_open_sheet()
    {
        this.app.User.StartImport();
        this.app.User.BeginWriting(PaneId.Left, this.app.Item("Travel"));

        this.app.View.Sheet.ShouldBe(ImportPreparation.Sheet);
        this.app.View.Left.Rows.ShouldAllBe(row => !row.Writing);
    }

    [Fact]
    public async Task A_file_that_cannot_be_read_is_reported_as_a_failure()
    {
        this.device.FileFails = true;
        this.app.User.StartImport();

        for (var wait = 0; wait < 200 && this.app.Failures.Count == 0; wait++)
        {
            await Task.Delay(10);
        }

        this.app.Failures.ShouldBe(["unreadable"]);
    }

    /// Not wanted, but what "prepare again" means when somebody keeps working.
    [Fact]
    public void An_import_does_not_end_while_the_tree_keeps_changing()
    {
        this.device.Turns.Open = false;
        this.app.User.StartImport();
        this.app.User.AnswerImport(true);
        for (var turn = 0; turn < 100; turn++)
        {
            this.app.Arrives(new Renamed(Elsewhere, new("b"), $"Travel {turn}"));
            this.device.Turns.LetOnePass();
        }

        this.app.View.Import!.Text.ShouldStartWith("Preparing 0");
        this.app.User.CancelImport();
        this.device.Turns.Release();
        this.TreeIsUntouched(expectedEvents: 105);
    }

    /// Not wanted either: the draft is kept but out of sight, and the next title replaces it.
    [Fact]
    public void A_draft_on_an_item_archived_elsewhere_is_hidden_and_the_next_title_replaces_it()
    {
        this.Write("Travel", "Travel to Rome");
        this.app.Arrives(new Archived(Elsewhere, new("b")));
        this.app.View.Left.Rows.ShouldAllBe(row => !row.Writing);
        this.Write("Books", "Books to read");
        this.app.Arrives(new Unarchived(Elsewhere, new("b")));

        this.app.Titles().ShouldNotContain("Travel to Rome");
    }

    private IRunningApp Reload()
    {
        var reloaded = TVersion.On(this.device);
        reloaded.Start().IsCompletedSuccessfully.ShouldBeTrue();
        return reloaded;
    }

    private void TickThreeAndArchive()
    {
        foreach (var title in new[] { "Travel", "Books", "Garden" })
        {
            this.app.User.Tick(PaneId.Left, this.app.Item(title));
        }

        this.app.User.ArchiveTicked(PaneId.Left);
    }

    private void Write(string title, string text)
    {
        this.app.User.BeginWriting(PaneId.Left, this.app.Item(title));
        this.app.User.Type(text);
    }

    private void ImportHalfWay()
    {
        this.device.Turns.Open = false;
        this.app.User.StartImport();
        this.app.User.AnswerImport(true);
        this.device.Turns.LetOnePass();
        this.device.Turns.LetOnePass();
    }

    private void TreeIsUntouched(int expectedEvents = 5)
    {
        this.app.Titles().Length.ShouldBe(5);
        this.device.Log.Count.ShouldBe(expectedEvents);
        this.app.View.Import.ShouldBeNull();
        this.app.View.Sheet.ShouldBeNull();
        this.app.Failures.ShouldBeEmpty();
    }
}
