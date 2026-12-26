using System.Text.RegularExpressions;
using AppStore.Flux;
using ArchUnitNET.Domain;
using ArchUnitNET.Loader;
using Shouldly;
using Xunit;
using Xunit.Abstractions;

namespace AppStore.Tests
{
    /// The stricter rule: features and cross-cutting parts do not know each other. Fluxor version only.
    public sealed class FeaturesAndPartsRules(ITestOutputHelper output)
    {
        private static readonly Architecture Built = new ArchLoader()
            .LoadAssemblies(typeof(FluxSetup).Assembly, typeof(FluxShell.Root).Assembly, typeof(Shared.Ports).Assembly, typeof(FeaturesAndPartsRules).Assembly)
            .Build();

        private static readonly Regex Owned = new(@"^AppStore\.(?:Flux|FluxShell|Shared|Planted\w*)\.(?<kind>Features|Parts)\.(?<name>\w+)");

        private readonly ITestOutputHelper output = output;

        [Fact]
        public void Features_and_parts_do_not_know_each_other() => Breaches("AppStore.Flux", "AppStore.FluxShell", "AppStore.Shared").ShouldBeEmpty();

        [Fact]
        public void What_is_general_knows_neither() => Uses("AppStore.Flux.General", "AppStore.Shared.Events", "AppStore.Shared.Persist", "AppStore.Shared.States", "AppStore.Shared.Tree")
            .Where(use => Owned.IsMatch(use.To))
            .ShouldBeEmpty();

        [Theory]
        [InlineData("PlantedFeatureKnowsPart", "Feature")]
        [InlineData("PlantedFeatureInjectsPartState", "Feature")]
        [InlineData("PlantedPartKnowsFeature", "Part")]
        [InlineData("PlantedFeatureKnowsFeature", "Feature")]
        [InlineData("PlantedDisplayReachesFurther", "Display")]
        public void The_check_finds_a_planted_breach(string planted, string from)
        {
            var found = Breaches($"AppStore.{planted}");

            found.ShouldNotBeEmpty();
            found.ShouldAllBe(breach => breach.Contains(from));
        }

        [Fact]
        public void The_check_lets_display_read_a_state() => Breaches("AppStore.PlantedDisplayReads").ShouldBeEmpty();

        /// Not a rule: shows what would break if writing were a feature.
        [Fact]
        public void Writing_as_a_feature_would_breach_the_rule()
        {
            var breaches = BreachesCounting("Writing", "AppStore.Flux", "AppStore.FluxShell", "AppStore.Shared");

            breaches.ForEach(this.output.WriteLine);
            breaches.ShouldNotBeEmpty();
        }

        private static List<string> Breaches(params string[] namespaces) => BreachesCounting(null, namespaces);

        private static List<string> BreachesCounting(string? countedAsFeature, params string[] namespaces)
        {
            return [.. Uses(namespaces)
                .Where(use => IsBreach(use.From, use.To))
                .Select(use => $"{use.From} -> {use.To}")];

            bool IsBreach(string from, string to)
            {
                var (one, other) = (Owned.Match(from), Owned.Match(to));
                if (!one.Success || !other.Success || (Kind(one) == "Parts" && Kind(other) == "Parts"))
                {
                    return false;
                }

                var sameOwner = Kind(one) == Kind(other) && one.Groups["name"].Value == other.Groups["name"].Value;
                return !sameOwner && !(Kind(one) == "Features" && Kind(other) == "Parts" && IsDisplay(from) && IsWhatDisplayMayRead(to));
            }

            string Kind(Match owner) => owner.Groups["name"].Value == countedAsFeature ? "Features" : owner.Groups["kind"].Value;
        }

        /// A smart component injects the state only to be drawn again; what it shows comes from display.
        private static bool IsDisplay(string type) => Regex.IsMatch(type, @"(Display|^AppStore\.FluxShell\..*Part)([+/`<].*)?$");

        private static bool IsWhatDisplayMayRead(string type) => Regex.IsMatch(type, @"(State|Draft|Display)$");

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

namespace AppStore.PlantedDisplayReachesFurther.Features.One
{
    public static class RowsDisplay
    {
        public static object Starts() => new Parts.Two.PartCommand();
    }
}

namespace AppStore.PlantedDisplayReachesFurther.Parts.Two
{
    public sealed class PartCommand;
}

namespace AppStore.PlantedDisplayReads.Features.One
{
    public static class RowsDisplay
    {
        public static string Of(Parts.Two.PartState state) => state.ToString()!;
    }
}

namespace AppStore.PlantedDisplayReads.Parts.Two
{
    public sealed class PartState;
}
