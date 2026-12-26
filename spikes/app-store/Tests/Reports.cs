using AppStore.Flux;
using AppStore.Flux.General;
using AppStore.Flux.Parts.Interaction;
using AppStore.Own;
using AppStore.Shared;
using AppStore.Shared.States;
using AppStore.Shared.Tree;
using AppStore.Shared.Parts.Interaction;
using AppStore.Shared.Parts.Writing;
using Fluxor;
using Microsoft.Extensions.DependencyInjection;
using Shouldly;
using Xunit;

namespace AppStore.Tests;

/// What somebody who listens sees at each report, when a ticked item is archived or a title is finished.
public sealed class Reports
{
    private readonly Device device = new();
    private readonly List<string> seen = [];

    public Reports()
    {
        SynchronizationContext.SetSynchronizationContext(null);
        this.device.Seed(new Created(new("seed"), new("b"), "Travel", null));
    }

    [Fact]
    public void The_own_store_reports_an_archive_once()
    {
        this.Archive(this.Own());

        this.seen.ShouldBe(["shown False, ticked False, message True, writing False"]);
    }

    [Fact]
    public void Fluxor_reports_an_archive_once_per_state_that_changed_and_the_first_reports_show_a_mixture()
    {
        this.Archive(this.Flux());

        this.seen.Count.ShouldBe(3);
        this.seen.Distinct().Count().ShouldBe(3);
        this.seen.Last().ShouldBe("shown False, ticked False, message True, writing False");
    }

    [Fact]
    public void Finishing_a_title_is_two_reports_in_the_own_store_too()
    {
        var app = this.Own();
        app.User.BeginWriting(PaneId.Left, new("b"));
        app.User.Type("Travel to Rome");
        this.seen.Clear();
        app.User.FinishWriting();

        this.seen.ShouldBe(["shown True, ticked False, message False, writing True", "shown True, ticked False, message False, writing False"]);
    }

    private void Archive(IRunningApp app)
    {
        app.User.Tick(PaneId.Left, new("b"));
        this.seen.Clear();
        app.User.ArchiveTicked(PaneId.Left);
    }

    private OwnApp Own()
    {
        var app = new OwnApp(this.device.Ports());
        app.Start().IsCompletedSuccessfully.ShouldBeTrue();
        app.Store.Reported += _ => this.See(
            app.Tree.Tree,
            app.Store.States.Of(AppStore.Own.Slices.Keys.Pane(PaneId.Left)),
            !app.Store.States.Of(AppStore.Own.Slices.Keys.Message).Archived.IsEmpty,
            app.Store.States.Of(AppStore.Own.Slices.Keys.Writing));
        return app;
    }

    private IRunningApp Flux()
    {
        var services = new ServiceCollection().AddFluxVersion(_ => this.device.Ports()).BuildServiceProvider().CreateScope().ServiceProvider;
        var app = services.GetRequiredService<IRunningApp>();
        app.Start().IsCompletedSuccessfully.ShouldBeTrue();
        var tree = services.GetRequiredService<IState<TreeState>>();
        var panes = services.GetRequiredService<IState<PanesState>>();
        var message = services.GetRequiredService<IState<AppStore.Flux.Parts.Message.MessageState>>();
        var writing = services.GetRequiredService<IState<WritingState>>();
        foreach (var state in new IStateChangedNotifier[] { tree, panes, message, writing })
        {
            state.StateChanged += (_, _) => this.See(tree.Value.Tree, panes.Value.Of(PaneId.Left), message.Value.Shown is not null, writing.Value);
        }

        return app;
    }

    private void See(Tree tree, PaneState pane, bool message, WritingState writing) => this.seen.Add(
        $"shown {tree.Shows(new("b"))}, ticked {!pane.Ticked.IsEmpty}, message {message}, writing {writing.Draft is not null}");
}
