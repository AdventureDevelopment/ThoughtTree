using System.Reflection;
using System.Text.RegularExpressions;
using ThoughtTree.Architecture.Rules.Support;
using static ThoughtTree.Architecture.Rules.Support.SourceArchitecture;
using static ThoughtTree.Architecture.Rules.Support.SourceProjects;

namespace ThoughtTree.Architecture.Rules.Dependencies;

[Trait("Intent", "Secure")]
[Trait("ADR", "ADR-053")]
public sealed partial class SliceRules
{
    private const string StateMark = "FeatureStateAttribute";

    private const string ReducerMark = "ReducerMethodAttribute";

    private const string ListenerMark = "EffectMethodAttribute";

    private static readonly Type[] TypesOfTheCore = Load(TrialAppProject).GetTypes();

    private static readonly HashSet<string> Listeners = [.. TypesOfTheCore.Where(type => HasMethodWith(type, ListenerMark)).Select(type => type.FullName!)];

    [Fact]
    public void A_state_only_calculates()
    {
        var states = TypesOfTheCore.Where(IsState).Select(type => type.FullName!).ToHashSet();
        var uses = Instance.Types.Where(type => states.Contains(type.FullName.Split('+')[0]))
            .Select(type => (type.FullName, type.Dependencies.Select(dependency => dependency.Target.FullName))).ToList();

        uses.Count.ShouldBeGreaterThanOrEqualTo(states.Count);
        states.ShouldNotBeEmpty();
        BreachesIn(uses).ShouldBeEmpty("a state takes an event and gives the next state; listeners, ports and the clock belong to listeners");
    }

    [Fact]
    public void Only_a_state_takes_events_into_itself() =>
        TypesOfTheCore.Where(type => HasMethodWith(type, ReducerMark) && !IsState(type)).Select(type => type.FullName)
            .ShouldBeEmpty("each state has one owner, the state itself");

    [Theory]
    [InlineData(TrialAppProject + ".Core.IOpenTree", 1)]
    [InlineData(TrialAppProject + ".Core.LineListener", 1)]
    [InlineData("Fluxor.IDispatcher", 1)]
    [InlineData("Fluxor.IState`1", 1)]
    [InlineData("System.TimeProvider", 1)]
    [InlineData(TrialAppProject + ".Core.Line", 0)]
    [InlineData("System.Collections.Immutable.ImmutableList`1", 0)]
    public void Planted_reaches_of_a_state_are_found(string used, int expected) =>
        BreachesIn([(TrialAppProject + ".Core.OpenLine", [used])]).Count().ShouldBe(expected);

    private static IEnumerable<string> BreachesIn(IEnumerable<(string Type, IEnumerable<string> Used)> uses) =>
        uses.SelectMany(use => use.Used.Distinct().Where(used => Listeners.Contains(used) || OutsideWorld().IsMatch(used)).Select(used => $"{use.Type} uses {used}"));

    private static bool IsState(Type type) => type.GetCustomAttributes().Any(attribute => attribute.GetType().Name == StateMark);

    private static bool HasMethodWith(Type type, string mark) =>
        type.GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static)
            .Any(method => method.GetCustomAttributes().Any(attribute => attribute.GetType().Name == mark));

    [GeneratedRegex(@"^(ThoughtTree\.Client\.Trial\.App\.([\w.]+\.)?I[A-Z]\w*|Fluxor\.I(State|Dispatcher|Store)(`1)?(<.*)?|System\.TimeProvider)$")]
    private static partial Regex OutsideWorld();
}
