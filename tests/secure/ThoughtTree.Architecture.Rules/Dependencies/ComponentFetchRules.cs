using System.Reflection;
using Fluxor;
using Fluxor.Blazor.Web.Components;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using ThoughtTree.Architecture.Rules.Support;
using static ThoughtTree.Architecture.Rules.Support.SourceProjects;

namespace ThoughtTree.Architecture.Rules.Dependencies;

[Trait("Intent", "Secure")]
public sealed class ComponentFetchRules
{
    private const string Breaches = "eng/client-breaches.txt";

    private const string NamedByHand = "by hand ";

    private const char BeforeTheReason = '#';

    private const BindingFlags AllDeclared = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;

    [Fact]
    [Trait("ADR", "ADR-110")]
    public void A_component_without_the_smart_marker_fetches_only_its_texts()
    {
        var listed = Repository.ListedLines(Breaches).ToHashSet(StringComparer.Ordinal);

        UnmarkedThatFetch(SourceArchitecture.Load(ClientProject)).Where(component => !listed.Contains(component))
            .ShouldBeEmpty($"ADR-110: hand a dumb component its values, or mark the one that connects the feature to its state; {Breaches} only gets shorter");
    }

    [Fact]
    [Trait("ADR", "ADR-110")]
    public void Every_listed_breach_is_still_there()
    {
        var fetching = UnmarkedThatFetch(SourceArchitecture.Load(ClientProject)).ToHashSet(StringComparer.Ordinal);
        var types = SourceArchitecture.Load(ClientAppProject).GetTypes().Select(type => type.Name).ToHashSet(StringComparer.Ordinal);

        Repository.ListedLines(Breaches).Where(line => IsNamedByHand(line) ? !types.Contains(TypeIn(line)) : !fetching.Contains(line))
            .ShouldBeEmpty($"remove what is settled from {Breaches}");
    }

    [Fact]
    [Trait("ADR", "ADR-110")]
    public void Unmarked_components_that_fetch_are_found() =>
        UnmarkedThatFetch(typeof(ComponentFetchRules).Assembly)
            .ShouldBe([nameof(Beds.StoreHolder), nameof(Beds.DispatcherHolder), nameof(Beds.FeatureHolder), nameof(Beds.HandedByTheConstructor), nameof(Beds.ProviderOwner)], ignoreOrder: true);

    [Fact]
    [Trait("ADR", "ADR-111")]
    public void No_component_reads_two_states() =>
        ReadersOfTwoStates(SourceArchitecture.Load(ClientProject))
            .ShouldBeEmpty("ADR-111: the second state can still be the old one; what is needed of it comes along with the event");

    [Fact]
    [Trait("ADR", "ADR-111")]
    public void A_component_that_reads_two_states_is_found() =>
        ReadersOfTwoStates(typeof(ComponentFetchRules).Assembly).ShouldBe([nameof(Beds.ReaderOfTwoStates)]);

    private static IEnumerable<string> UnmarkedThatFetch(Assembly assembly) =>
        ComponentsIn(assembly).Where(component => !component.IsAssignableTo(typeof(FluxorComponent)) && Fetches(component)).Select(component => component.Name);

    private static IEnumerable<string> ReadersOfTwoStates(Assembly assembly) =>
        ComponentsIn(assembly).Where(component => FetchedBy(component).Count(IsAState) > 1).Select(component => component.Name);

    private static IEnumerable<Type> ComponentsIn(Assembly assembly) => assembly.GetTypes().Where(type => type.IsAssignableTo(typeof(IComponent)));

    private static bool Fetches(Type component) => component.IsAssignableTo(typeof(OwningComponentBase)) || FetchedBy(component).Any(fetched => !BringsTexts(fetched));

    private static IEnumerable<Type> FetchedBy(Type component) =>
        component.GetProperties(AllDeclared).Where(property => property.IsDefined(typeof(InjectAttribute))).Select(property => property.PropertyType)
            .Concat(component.GetConstructors(AllDeclared).SelectMany(constructor => constructor.GetParameters()).Select(parameter => parameter.ParameterType));

    private static bool BringsTexts(Type type) => type.IsAssignableTo(typeof(IStringLocalizer)) || type == typeof(IStringLocalizerFactory);

    private static bool IsAState(Type type) => type.IsGenericType && type.GetGenericTypeDefinition() == typeof(IState<>);

    private static bool IsNamedByHand(string line) => line.StartsWith(NamedByHand, StringComparison.Ordinal);

    private static string TypeIn(string line) => line[NamedByHand.Length..].Split(BeforeTheReason)[0].Trim();
}
