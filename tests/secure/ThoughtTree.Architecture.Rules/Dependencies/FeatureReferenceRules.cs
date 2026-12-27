using System.Text.RegularExpressions;
using ThoughtTree.Architecture.Rules.Support;
using static ThoughtTree.Architecture.Rules.Support.SourceArchitecture;
using static ThoughtTree.Architecture.Rules.Support.SourceProjects;

namespace ThoughtTree.Architecture.Rules.Dependencies;

[Trait("Intent", "Secure")]
public sealed partial class FeatureReferenceRules
{
    private const string Core = "Core";

    private const string Adapters = "Adapters";

    [Fact]
    public void No_feature_or_part_knows_another_and_the_core_knows_none()
    {
        var uses = Instance.Types.Where(type => OwnerOf(type.FullName) is not null)
            .Select(type => (type.FullName, type.Dependencies.Select(dependency => dependency.Target.FullName))).ToList();

        uses.Select(use => OwnerOf(use.FullName)).ShouldContain(Core);
        BreachesIn(uses).ShouldBeEmpty("let them meet in the core: a feature or a part knows the core and itself only");
    }

    [Theory]
    [InlineData(TrialProject + ".Garden.Bed", TrialAppProject + ".Kitchen.Table", 1)]
    [InlineData(TrialAppProject + ".Garden.Bed", TrialAppProject + ".Parts.Logging.LogText", 1)]
    [InlineData(TrialAppProject + ".Parts.Logging.LogText", TrialAppProject + ".Garden.Bed", 1)]
    [InlineData(TrialAppProject + ".Parts.Logging.LogText", TrialAppProject + ".Parts.Overlays.OpenSheets", 1)]
    [InlineData(TrialAppProject + ".Core.Line", TrialAppProject + ".Garden.Bed", 1)]
    [InlineData(TrialProject + ".Core.Page", TrialAppProject + ".Parts.Logging.LogText", 1)]
    [InlineData(TrialProject + ".Garden.Bed", TrialAppProject + ".Garden.Bed", 0)]
    [InlineData(TrialProject + ".Garden.Bed", TrialAppProject + ".Core.Line", 0)]
    [InlineData(TrialProject + ".Adapters.Clipboard", TrialAppProject + ".Parts.Logging.IClipboard", 0)]
    [InlineData(TrialProject + ".Features", TrialProject + ".Garden.GardenFeature", 0)]
    public void Planted_references_are_found(string type, string used, int expected) =>
        BreachesIn([(type, [used])]).Count().ShouldBe(expected);

    private static IEnumerable<string> BreachesIn(IEnumerable<(string Type, IEnumerable<string> Used)> uses) =>
        from use in uses
        let owner = OwnerOf(use.Type)
        where owner is not null and not Adapters
        from used in use.Used.Distinct()
        let usedOwner = OwnerOf(used)
        where usedOwner is not null and not Core && usedOwner != owner
        select $"{use.Type} uses {used}";

    private static string? OwnerOf(string typeName) => Place().Match(typeName) is { Success: true } match ? match.Groups["owner"].Value : null;

    [GeneratedRegex(@"^ThoughtTree\.Client\.Trial\.(App\.)?(?<owner>Parts\.\w+|\w+)\.")]
    private static partial Regex Place();
}
