using System.Text.RegularExpressions;
using AppStore.Flux;
using AppStore.Own;
using ArchUnitNET.Domain;
using ArchUnitNET.Domain.Extensions;
using ArchUnitNET.Loader;
using Shouldly;
using Xunit;

namespace AppStore.Tests
{
    /// The two rules of the picture as a check, for both versions, and proof that the check can fail.
    public sealed class PictureRules
    {
        private static readonly Architecture Built = new ArchLoader()
            .LoadAssemblies(typeof(OwnApp).Assembly, typeof(FluxSetup).Assembly, typeof(PictureRules).Assembly)
            .Build();

        [Theory]
        [InlineData("AppStore.Own")]
        [InlineData("AppStore.Flux")]
        public void No_feature_knows_another(string version) => FeaturesThatKnowAnother(version).ShouldBeEmpty();

        [Fact]
        public void The_own_store_names_nothing_but_events() =>
            Uses("AppStore.Own.Store", target => target.StartsWith("AppStore.") && !target.StartsWith("AppStore.Own.Store") && target != "AppStore.Shared.Events.IEvent").ShouldBeEmpty();

        [Theory]
        [InlineData("AppStore.Own.Slices")]
        [InlineData("AppStore.Flux.States")]
        public void A_slice_starts_no_command_and_has_no_side_effect(string slices) => Uses(slices, IsAWayOut).ShouldBeEmpty();

        [Fact]
        public void The_check_finds_a_feature_that_knows_another() => FeaturesThatKnowAnother("AppStore.Planted").ShouldNotBeEmpty();

        [Fact]
        public void The_check_finds_a_slice_that_reaches_the_tree_store() => Uses("AppStore.Planted.Slices", IsAWayOut).ShouldNotBeEmpty();

        [Fact]
        public void A_dumb_component_fetches_nothing_and_knows_no_command() => Fetching(typeof(AppStore.Components.Row).Assembly).ShouldBeEmpty();

        [Fact]
        public void The_check_finds_a_component_that_fetches() => Fetching(typeof(PictureRules).Assembly).ShouldNotBeEmpty();

        private static List<string> Fetching(System.Reflection.Assembly assembly) =>
            [.. assembly.GetTypes()
                .Where(type => type.IsAssignableTo(typeof(Microsoft.AspNetCore.Components.ComponentBase)))
                .SelectMany(type => type.GetProperties(System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic))
                .Where(property => property.PropertyType == typeof(AppStore.Shared.IUserActions)
                    || property.IsDefined(typeof(Microsoft.AspNetCore.Components.InjectAttribute), false))
                .Select(property => $"{property.DeclaringType} {property.Name}")];

        private static bool IsAWayOut(string target) =>
            Regex.IsMatch(target, @"^AppStore\.(Own\.(Commands|Features|Listeners|Store\.Store$)|Flux\.(Features|Effects)|Shared\.Tree\.TreeStore|Shared\.(Ports|IPace|IPretendFile))|^Fluxor\.(IDispatcher|IStore|IState`1)|^System\.Threading\.Tasks");

        private static List<string> FeaturesThatKnowAnother(string version)
        {
            var feature = new Regex($@"^{Regex.Escape(version)}\.Features\.(\w+)\.");
            return Uses($"{version}.Features", _ => true)
                .Select(use => use.Split(" -> "))
                .Where(use => feature.Match(use[0]) is { Success: true } from && feature.Match(use[1]) is { Success: true } to && from.Groups[1].Value != to.Groups[1].Value)
                .Select(use => string.Join(" -> ", use))
                .ToList();
        }

        private static List<string> Uses(string from, Func<string, bool> forbidden)
        {
            var types = Built.Types.Where(type => type.FullName.StartsWith(from + ".")).ToList();
            types.ShouldNotBeEmpty();
            return types
                .SelectMany(type => type.Dependencies.Select(dependency => (type.FullName, Target: dependency.Target.FullName)))
                .Where(use => forbidden(use.Target))
                .Select(use => $"{use.FullName} -> {use.Target}")
                .Distinct()
                .ToList();
        }
    }
}

namespace AppStore.Planted.Features.One
{
    public sealed class Knows
    {
        public string Name() => new Two.Known().ToString()!;
    }
}

namespace AppStore.Planted.Features.Two
{
    public sealed class Known;
}

namespace AppStore.Planted.Slices
{
    public sealed class FetchingComponent : Microsoft.AspNetCore.Components.ComponentBase
    {
        [Microsoft.AspNetCore.Components.Inject]
        public AppStore.Shared.Tree.TreeStore Tree { get; set; } = default!;
    }

    public sealed class ReachingSlice(AppStore.Shared.Tree.TreeStore tree)
    {
        public Task Write() => tree.Write(AppStore.Shared.Events.Origin.ThisDevice, _ => []);
    }
}
