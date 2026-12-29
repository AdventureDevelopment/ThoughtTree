using System.Text.RegularExpressions;
using ArchUnitNET.Domain;
using ThoughtTree.Architecture.Rules.Support;

namespace ThoughtTree.Architecture.Rules.Dependencies
{
    [Trait("Intent", "Secure")]
    [Trait("ADR", "ADR-054")]
    public sealed partial class FeatureRules
    {
        private const string KnownBreaches = "eng/known-breaches.txt";

        private static readonly string[] ForAnyone = ["General", "Layout", "Formats", "Files", "Documents", "Markdown"];

        private const string Planted = "Planted.";

        [Fact]
        public void No_feature_and_no_part_knows_another()
        {
            var known = Repository.ListedLines(KnownBreaches).ToHashSet(StringComparer.Ordinal);

            Source().Where(breach => !known.Contains(breach)).ShouldBeEmpty($"a feature talks to others through the forms in General; {KnownBreaches} holds what is older than this rule and where the old screen meets the app store");
        }

        [Fact]
        public void Every_known_breach_is_still_there()
        {
            var found = Source();

            Repository.ListedLines(KnownBreaches).Where(breach => !found.Contains(breach)).ShouldBeEmpty($"remove settled breaches from {KnownBreaches}; the list only gets shorter");
        }

        [Fact]
        public void A_feature_that_knows_another_or_a_part_is_found() =>
            BreachesIn(SourceArchitecture.ArchitectureOf(typeof(FeatureRules).Assembly), Planted).ShouldBe(["Garden -> Kitchen", "Garden -> Parts.Fence", "Parts.Fence -> Garden", "Layout -> Kitchen", "General -> Kitchen", "Formats -> Kitchen"], ignoreOrder: true);

        private static HashSet<string> Source() => BreachesIn(SourceArchitecture.Instance, "");

        private static HashSet<string> BreachesIn(ArchUnitNET.Domain.Architecture architecture, string prefix) =>
            [.. architecture.Types.SelectMany(type => TargetsOf(type).Select(target => (From: OwnerOf(type.FullName, prefix), To: OwnerOf(target, prefix))))
                .Where(use => use is { From: not null, To: not null } && use.From != use.To && !ForAnyone.Contains(use.To))
                .Select(use => $"{use.From} -> {use.To}")];

        private static IEnumerable<string> TargetsOf(IType type) => type.Dependencies
            .SelectMany(dependency => dependency.TargetGenericArguments.Select(argument => argument.Type.FullName).Append(dependency.Target.FullName));

        private static string? OwnerOf(string type, string prefix) =>
            type.StartsWith(prefix, StringComparison.Ordinal) && Owned().Match(type[prefix.Length..]) is { Success: true } match ? match.Groups["owner"].Value : null;

        [GeneratedRegex(@"^ThoughtTree\.Client\.(App\.)?(?!App\.|Adapters\.)(?<owner>Parts\.\w+|[A-Z]\w+)\.")]
        private static partial Regex Owned();
    }
}

namespace Planted.ThoughtTree.Client.App.Garden
{
    public sealed class Bed
    {
        public Formats.Recipe? Recipe { get; init; }

        public Kitchen.Table? Table { get; init; }

        public Parts.Fence.Gate? Gate { get; init; }

        public General.Form? Form { get; init; }

        public Layout.Frame? Frame { get; init; }
    }
}

namespace Planted.ThoughtTree.Client.App.Kitchen
{
    public sealed class Table
    {
        public General.Form? Form { get; init; }
    }
}

namespace Planted.ThoughtTree.Client.App.Parts.Fence
{
    public sealed class Gate
    {
        public Garden.Bed? Bed { get; init; }
    }
}

namespace Planted.ThoughtTree.Client.App.Layout
{
    public sealed class Frame
    {
        public Kitchen.Table? Table { get; init; }
    }
}

namespace Planted.ThoughtTree.Client.App.General
{
    public sealed class Form
    {
        public Kitchen.Table? Table { get; init; }
    }
}

namespace Planted.ThoughtTree.Client.App.Formats
{
    public sealed class Recipe
    {
        public Kitchen.Table? Table { get; init; }
    }
}
