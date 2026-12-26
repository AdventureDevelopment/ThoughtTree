using AppStore.Flux.General;
using AppStore.Flux.Harness;
using AppStore.Flux.Parts.Bar;
using AppStore.FluxShell;
using AppStore.Shared.Features.Import;
using AppStore.Shared.States;
using AppStore.Shared.Tree;
using Microsoft.Extensions.DependencyInjection;
using Shouldly;
using Xunit;

namespace AppStore.Tests;

/// What only the Fluxor version does: commands asked by the bar, capture as a second writer, entries taken off the list.
public sealed class StricterRule
{
    private readonly Device device = new();
    private FluxHarness app = default!;
    private CommandBar? bar;

    public StricterRule()
    {
        SynchronizationContext.SetSynchronizationContext(null);
        this.device.Seed(new Created(new("seed"), new("b"), "Travel", null));
        this.Start();
    }

    public static TheoryData<string> Entries => [.. AppEntries.Features.Concat(AppEntries.Parts).Select(entry => entry.Name).Where(name => name != "interaction")];

    [Fact]
    public void The_bar_offers_archive_only_when_something_is_ticked()
    {
        this.bar!.For(PaneId.Left).Single().Available.ShouldBeFalse();
        this.app.Tick(PaneId.Left, new("b"));

        this.bar.For(PaneId.Left).Single().Available.ShouldBeTrue();
        this.bar.For(PaneId.Right).Single().Available.ShouldBeFalse();
    }

    [Fact]
    public void The_bar_offers_no_second_import_while_one_runs()
    {
        this.app.StartImport();
        this.bar!.For(null).Single().Available.ShouldBeFalse();
        this.app.AnswerImport(false);

        this.bar.For(null).Single().Available.ShouldBeTrue();
    }

    [Fact]
    public void An_import_says_so()
    {
        this.app.StartImport();
        this.app.AnswerImport(true);

        this.app.View.Message.ShouldBe("Imported 5,000 thoughts");
    }

    [Fact]
    public void Finishing_a_captured_title_adds_an_item()
    {
        this.app.AddThought(PaneId.Right);
        this.app.Type("Books");
        this.app.FinishWriting();

        this.app.Titles().ShouldBe(["Travel", "Books"]);
        this.device.Log.OfType<Renamed>().ShouldBeEmpty();
    }

    [Fact]
    public void Finishing_a_captured_title_twice_adds_it_once()
    {
        this.app.AddThought(PaneId.Right);
        this.app.Type("Books");
        this.device.TreeSaves.Open = false;
        this.app.FinishWriting();
        this.app.FinishWriting();
        this.device.TreeSaves.Release();

        this.app.Titles().ShouldBe(["Travel", "Books"]);
    }

    [Fact]
    public void A_captured_title_that_cannot_be_saved_is_still_there_after_a_reload()
    {
        this.app.AddThought(PaneId.Right);
        this.app.Type("Books");
        this.device.TreeSaveFails = true;
        this.app.FinishWriting();
        this.device.TreeSaveFails = false;
        this.Start();
        this.app.FinishWriting();

        this.app.Titles().ShouldBe(["Travel", "Books"]);
    }

    [Fact]
    public void A_waiting_sheet_waits_for_a_captured_title_too()
    {
        this.device.FileReads.Open = false;
        this.app.StartImport();
        this.app.AddThought(PaneId.Left);
        this.device.FileReads.Release();
        this.app.View.Sheet.ShouldBeNull();
        this.app.DropWriting();

        this.app.View.Sheet.ShouldBe(ImportPreparation.Sheet);
    }

    [Theory]
    [MemberData(nameof(Entries))]
    public void Without_one_entry_the_rest_still_works(string without)
    {
        this.Start(without);
        bool Has(params string[] entries) => !entries.Contains(without);

        this.app.BeginWriting(PaneId.Left, new("b"));
        this.app.Type("Travel to Rome");
        this.app.FinishWriting();
        this.app.Tree.Tree.AllTitles.Contains("Travel to Rome").ShouldBe(Has("outline"));

        this.app.AddThought(PaneId.Left);
        this.app.Type("Books");
        this.app.FinishWriting();
        this.app.DropWriting();
        this.app.Titles().Contains("Books").ShouldBe(Has("capture"));

        this.app.StartImport();
        this.app.AnswerImport(true);
        this.app.Titles().Contains("Imported 1").ShouldBe(Has("import", "bar"));
        (this.app.View.Message == "Imported 5,000 thoughts").ShouldBe(Has("import", "bar", "message"));

        this.app.Tick(PaneId.Left, new("b"));
        this.app.ArchiveTicked(PaneId.Left);
        this.app.Tree.Tree.Shows(new("b")).ShouldBe(!Has("archive", "bar"));
        this.app.Undo();
        this.app.Tree.Tree.Shows(new("b")).ShouldBe(!Has("archive", "bar") || Has("undo", "message"));
        this.app.Failures.ShouldBeEmpty();
    }

    /// Parts may know each other, and the bar asks the interaction what is ticked.
    [Fact]
    public void Without_the_interaction_the_bar_does_not_start() =>
        Should.Throw<InvalidOperationException>(() => FluxVersion.ServicesOn(this.device, "interaction").GetService<CommandBar>());

    private void Start(string? without = null)
    {
        var services = FluxVersion.ServicesOn(this.device, without);
        this.app = services.GetRequiredService<FluxHarness>();
        this.bar = services.GetService<CommandBar>();
        this.app.Start().IsCompletedSuccessfully.ShouldBeTrue();
    }
}
