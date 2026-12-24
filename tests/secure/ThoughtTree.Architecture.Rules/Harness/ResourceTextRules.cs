using System.Text.RegularExpressions;
using System.Xml.Linq;
using ThoughtTree.Architecture.Rules.Support;

namespace ThoughtTree.Architecture.Rules.Harness;

[Trait("Intent", "Secure")]
[Trait("ADR", "ADR-032")]
public sealed partial class ResourceTextRules
{
    private const string TheOneChoice = "CountedTexts.cs";

    [Fact]
    public void Every_text_is_looked_up_by_a_named_key()
    {
        var offenders = Repository.Files("src", "*.cs").Concat(Repository.Files("src", "*.razor"))
            .SelectMany(file => LiteralKeyLookups(Repository.Relative(file), File.ReadAllText(file)))
            .ToList();

        offenders.ShouldBeEmpty("name the key as a constant of its texts class (AGENTS.md section 4b)");
    }

    [Theory]
    [InlineData("var tree = texts[\"Tree\"].Value;", 1)]
    [InlineData("<p>@this.Texts[ \"Save\" ]</p>", 1)]
    [InlineData("var label = this.Texts[ButtonTexts.Save];", 0)]
    public void A_text_looked_up_by_a_string_literal_is_found(string code, int expected)
    {
        LiteralKeyLookups("A.cs", code).Count().ShouldBe(expected);
    }

    [Fact]
    public void No_count_is_compared_with_one_to_choose_a_text()
    {
        var folders = Repository.Files("src", "*.resx").Select(file => string.Join('/', Repository.Relative(file).Split('/').Take(2))).Distinct().ToList();
        var offenders = folders.SelectMany(folder => Repository.Files(folder, "*.cs").Concat(Repository.Files(folder, "*.razor")))
            .Where(file => Path.GetFileName(file) != TheOneChoice)
            .SelectMany(file => ChoicesByOne(Repository.Relative(file), File.ReadAllText(file)))
            .ToList();

        offenders.ShouldBeEmpty($"choose between one and many in {TheOneChoice} (AGENTS.md section 4b)");
    }

    [Theory]
    [InlineData("var key = count.Value == 1 ? One : Many;", 1)]
    [InlineData("var key = files.Count != 1\n    ? Many : One;", 1)]
    [InlineData("var key = count > 1 ? Many : One;", 1)]
    [InlineData("var key = count is 1 ? One : Many;", 1)]
    [InlineData("var key = count switch { 1 => One, _ => Many };", 1)]
    [InlineData("var key = count.OneOrMany(One, Many);", 0)]
    [InlineData("var isFull = count == 10 ? Full : Open;", 0)]
    [InlineData("var isFirst = level == 1;", 0)]
    public void A_choice_by_comparing_with_one_is_found(string code, int expected) =>
        ChoicesByOne("A.cs", code).Count().ShouldBe(expected);

    [Fact]
    public void Every_resource_file_has_a_language_file_with_the_same_keys_and_no_empty_text()
    {
        var neutralFiles = Repository.Files("src", "*.resx").Where(file => LanguageOf(file) is null).ToList();
        neutralFiles.ShouldNotBeEmpty();

        var offenders = neutralFiles.SelectMany(Offenders).ToList();

        offenders.ShouldBeEmpty("give every text in every language (ADR-032)");
    }

    [Fact]
    public void A_missing_key_an_extra_key_and_an_empty_text_are_found()
    {
        var neutral = Texts("""<root><data name="Save"><value>Save</value></data><data name="Close"><value>Close</value></data></root>""");
        var german = Texts("""<root><data name="Save"><value> </value></data><data name="Open"><value>Öffnen</value></data></root>""");

        Compare("Texts.resx", neutral, "Texts.de.resx", german).ShouldBe(
        [
            "Texts.de.resx: Close missing",
            "Texts.de.resx: Open not in Texts.resx",
            "Texts.de.resx: Save empty",
        ], ignoreOrder: true);
    }

    private static IEnumerable<string> Offenders(string neutralFile)
    {
        var languageFiles = Directory.EnumerateFiles(Path.GetDirectoryName(neutralFile)!, Path.GetFileNameWithoutExtension(neutralFile) + ".*.resx")
            .Where(file => LanguageOf(file) is not null).ToList();
        if (languageFiles.Count == 0)
        {
            return [$"{Repository.Relative(neutralFile)}: no language file"];
        }

        var neutral = Texts(File.ReadAllText(neutralFile));
        return languageFiles.SelectMany(file => Compare(Repository.Relative(neutralFile), neutral, Repository.Relative(file), Texts(File.ReadAllText(file))))
            .Concat(neutral.Where(text => string.IsNullOrWhiteSpace(text.Value)).Select(text => $"{Repository.Relative(neutralFile)}: {text.Key} empty"));
    }

    private static IEnumerable<string> Compare(string neutralName, IReadOnlyDictionary<string, string> neutral, string languageName, IReadOnlyDictionary<string, string> language) =>
        neutral.Keys.Except(language.Keys).Select(key => $"{languageName}: {key} missing")
            .Concat(language.Keys.Except(neutral.Keys).Select(key => $"{languageName}: {key} not in {Path.GetFileName(neutralName)}"))
            .Concat(language.Where(text => string.IsNullOrWhiteSpace(text.Value)).Select(text => $"{languageName}: {text.Key} empty"));

    private static Dictionary<string, string> Texts(string resx) =>
        XDocument.Parse(resx).Root!.Elements("data").ToDictionary(data => (string)data.Attribute("name")!, data => (string?)data.Element("value") ?? "", StringComparer.Ordinal);

    private static string? LanguageOf(string file)
    {
        var name = Path.GetFileNameWithoutExtension(file);
        var dot = name.LastIndexOf('.');
        return dot < 0 ? null : name[(dot + 1)..];
    }

    private static IEnumerable<string> LiteralKeyLookups(string file, string code) =>
        LiteralKeyLookup().Matches(code).Select(match => $"{file}: {match.Value}");

    private static IEnumerable<string> ChoicesByOne(string file, string code) =>
        ChoiceByOne().Matches(code).Select(match => $"{file}: {match.Value}");

    [GeneratedRegex(@"[\w.]+\s*(?:==|!=|>|<=|\bis(?:\s+not)?\b)\s*1\s*\?|(?<=[{,]\s*)1\s*=>")]
    private static partial Regex ChoiceByOne();

    [GeneratedRegex(@"\b[Tt]exts\[\s*""[^""]*""\s*\]")]
    private static partial Regex LiteralKeyLookup();
}
