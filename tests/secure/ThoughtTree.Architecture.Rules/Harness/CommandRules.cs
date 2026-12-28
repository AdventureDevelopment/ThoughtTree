using System.Reflection;
using ThoughtTree.Client.App.General;
using static ThoughtTree.Architecture.Rules.Support.SourceArchitecture;
using static ThoughtTree.Architecture.Rules.Support.SourceProjects;

namespace ThoughtTree.Architecture.Rules.Harness;

[Trait("Intent", "Secure")]
[Trait("ADR", "ADR-051")]
public sealed class CommandRules
{
    private const string ListenerName = "WaitingListener`1";

    [Fact]
    public void Every_command_a_component_can_give_names_itself_for_the_log()
    {
        var heard = HeardIn(Load(ClientAppProject)).ToList();

        heard.ShouldNotBeEmpty();
        heard.Where(IsASilentCommand).Select(command => command.Name).ShouldBeEmpty($"let the command fill {nameof(IUserCommand)}, or keep it internal so that no component can give it (ADR-051)");
    }

    [Fact]
    public void Silent_commands_are_found() => HeardIn(typeof(CommandRules).Assembly).Where(IsASilentCommand).ShouldBe([typeof(SilentCommand), typeof(SilentSlowCommand)]);

    private static IEnumerable<Type> HeardIn(Assembly assembly) => assembly.GetTypes().Where(type => !type.IsAbstract).SelectMany(HeardBy);

    private static IEnumerable<Type> HeardBy(Type type) =>
        type.BaseType is { } parent ? (parent.Name == ListenerName ? parent.GetGenericArguments() : HeardBy(parent)) : [];

    private static bool IsASilentCommand(Type heard) => heard.IsVisible && !heard.IsAssignableTo(typeof(IAppEvent)) && !heard.IsAssignableTo(typeof(IUserCommand));

    public sealed record SilentCommand;

    public sealed record SilentSlowCommand;

    public sealed record NamedCommand(CommandName Name) : IUserCommand;

    public sealed record SomethingHappened : IAppEvent;

    internal sealed record InnerCommand;

    private abstract class Listener<THeard> : WaitingListener<THeard>;

    private abstract class WaitingListener<THeard>
    {
        public abstract void Hear(THeard heard);
    }

    private sealed class HearingSilence : Listener<SilentCommand>
    {
        public override void Hear(SilentCommand heard) => ArgumentNullException.ThrowIfNull(heard);
    }

    private sealed class HearingSilenceSlowly : WaitingListener<SilentSlowCommand>
    {
        public override void Hear(SilentSlowCommand heard) => ArgumentNullException.ThrowIfNull(heard);
    }

    private sealed class HearingAName : Listener<NamedCommand>
    {
        public override void Hear(NamedCommand heard) => ArgumentNullException.ThrowIfNull(heard);
    }

    private sealed class HearingAnEvent : Listener<SomethingHappened>
    {
        public override void Hear(SomethingHappened heard) => ArgumentNullException.ThrowIfNull(heard);
    }

    private sealed class HearingTheInside : Listener<InnerCommand>
    {
        public override void Hear(InnerCommand heard) => ArgumentNullException.ThrowIfNull(heard);
    }
}
