using System.Text.RegularExpressions;
using ThoughtTree.Architecture.Rules.Support;

namespace ThoughtTree.Architecture.Rules.Harness;

[Trait("Intent", "Secure")]
[Trait("ADR", "ADR-054")]
public sealed partial class TestPlacementRules
{
    private const string UxDecisionLog = "docs/ux-concept.md";

    private static readonly Dictionary<string, string> IntentByFolder = new()
    {
        ["specify"] = "Specify",
        ["secure"] = "Secure",
        ["confirm"] = "Confirm",
    };

    private static readonly HashSet<string> Kinds =
        ["Specs", "Properties", "Model", "Compatibility", "Simulation", "Rules", "Contract", "Security", "Budgets", "EndToEnd", "Smoke"];

    [Fact]
    public void Test_projects_live_in_an_intent_folder_and_are_named_by_kind()
    {
        foreach (var project in ProjectFile.All("tests"))
        {
            var parts = Repository.Relative(project.Path).Split('/');
            parts.Length.ShouldBe(4, $"{project.Path}: expected tests/<intent>/<Project>/<Project>.csproj");
            parts[2].ShouldBe(project.Name);
            parts[1].ShouldBeOneOf("specify", "secure", "confirm", "support");
            project.Name.ShouldStartWith("ThoughtTree.");

            if (parts[1] != "support")
            {
                Kinds.ShouldContain(project.Name.Split('.')[^1], $"{project.Name}: name test projects by kind (ADR-054)");
            }
        }
    }

    [Fact]
    public void Every_test_class_carries_the_intent_of_its_folder()
    {
        foreach (var (folder, intent) in IntentByFolder)
        {
            foreach (var file in Repository.Files(Path.Combine("tests", folder), "*.cs"))
            {
                var text = File.ReadAllText(file);
                if (TestAttribute().IsMatch(text))
                {
                    text.ShouldContain($"[Trait(\"Intent\", \"{intent}\")]", customMessage: $"{Repository.Relative(file)} must carry [Trait(\"Intent\", \"{intent}\")]");
                }
            }
        }
    }

    [Fact]
    public void Support_projects_hold_no_tests()
    {
        Repository.Files(Path.Combine("tests", "support"), "*.cs")
            .Where(file => TestAttribute().IsMatch(File.ReadAllText(file)))
            .Select(Repository.Relative)
            .ShouldBeEmpty("tests/support holds shared helpers only (ADR-054)");
    }

    [Fact]
    public void Adr_traits_name_existing_adrs()
    {
        var existing = Directory.GetFiles(Repository.PathOf("docs", "adr"), "ADR-*.md")
            .Select(file => Path.GetFileName(file)[..7])
            .ToHashSet();

        var unknown = Repository.Files("tests", "*.cs")
            .SelectMany(file => AdrTrait().Matches(File.ReadAllText(file)).Select(match => (File: Repository.Relative(file), Id: match.Groups[1].Value)))
            .Where(trait => !existing.Contains(trait.Id))
            .Select(trait => $"{trait.File}: {trait.Id}");

        unknown.ShouldBeEmpty();
    }

    [Fact]
    public void Ux_decisions_named_in_test_names_exist()
    {
        var decided = DecisionRow().Matches(File.ReadAllText(Repository.PathOf(UxDecisionLog)))
            .Select(match => match.Groups["number"].Value)
            .ToHashSet();

        var unknown = Repository.Files("tests", "*.cs")
            .SelectMany(file => DecisionsInTestNames(File.ReadAllText(file)).Select(number => (File: Repository.Relative(file), Number: number)))
            .Where(named => !decided.Contains(named.Number))
            .Select(named => $"{named.File}: D-{named.Number}");

        unknown.ShouldBeEmpty($"name only decisions that have a row in {UxDecisionLog}; read the row before you name it");
    }

    [Theory]
    [InlineData("public void D_46_D_91_A_line_is_saved()", "46,91")]
    [InlineData("public void ADR_033_Down_selects_the_next_line()", "")]
    [InlineData("public void Undo_D_12_reverts()", "12")]
    public void Decisions_are_read_from_test_names(string code, string expected)
    {
        string.Join(',', DecisionsInTestNames(code)).ShouldBe(expected);
    }

    private static IEnumerable<string> DecisionsInTestNames(string code) =>
        TestName().Matches(code).SelectMany(name => DecisionInName().Matches(name.Groups["name"].Value)).Select(match => match.Groups["number"].Value);

    [GeneratedRegex(@"^\| D-(?<number>\d+) \|", RegexOptions.Multiline)]
    private static partial Regex DecisionRow();

    [GeneratedRegex(@"\bvoid (?<name>\w+)\(")]
    private static partial Regex TestName();

    [GeneratedRegex(@"(?:^|_)D_(?<number>\d+)(?=_)")]
    private static partial Regex DecisionInName();

    [GeneratedRegex(@"\[(Fact|Theory|Scenario)\b", RegexOptions.CultureInvariant)]
    private static partial Regex TestAttribute();

    [GeneratedRegex(@"\[Trait\(""ADR"",\s*""(ADR-\d{3})""\)\]", RegexOptions.CultureInvariant)]
    internal static partial Regex AdrTrait();
}
