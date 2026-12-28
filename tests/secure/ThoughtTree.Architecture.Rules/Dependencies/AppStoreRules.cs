using System.Reflection;
using Fluxor;
using Fluxor.Blazor.Web.Components;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using ThoughtTree.Architecture.Rules.Support;
using static ThoughtTree.Architecture.Rules.Support.SourceArchitecture;
using static ThoughtTree.Architecture.Rules.Support.SourceProjects;

namespace ThoughtTree.Architecture.Rules.Dependencies;

[Trait("Intent", "Secure")]
[Trait("ADR", "ADR-041")]
public sealed class AppStoreRules
{
    private const string FetchingComponents = "eng/fetching-components.txt";

    private const BindingFlags Declared = BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;

    [Fact]
    public void A_slice_only_calculates()
    {
        var slices = SlicesIn(Load(ClientAppProject)).ToList();

        slices.ShouldNotBeEmpty();
        slices.SelectMany(WaysOutOf).ShouldBeEmpty("a slice takes events and hands back its state; side effects happen in listeners");
    }

    [Fact]
    public void No_component_can_put_back_a_state()
    {
        var components = ComponentsIn(Load(ClientProject)).ToList();

        components.ShouldNotBeEmpty();
        components.SelectMany(KeysToTheStoreIn).ShouldBeEmpty("a component gives commands and reads a display; with the store it could put back an earlier state");
    }

    [Fact]
    public void A_component_without_the_smart_marker_fetches_only_its_texts()
    {
        var listed = Repository.ListedLines(FetchingComponents).ToHashSet(StringComparer.Ordinal);

        ComponentsIn(Load(ClientProject)).Where(FetchesUnmarked).Select(component => component.Name).Where(component => !listed.Contains(component))
            .ShouldBeEmpty($"derive a component that needs the app store from {nameof(FluxorComponent)} and hand every other one its values; {FetchingComponents} only gets shorter");
    }

    [Fact]
    public void Every_listed_component_still_fetches()
    {
        var fetching = ComponentsIn(Load(ClientProject)).Where(FetchesUnmarked).Select(component => component.Name).ToHashSet(StringComparer.Ordinal);

        Repository.ListedLines(FetchingComponents).Where(component => !fetching.Contains(component)).ShouldBeEmpty($"remove settled components from {FetchingComponents}");
    }

    [Fact]
    public void Unmarked_components_that_fetch_are_found() =>
        ComponentsIn(typeof(AppStoreRules).Assembly).Where(FetchesUnmarked).Select(component => component.Name)
            .ShouldBe([nameof(StoreHolder), nameof(FeatureHolder), nameof(DispatcherHolder)], ignoreOrder: true);

    [Fact]
    public void Slices_with_a_way_out_are_found() =>
        SlicesIn(typeof(AppStoreRules).Assembly).SelectMany(WaysOutOf).ShouldBe([nameof(DispatchingSlice), nameof(WaitingSlice)], ignoreOrder: true);

    [Fact]
    public void Components_with_a_key_to_the_store_are_found() =>
        ComponentsIn(typeof(AppStoreRules).Assembly).SelectMany(KeysToTheStoreIn).ShouldBe([nameof(StoreHolder), nameof(FeatureHolder)], ignoreOrder: true);

    private static IEnumerable<Type> SlicesIn(Assembly assembly) => assembly.GetTypes().Where(type => !type.IsAbstract && type.IsAssignableTo(typeof(IFeature)));

    private static IEnumerable<Type> ComponentsIn(Assembly assembly) => assembly.GetTypes().Where(type => type.IsAssignableTo(typeof(IComponent)));

    private static IEnumerable<string> WaysOutOf(Type slice)
    {
        var handed = slice.GetConstructors(Declared).SelectMany(constructor => constructor.GetParameters()).Select(parameter => parameter.ParameterType)
            .Concat(slice.GetMethods(Declared).SelectMany(method => method.GetParameters()).Select(parameter => parameter.ParameterType).Where(type => type == typeof(IDispatcher)))
            .Concat(slice.GetFields(Declared).Select(field => field.FieldType))
            .Concat(slice.GetMethods(Declared).Select(method => method.ReturnType).Where(type => type.IsAssignableTo(typeof(Task))));
        return handed.Any() ? [slice.Name] : [];
    }

    private static IEnumerable<string> KeysToTheStoreIn(Type component) =>
        component.GetProperties(Declared).Where(property => property.IsDefined(typeof(InjectAttribute)) && IsAKeyToTheStore(property.PropertyType)).Select(_ => component.Name);

    private static bool FetchesUnmarked(Type component) =>
        !component.IsAssignableTo(typeof(FluxorComponent)) && component.GetProperties(Declared).Any(property => property.IsDefined(typeof(InjectAttribute)) && !property.PropertyType.IsAssignableTo(typeof(IStringLocalizer)));

    private static bool IsAKeyToTheStore(Type type) => type.IsAssignableTo(typeof(IStore)) || type.IsAssignableTo(typeof(IFeature));

    private sealed record Nothing;

    private abstract class PlantedSlice : Feature<Nothing>
    {
        public override string GetName() => nameof(PlantedSlice);

        protected override Nothing GetInitialState() => new();
    }

    private sealed class CalculatingSlice : PlantedSlice
    {
        [ReducerMethod]
        public static Nothing On(Nothing state, string happened) => state;
    }

    private sealed class DispatchingSlice(IDispatcher dispatcher) : PlantedSlice
    {
        private readonly IDispatcher dispatcher = dispatcher;

        public void Tell() => this.dispatcher.Dispatch(this);
    }

    private sealed class WaitingSlice : PlantedSlice
    {
        public static Task<Nothing> Save(Nothing state) => Task.FromResult(state);
    }

    private sealed class StoreHolder : ComponentBase
    {
        [Inject]
        private IStore Store { get; set; } = default!;
    }

    private sealed class FeatureHolder : ComponentBase
    {
        [Inject]
        private IFeature<Nothing> Feature { get; set; } = default!;
    }

    private sealed class DispatcherHolder : ComponentBase
    {
        [Inject]
        private IDispatcher Dispatcher { get; set; } = default!;
    }

    private sealed class MarkedHolder : FluxorComponent
    {
        [Inject]
        private IDispatcher Dispatcher { get; set; } = default!;
    }

    private sealed class TextReader : ComponentBase
    {
        [Inject]
        private IStringLocalizer<Nothing> Texts { get; set; } = default!;
    }
}
