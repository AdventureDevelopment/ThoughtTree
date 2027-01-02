using System.Reflection;
using System.Reflection.Emit;
using ArchUnitNET.Domain;
using ThoughtTree.Architecture.Rules.Dependencies.Ponds;
using ThoughtTree.Architecture.Rules.Support;
using ThoughtTree.Client;

namespace ThoughtTree.Architecture.Rules.Dependencies;

[Trait("Intent", "Secure")]
public sealed class KeptStateRules
{
    private const string OwnTypes = "ThoughtTree.";

    private static readonly HashSet<string> NamesOfEvents =
        SourceProjects.All.Select(SourceArchitecture.Load).SelectMany(assembly => assembly.GetTypes()).Where(type => KeptStates.KindsOfEvents.Any(type.IsAssignableTo)).Select(type => type.FullName!).ToHashSet(StringComparer.Ordinal);

    private static readonly string[] WaysOut =
        ["System.IO.", "System.Net.", "System.Threading.", "System.Diagnostics.", "System.Console", "System.Environment", "System.Random", "System.TimeProvider", "Microsoft.", "Fluxor."];

    [Fact]
    [Trait("ADR", "ADR-111")]
    public void A_state_hears_one_kind_of_event() =>
        StatesThatHearTwoKinds(KeptStates.In(Features.AddTo))
            .ShouldBeEmpty("ADR-111: a state that hears the event log starts over from it, and what happened on the screen is not in there; keep two states");

    [Fact]
    [Trait("ADR", "ADR-111")]
    public void A_state_that_hears_two_kinds_is_found() =>
        StatesThatHearTwoKinds(KeptStates.In(PlantedPonds.AddTo)).ShouldBe([nameof(KeptTwice)]);

    [Fact]
    [Trait("ADR", "ADR-110")]
    public void No_event_is_of_two_kinds() =>
        SourceProjects.All.Select(SourceArchitecture.Load).SelectMany(assembly => assembly.GetTypes()).Where(IsOfTwoKinds).Select(type => type.Name)
            .ShouldBeEmpty("ADR-110: what happened on the screen never enters the event log");

    [Fact]
    [Trait("ADR", "ADR-110")]
    public void An_event_of_two_kinds_is_found() => IsOfTwoKinds(EventOfEveryKind()).ShouldBeTrue();

    [Fact]
    [Trait("ADR", "ADR-110")]
    public void A_kept_state_only_calculates()
    {
        var kept = KeptStates.In(Features.AddTo);

        kept.ShouldNotBeEmpty();
        WaysOutOf(kept, SourceArchitecture.Instance).ShouldBeEmpty("ADR-110: a state that takes an event reaches no port, no clock, no file and no store, also not through a helper");
    }

    [Fact]
    [Trait("ADR", "ADR-110")]
    public void A_kept_state_with_a_way_out_is_found() =>
        WaysOutOf(KeptStates.In(PlantedPonds.AddTo), PlantedArchitecture.Load()).Select(way => way.State).Distinct()
            .ShouldBe([nameof(Waiting), nameof(AskingAPort), nameof(ReadingTheClock), nameof(ReachingThroughAHelper)], ignoreOrder: true);

    private static IEnumerable<string> StatesThatHearTwoKinds(IReadOnlyList<(Type State, Type Kind)> kept) =>
        kept.GroupBy(one => one.State).Where(state => state.Select(one => one.Kind).Distinct().Count() > 1).Select(state => state.Key.Name);

    private static bool IsOfTwoKinds(Type type) => KeptStates.KindsOfEvents.Count(type.IsAssignableTo) > 1;

    private static Type EventOfEveryKind()
    {
        var planted = AssemblyBuilder.DefineDynamicAssembly(new AssemblyName("Planted"), AssemblyBuilderAccess.Run).DefineDynamicModule("Planted")
            .DefineType("OfEveryKind", TypeAttributes.Abstract, KeptStates.KindsOfEvents.Single(kind => kind.IsClass), KeptStates.KindsOfEvents.Where(kind => kind.IsInterface).ToArray());
        planted.DefineConstructor(MethodAttributes.Private, CallingConventions.Standard, []).GetILGenerator().Emit(OpCodes.Ret);
        return planted.CreateType();
    }

    private static IEnumerable<(string State, string Way)> WaysOutOf(IReadOnlyList<(Type State, Type Kind)> kept, ArchUnitNET.Domain.Architecture architecture)
    {
        var types = architecture.Types.GroupBy(type => type.FullName).ToDictionary(named => named.Key, named => named.First());
        return kept.Select(one => one.State).Distinct().SelectMany(state => ReachedFrom(types[state.FullName!], types).Where(IsAWayOut).Select(way => (state.Name, way.FullName)));
    }

    private static IEnumerable<IType> ReachedFrom(IType state, Dictionary<string, IType> types)
    {
        var reached = new HashSet<string>([state.FullName]);
        var waiting = new Queue<IType>([state]);
        while (waiting.TryDequeue(out var type))
        {
            yield return type;
            foreach (var used in type.Dependencies.Select(dependency => dependency.Target).Where(used => reached.Add(used.FullName)))
            {
                waiting.Enqueue(types.GetValueOrDefault(used.FullName, used));
            }
        }
    }

    private static bool IsAWayOut(IType type) =>
        WaysOut.Any(way => type.FullName.StartsWith(way, StringComparison.Ordinal))
        || (type is Interface && type.FullName.StartsWith(OwnTypes, StringComparison.Ordinal) && !NamesOfEvents.Contains(type.FullName));
}
