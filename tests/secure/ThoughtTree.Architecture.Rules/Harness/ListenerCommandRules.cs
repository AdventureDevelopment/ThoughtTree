using System.Reflection;
using System.Text.RegularExpressions;
using ArchUnitNET.Domain.Dependencies;
using Fluxor;
using ThoughtTree.Architecture.Rules.Support;
using ThoughtTree.Client.App.General;
using static ThoughtTree.Architecture.Rules.Support.SourceArchitecture;
using static ThoughtTree.Architecture.Rules.Support.SourceProjects;

namespace ThoughtTree.Architecture.Rules.Harness;

[Trait("Intent", "Secure")]
[Trait("ADR", "ADR-051")]
public sealed partial class ListenerCommandRules
{
    [Fact]
    public void No_listener_gives_a_command_of_the_user() =>
        new[] { ClientAppProject, ClientProject }.SelectMany(project => GivingIn(Load(project), SourceArchitecture.Instance))
            .ShouldBeEmpty($"a listener tells what happened by an event; the log writes every {nameof(IUserCommand)} down as something the user did (ADR-051)");

    [Fact]
    public void A_listener_that_gives_a_command_of_the_user_is_found() =>
        GivingIn(typeof(ListenerCommandRules).Assembly, ArchitectureOf(typeof(ListenerCommandRules).Assembly))
            .ShouldBe([nameof(MakingOne), nameof(TakingOneFromAList), nameof(MakingOneAfterAWait), nameof(AskingAMenuForOne)], ignoreOrder: true);

    private static IEnumerable<string> GivingIn(Assembly assembly, ArchUnitNET.Domain.Architecture architecture) =>
        assembly.GetTypes().Where(type => !type.IsAbstract && HeardBy(type) is not null).Where(listener => CommandsKnownTo(listener, architecture).Any(command => command != HeardBy(listener)!.FullName)).Select(listener => listener.Name);

    private static Type? HeardBy(Type? type) =>
        type is null ? null : type.IsGenericType && type.GetGenericTypeDefinition() == typeof(Effect<>) ? type.GetGenericArguments()[0] : HeardBy(type.BaseType);

    private static IEnumerable<string> CommandsKnownTo(Type listener, ArchUnitNET.Domain.Architecture architecture) =>
        architecture.Types.Where(type => type.FullName == listener.FullName || type.FullName.StartsWith(listener.FullName + "+", StringComparison.Ordinal))
            .SelectMany(type => type.Dependencies).SelectMany(NamesIn).Where(CommandNames(listener.Assembly).Contains);

    private static IEnumerable<string> NamesIn(ITypeDependency dependency) =>
        dependency is IMemberTypeDependency called ? [dependency.Target.FullName, .. TypeName().Matches(CalledMemberOf(called)).Select(name => name.Value)] : [dependency.Target.FullName];

    private static string CalledMemberOf(IMemberTypeDependency dependency) => dependency is MethodCallDependency call ? call.TargetMember.FullName.Replace('/', '+') : "";

    [GeneratedRegex(@"[A-Za-z_][\w.+/`]*")]
    private static partial Regex TypeName();

    private static HashSet<string> CommandNames(Assembly assembly) =>
        [.. assembly.GetTypes().Concat(typeof(IUserCommand).Assembly.GetTypes()).Where(type => type.IsAssignableTo(typeof(IUserCommand))).Select(type => type.FullName!)];

    public sealed record Planted(CommandName Name) : IUserCommand;

    public sealed record Happened;

    private static class Plants
    {
        public static Planted One { get; } = new(CommandName.Empty);
    }

    private sealed class MakingOne : Effect<Happened>
    {
        public override Task HandleAsync(Happened action, IDispatcher dispatcher)
        {
            dispatcher.Dispatch(new Planted(CommandName.Empty));
            return Task.CompletedTask;
        }
    }

    private sealed class TakingOneFromAList : Effect<Happened>
    {
        public override Task HandleAsync(Happened action, IDispatcher dispatcher)
        {
            dispatcher.Dispatch(Plants.One);
            return Task.CompletedTask;
        }
    }

    private sealed class MakingOneAfterAWait : Effect<Happened>
    {
        public override async Task HandleAsync(Happened action, IDispatcher dispatcher)
        {
            await Task.CompletedTask;
            dispatcher.Dispatch(new Planted(CommandName.Empty));
        }
    }

    private sealed class AskingAMenuForOne : Effect<Happened>
    {
        private readonly IItemCommands commands;

        public AskingAMenuForOne(IItemCommands commands) => this.commands = commands;

        public override Task HandleAsync(Happened action, IDispatcher dispatcher)
        {
            foreach (IUserCommand command in this.commands.AvailableFor(null!))
            {
                dispatcher.Dispatch(command);
            }

            return Task.CompletedTask;
        }
    }

    private sealed class HearingOne : Effect<Planted>
    {
        public override Task HandleAsync(Planted action, IDispatcher dispatcher)
        {
            dispatcher.Dispatch(new Happened());
            return Task.CompletedTask;
        }
    }
}
