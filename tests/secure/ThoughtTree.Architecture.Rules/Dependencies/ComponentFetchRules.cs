using System.Reflection;
using Fluxor.Blazor.Web.Components;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using static ThoughtTree.Architecture.Rules.Support.SourceArchitecture;
using static ThoughtTree.Architecture.Rules.Support.SourceProjects;

namespace ThoughtTree.Architecture.Rules.Dependencies;

[Trait("Intent", "Secure")]
[Trait("ADR", "ADR-041")]
public sealed class ComponentFetchRules
{
    [Fact]
    public void A_component_that_is_not_connected_fetches_only_its_texts()
    {
        var components = Load(TrialProject).GetTypes();

        components.ShouldContain(type => IsUnconnectedComponent(type));
        FetchedIn(components).ShouldBeEmpty("hand the value to the component, or derive it from FluxorComponent if it connects its feature");
    }

    [Fact]
    public void A_planted_fetch_is_found_and_texts_and_connected_components_pass() =>
        FetchedIn([typeof(Fetching), typeof(Speaking), typeof(Connected)]).ShouldBe([$"{nameof(Fetching)}.Clock"]);

    private static IEnumerable<string> FetchedIn(IEnumerable<Type> types) =>
        types.Where(IsUnconnectedComponent).SelectMany(type => type.GetProperties(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance)
            .Where(property => property.IsDefined(typeof(InjectAttribute)) && !IsTexts(property.PropertyType))
            .Select(property => $"{type.Name}.{property.Name}"));

    private static bool IsUnconnectedComponent(Type type) => type.IsAssignableTo(typeof(ComponentBase)) && !type.IsAssignableTo(typeof(FluxorComponent));

    private static bool IsTexts(Type type) => type.IsGenericType && type.GetGenericTypeDefinition() == typeof(IStringLocalizer<>);

    private sealed class Fetching : ComponentBase
    {
        [Inject]
        public TimeProvider Clock { get; set; } = default!;
    }

    private sealed class Speaking : ComponentBase
    {
        [Inject]
        public IStringLocalizer<Speaking> Texts { get; set; } = default!;
    }

    private sealed class Connected : FluxorComponent
    {
        [Inject]
        public TimeProvider Clock { get; set; } = default!;
    }
}
