using AppStore.Flux;
using AppStore.Flux.Parts.Bar;
using AppStore.Flux.Parts.Message;
using AppStore.Shared;
using AppStore.Shared.States;
using AppStore.Shared.Tree;
using Fluxor;
using Microsoft.Extensions.DependencyInjection;
using Shouldly;
using Xunit;

namespace AppStore.Tests;

/// What only the Fluxor version does since features and parts do not know each other.
public sealed class StricterRule
{
    private readonly Device device = new();
    private readonly IRunningApp app;
    private readonly CommandBar bar;
    private readonly IState<MessageState> message;

    public StricterRule()
    {
        SynchronizationContext.SetSynchronizationContext(null);
        this.device.Seed(new Created(new("seed"), new("b"), "Travel", null));
        var services = new ServiceCollection().AddFluxVersion(_ => this.device.Ports()).BuildServiceProvider().CreateScope().ServiceProvider;
        this.app = services.GetRequiredService<IRunningApp>();
        this.bar = services.GetRequiredService<CommandBar>();
        this.message = services.GetRequiredService<IState<MessageState>>();
        this.app.Start().IsCompletedSuccessfully.ShouldBeTrue();
    }

    [Fact]
    public void The_bar_offers_archive_only_when_something_is_ticked()
    {
        this.bar.ForItems(PaneId.Left).Single().Available.ShouldBeFalse();
        this.app.User.Tick(PaneId.Left, new("b"));

        this.bar.ForItems(PaneId.Left).Single().Available.ShouldBeTrue();
        this.bar.ForItems(PaneId.Right).Single().Available.ShouldBeFalse();
    }

    [Fact]
    public void The_bar_offers_no_second_import_while_one_runs()
    {
        this.app.User.StartImport();
        this.bar.ForTheApp().Single().Available.ShouldBeFalse();
        this.app.User.AnswerImport(false);

        this.bar.ForTheApp().Single().Available.ShouldBeTrue();
    }

    [Fact]
    public void An_import_says_so_and_offers_no_undo()
    {
        this.app.User.StartImport();
        this.app.User.AnswerImport(true);

        this.app.View.Message.ShouldBe("Imported 5,000 thoughts");
        this.message.Value.Shown!.Undo.ShouldBeNull();
    }
}
