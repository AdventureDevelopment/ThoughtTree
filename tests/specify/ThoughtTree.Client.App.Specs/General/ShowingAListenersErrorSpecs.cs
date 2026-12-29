using Fluxor;
using LambdaTale;
using Microsoft.Extensions.DependencyInjection;
using ThoughtTree.Client.App.General;
using ThoughtTree.Client.App.Outline;
using ThoughtTree.Client.App.Specs.Support;
using ThoughtTree.Testing;
using ThoughtTree.Testing.Diagnostics;
using ThoughtTree.Testing.Outline;

namespace ThoughtTree.Client.App.Specs.General;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-041")]
public sealed class ShowingAListenersErrorSpecs
{
    [Scenario]
    public void An_error_in_a_feature_shows_at_once_where_the_command_was_given()
    {
        SpecApp app = default!;
        Exception? shown = null;

        "Given an app with a feature that fails when it hears its command"
            .x(() => app = AppWith(new FailingFeature()));

        "When the command is given"
            .x(() => shown = Record.Exception(() => app.Give(new Fail())));

        "Then its error shows, not only later or elsewhere"
            .x(() => shown.ShouldBeOfType<FeatureFailedException>());
    }

    [Scenario]
    public void An_error_in_a_feature_that_waited_shows_when_its_wait_ends()
    {
        var waited = new TaskCompletionSource();
        SpecApp app = default!;
        Exception? shown = null;

        "Given an app with a feature that heard its command, waits and will then fail"
            .x(() =>
            {
                app = AppWith(new FeatureFailingAfter(waited.Task));
                InPlace.Run(() => app.Give(new Fail()));
            });

        "When its wait ends"
            .x(() => shown = Record.Exception(() =>
            {
                InPlace.Run(waited.SetResult);
                app.ThrowWhatAListenerThrew();
            }));

        "Then its error shows"
            .x(() => shown.ShouldBeOfType<FeatureFailedException>());
    }

    private static SpecApp AppWith(IAppPart feature)
    {
        var clock = new SpecClock();
        return new SpecApp(clock, new TreeStart(IndentedTree.Parse(""), new TitleText("Inbox")), SpecLog.NotKept(clock), new FakeReadableFiles(), feature);
    }

    private sealed record Fail;

    private sealed class FeatureFailedException : Exception;

    private sealed class FailingFeature : IAppPart
    {
        public void Register(PartsRegistry parts) => parts.Hears(typeof(Failing));
    }

    private sealed class Failing : Listener<Fail>
    {
        public Failing(ListenerErrors errors)
            : base(errors)
        {
        }

        protected override void Hear(Fail heard, IDispatcher appStore) => throw new FeatureFailedException();
    }

    private sealed class FeatureFailingAfter(Task wait) : IAppPart
    {
        private readonly Task wait = wait;

        public void Register(PartsRegistry parts) => parts.Hears(typeof(FailingAfterItsWait)).Services.AddSingleton(this.wait);
    }

    private sealed class FailingAfterItsWait : WaitingListener<Fail>
    {
        private readonly Task wait;

        public FailingAfterItsWait(Task wait, ListenerErrors errors)
            : base(errors) => this.wait = wait;

        protected override async Task HearAsync(Fail heard, IDispatcher appStore)
        {
            await this.wait;
            throw new FeatureFailedException();
        }
    }
}
