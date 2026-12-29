using System.Text.RegularExpressions;
using ThoughtTree.Architecture.Rules.Support;

namespace ThoughtTree.Architecture.Rules.Dependencies;

[Trait("Intent", "Secure")]
[Trait("ADR", "ADR-054")]
public sealed partial class FeatureNameRules
{
    private const string FeatureList = "src/ThoughtTree.Client/Features.cs";

    private const string KnownNames = "eng/feature-names.txt";

    [Fact]
    public void Only_the_feature_list_names_a_feature_outside_its_folders()
    {
        var known = Repository.ListedLines(KnownNames).ToHashSet(StringComparer.Ordinal);

        Found().Where(name => !known.Contains(name)).ShouldBeEmpty($"a feature brings what the app needs of it through the forms in General, so that its folders and its line in {FeatureList} can go; {KnownNames} holds the exceptions with their reasons");
    }

    [Fact]
    public void Every_known_name_is_still_there()
    {
        var found = Found().ToHashSet(StringComparer.Ordinal);

        Repository.ListedLines(KnownNames).Where(name => !found.Contains(name)).ShouldBeEmpty($"remove settled names from {KnownNames}; the list only gets shorter");
    }

    [Theory]
    [InlineData("src/ThoughtTree.Client/Program.cs", "using ThoughtTree.Client.App.Garden;", 1)]
    [InlineData("src/ThoughtTree.Client/_Imports.razor", "@using ThoughtTree.Client.Garden", 1)]
    [InlineData("src/ThoughtTree.Client/Adapters/Files.cs", "Client.App.Garden.Bed bed;", 1)]
    [InlineData("src/ThoughtTree.Client.App/Kitchen/Lines.cs", "global::ThoughtTree.Domain.Garden.Planted planted;", 1)]
    [InlineData("src/ThoughtTree.Client/Kitchen/Page.razor", "<Garden.Bed />", 1)]
    [InlineData("src/ThoughtTree.Client/Kitchen/Table.cs", "namespace ThoughtTree.Client.Kitchen;\n\nusing Garden;", 1)]
    [InlineData("src/ThoughtTree.Client/Kitchen/Table.cs", "using static Garden.Bed;", 1)]
    [InlineData("src/ThoughtTree.Client/Kitchen/Table.cs", "using Beds = Garden;", 1)]
    [InlineData("src/ThoughtTree.Client/Kitchen/Table.razor", "@using Garden\n<p />", 1)]
    [InlineData("src/ThoughtTree.Client/ThoughtTree.Client.csproj", "<Using Include=\"ThoughtTree.Client.App.Garden\" />", 1)]
    [InlineData("src/ThoughtTree.Client.App/Kitchen/Lines.cs", "CommandName.Of(\"garden.open-bed\")", 1)]
    [InlineData("src/ThoughtTree.Client.App/Kitchen/Lines.cs", "LogLine.Of(\"item.garden\")", 0)]
    [InlineData("src/ThoughtTree.Client/Garden/Bed.cs", "using ThoughtTree.Client.App.Garden;", 0)]
    [InlineData(FeatureList, "new Garden.GardenFeature(),", 0)]
    [InlineData("src/ThoughtTree.Client/Program.cs", "using ThoughtTree.Client.App.Gardening;", 0)]
    [InlineData("src/ThoughtTree.Client/Program.cs", "var garden = Commands.Garden(stamp);", 0)]
    public void A_name_of_a_feature_in_shared_code_is_found(string file, string code, int expected) =>
        NamesIn(["Garden"], file, code).Count().ShouldBe(expected);

    [Fact]
    public void The_features_come_from_the_feature_list() =>
        FeaturesIn("new Parts.Sheets.SheetsOverThePage(),\nnew Garden.GardenFeature(),\n").ShouldBe(["Garden"]);

    [Fact]
    public void Every_entry_of_the_feature_list_is_a_feature_or_a_part() =>
        UnknownEntriesIn(File.ReadAllText(Repository.PathOf(FeatureList))).ShouldBeEmpty("write a feature as 'new Garden.GardenFeature(),' and a part as 'new Parts.Fence.Gate(),'");

    [Fact]
    public void An_entry_in_another_form_is_found() =>
        UnknownEntriesIn("All =\n[\n    new Parts.Fence.Gate(),\n    new Garden.GardenFeature(),\n    new ThoughtTree.Client.Pond.PondFeature(),\n    Kitchen.Table.Feature,\n];\n")
            .ShouldBe(["new ThoughtTree.Client.Pond.PondFeature(),", "Kitchen.Table.Feature,"]);

    [Fact]
    public void The_files_that_are_read_include_markup_and_project_files() =>
        Sources().Select(Path.GetExtension).Distinct().ShouldBe([".cs", ".razor", ".csproj", ".props"], ignoreOrder: true);

    private static IEnumerable<string> Found()
    {
        var features = FeaturesIn(File.ReadAllText(Repository.PathOf(FeatureList))).ToList();
        return Sources()
            .SelectMany(file => NamesIn(features, Repository.Relative(file), File.ReadAllText(file))).Distinct();
    }

    private static IEnumerable<string> Sources() => Repository.Files("src", "*.cs").Concat(Repository.Files("src", "*.razor")).Concat(Repository.Files("src", "*.csproj")).Concat(Repository.Files("src", "*.props"));

    private static IEnumerable<string> UnknownEntriesIn(string list) =>
        list.Split('\n').Select(line => line.Trim()).SkipWhile(line => line != "[").Skip(1).TakeWhile(line => line != "];").Where(line => line.Length > 0 && !KnownEntry().IsMatch(line));

    private static IEnumerable<string> FeaturesIn(string list) => Entry().Matches(list).Select(entry => entry.Groups["feature"].Value);

    private static IEnumerable<string> NamesIn(IReadOnlyList<string> features, string file, string code) =>
        file == FeatureList ? [] : features.Where(feature => !file.Contains($"/{feature}/", StringComparison.Ordinal) && Names(feature, code)).Select(feature => $"{file} -> {feature}");

    private static bool Names(string feature, string code) =>
        Regex.IsMatch(code, $@"\b(Client|App|Domain)\.{feature}\b|(?<![\w.]){feature}\.[A-Z]|^\s*@?using\s[^;\n(]*\b{feature}\s*(;|$)|""{feature.ToLowerInvariant()}\.[a-z]", RegexOptions.CultureInvariant | RegexOptions.Multiline);

    [GeneratedRegex(@"new (?<feature>\w+)\.\k<feature>Feature\(\)")]
    private static partial Regex Entry();

    [GeneratedRegex(@"^new ((?<feature>\w+)\.\k<feature>Feature|Parts(\.\w+)+)\(\),$")]
    private static partial Regex KnownEntry();
}
