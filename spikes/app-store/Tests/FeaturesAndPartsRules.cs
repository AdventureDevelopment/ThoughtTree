using System.Text.RegularExpressions;
using AppStore.Flux.General;
using ArchUnitNET.Domain;
using ArchUnitNET.Loader;
using Shouldly;
using Xunit;

namespace AppStore.Tests
{
    /// The stricter rule: features and cross-cutting parts do not know each other. Fluxor version only.
    public sealed class FeaturesAndPartsRules
    {
        private static readonly Architecture Built = new ArchLoader()
            .LoadAssemblies(typeof(AppSetup).Assembly, typeof(FluxShell.Root).Assembly, typeof(Shared.Ports).Assembly, typeof(FeaturesAndPartsRules).Assembly)
            .Build();

        private static readonly Regex Owned = new(@"^AppStore\.(?:Flux|FluxShell|Shared|Planted\w*)\.(?<kind>Features|Parts)\.(?<name>\w+)");

        [Fact]
        public void Features_and_parts_do_not_know_each_other() => Breaches("AppStore.Flux", "AppStore.FluxShell", "AppStore.Shared").ShouldBeEmpty();

        [Fact]
        public void Whoever_is_neither_knows_neither() => Outsiders("AppStore.Flux", "AppStore.FluxShell", "AppStore.Shared").ShouldBeEmpty();

        [Fact]
        public void The_list_of_entries_knows_entries_only() => Uses("AppStore.FluxShell")
            .Where(use => use.From == "AppStore.FluxShell.AppEntries" && Owned.IsMatch(use.To) && !use.To.EndsWith("Entry"))
            .ShouldBeEmpty();

        [Fact]
        public void No_component_works_from_two_states() => SeveralStates(typeof(FluxShell.Root).Assembly).ShouldBeEmpty();

        /// The one exception: a place has to look up what fills it.
        [Fact]
        public void Only_a_place_fetches_without_being_smart() => Fetching(typeof(FluxShell.Root).Assembly).ShouldBe(["Place"]);

        [Theory]
        [InlineData("PlantedFeatureKnowsPart")]
        [InlineData("PlantedFeatureInjectsPartState")]
        [InlineData("PlantedPartKnowsFeature")]
        [InlineData("PlantedFeatureKnowsFeature")]
        [InlineData("PlantedDisplayReadsPart")]
        public void The_check_finds_a_planted_breach(string planted) => Breaches($"AppStore.{planted}").ShouldNotBeEmpty();

        [Theory]
        [InlineData("PlantedPlaceKnowsPart")]
        [InlineData("PlantedPlaceKnowsFeature")]
        public void The_check_finds_a_planted_place_that_knows_its_filling(string planted) => Outsiders($"AppStore.{planted}").ShouldNotBeEmpty();

        [Fact]
        public void The_check_finds_a_planted_component_with_two_states() =>
            SeveralStates(typeof(FeaturesAndPartsRules).Assembly).ShouldBe(["TwoStates"]);

        private static List<string> Breaches(params string[] namespaces) =>
        [
            .. Uses(namespaces).Where(use => IsBreach(Owned.Match(use.From), Owned.Match(use.To))).Select(use => $"{use.From} -> {use.To}"),
        ];

        private static bool IsBreach(Match from, Match to) =>
            from.Success && to.Success
            && !(from.Groups["kind"].Value == "Parts" && to.Groups["kind"].Value == "Parts")
            && (from.Groups["kind"].Value, from.Groups["name"].Value) != (to.Groups["kind"].Value, to.Groups["name"].Value);

        /// Places, general things and the root. The list of entries is checked on its own; the harness and the own store's board are no part of this app.
        private static List<string> Outsiders(params string[] namespaces) =>
        [
            .. Uses(namespaces)
                .Where(use => !Owned.IsMatch(use.From) && Owned.IsMatch(use.To))
                .Where(use => !Regex.IsMatch(use.From, @"^AppStore\.(FluxShell\.AppEntries|Flux(Shell)?\.Harness\.|Shared\.Display\.)"))
                .Select(use => $"{use.From} -> {use.To}"),
        ];

        private static List<string> SeveralStates(System.Reflection.Assembly assembly) =>
        [
            .. Components(assembly)
                .Where(component => Injected(component).Count(property => property.PropertyType.IsAssignableTo(typeof(Fluxor.IStateChangedNotifier))) > 1)
                .Select(component => component.Name),
        ];

        private static List<string> Fetching(System.Reflection.Assembly assembly) =>
        [
            .. Components(assembly)
                .Where(component => !component.IsAssignableTo(typeof(Fluxor.Blazor.Web.Components.FluxorComponent)) && component.Namespace?.EndsWith("Harness") != true)
                .Where(component => Injected(component).Any())
                .Select(component => component.Name),
        ];

        private static IEnumerable<System.Type> Components(System.Reflection.Assembly assembly) =>
            assembly.GetTypes().Where(type => type.IsAssignableTo(typeof(Microsoft.AspNetCore.Components.ComponentBase)));

        private static IEnumerable<System.Reflection.PropertyInfo> Injected(System.Type component) =>
            component.GetProperties(System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic)
                .Where(property => property.DeclaringType == component && property.IsDefined(typeof(Microsoft.AspNetCore.Components.InjectAttribute), false));

        private static List<(string From, string To)> Uses(params string[] namespaces)
        {
            var types = Built.Types.Where(type => namespaces.Any(name => type.FullName.StartsWith(name + "."))).ToList();
            types.ShouldNotBeEmpty();
            return [.. types
                .SelectMany(type => type.Dependencies.SelectMany(dependency => dependency.TargetGenericArguments
                    .Select(argument => argument.Type.FullName)
                    .Append(dependency.Target.FullName)
                    .Select(target => (From: type.FullName, To: target))))
                .Distinct()];
        }
    }
}

namespace AppStore.PlantedFeatureKnowsPart.Features.One
{
    public sealed class Feature
    {
        public async Task<string> Later()
        {
            await Task.Yield();
            return new Parts.Two.Part().ToString()!;
        }
    }
}

namespace AppStore.PlantedFeatureKnowsPart.Parts.Two
{
    public sealed class Part;
}

namespace AppStore.PlantedFeatureInjectsPartState.Features.One
{
    public sealed class FeatureEffects(Fluxor.IState<Parts.Two.PartState> state)
    {
        private readonly Fluxor.IState<Parts.Two.PartState> state = state;

        public override string ToString() => this.state.ToString()!;
    }
}

namespace AppStore.PlantedFeatureInjectsPartState.Parts.Two
{
    public sealed class PartState;
}

namespace AppStore.PlantedPartKnowsFeature.Parts.One
{
    public sealed class Part
    {
        public bool Asks(object other) => other is Features.Two.Feature;
    }
}

namespace AppStore.PlantedPartKnowsFeature.Features.Two
{
    public sealed class Feature;
}

namespace AppStore.PlantedFeatureKnowsFeature.Features.One
{
    public sealed class Feature
    {
        public object Makes() => new Two.Other();
    }
}

namespace AppStore.PlantedFeatureKnowsFeature.Features.Two
{
    public sealed class Other;
}

namespace AppStore.PlantedDisplayReadsPart.Features.One
{
    public static class RowsDisplay
    {
        public static string Of(Parts.Two.PartState state) => state.ToString()!;
    }
}

namespace AppStore.PlantedDisplayReadsPart.Parts.Two
{
    public sealed class PartState;
}

namespace AppStore.PlantedPlaceKnowsPart.Places
{
    public sealed class PlantedPlace
    {
        public System.Type Fills() => typeof(Parts.Two.Part);
    }
}

namespace AppStore.PlantedPlaceKnowsPart.Parts.Two
{
    public sealed class Part;
}

namespace AppStore.PlantedPlaceKnowsFeature.Places
{
    public sealed class PlantedPlace
    {
        public object Fills() => new Features.Two.Feature();
    }
}

namespace AppStore.PlantedPlaceKnowsFeature.Features.Two
{
    public sealed class Feature;
}

namespace AppStore.PlantedComponent
{
    public sealed class TwoStates : Microsoft.AspNetCore.Components.ComponentBase
    {
        [Microsoft.AspNetCore.Components.Inject]
        public Fluxor.IState<string> One { get; set; } = default!;

        [Microsoft.AspNetCore.Components.Inject]
        public Fluxor.IStateSelection<string, int> Two { get; set; } = default!;
    }
}
