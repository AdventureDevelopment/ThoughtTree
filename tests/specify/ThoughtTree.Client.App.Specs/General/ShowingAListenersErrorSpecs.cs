using Fluxor;
using LambdaTale;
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
            .x(() =>
            {
                var clock = new SpecClock();
                app = new SpecApp(clock, new TreeStart(IndentedTree.Parse(""), new TitleText("Inbox")), SpecLog.NotKept(clock), new FakeReadableFiles(), new FailingFeature());
            });

        "When the command is given"
            .x(() => shown = Record.Exception(() => app.Give(new Fail())));

        "Then its error shows, not only later or elsewhere"
            .x(() => shown.ShouldBeOfType<FeatureFailedException>());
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
}
