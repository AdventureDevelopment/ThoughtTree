using System.Text.RegularExpressions;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using ThoughtTree.Architecture.Rules.Support;

namespace ThoughtTree.Architecture.Rules.Harness;

[Trait("Intent", "Secure")]
public sealed partial class MagicStringRules
{
    private const string ApprovedList = "eng/approved-literals.txt";

    [Fact]
    public void No_source_file_repeats_a_string_literal()
    {
        var approved = Repository.ListedLines(ApprovedList).ToHashSet(StringComparer.Ordinal);
        var files = Repository.Files("src", "*.cs").Concat(Repository.Files("src", "*.js"))
            .Where(file => !approved.Contains(Repository.Relative(file)));

        var offenders = files.SelectMany(file => RepeatsIn(Repository.Relative(file), File.ReadAllText(file))).ToList();

        offenders.ShouldBeEmpty($"name the literal once as a constant or an enum value, or list the file in {ApprovedList} (AGENTS.md section 4b)");
    }

    [Fact]
    public void No_spec_helper_repeats_a_string_literal()
    {
        var offenders = SpecHelpers().SelectMany(file => RepeatsIn(Repository.Relative(file), File.ReadAllText(file))).ToList();

        offenders.ShouldBeEmpty("name the literal once as a constant in the helpers (AGENTS.md section 4b)");
    }

    [Fact]
    public void Every_approved_file_exists()
    {
        var missing = Repository.ListedLines(ApprovedList).Where(file => !File.Exists(Repository.PathOf(file))).ToList();

        missing.ShouldBeEmpty($"remove stale lines from {ApprovedList}");
    }

    [Theory]
    [InlineData("A.cs", "var a = \"Enter\"; var b = \"Enter\";")]
    [InlineData("A.cs", "var a = @\"Enter\"; var b = \"Enter\";")]
    [InlineData("a.js", "const a = \"Tab\"; const b = 'Tab';")]
    public void A_repeated_literal_is_found(string file, string code)
    {
        RepeatsIn(file, code).ShouldNotBeEmpty();
    }

    [Theory]
    [InlineData("A.cs", "const string Enter = \"Enter\"; var a = Enter; var b = Enter;")]
    [InlineData("A.cs", "var a = \"\"; var b = \"\";")]
    [InlineData("A.cs", "var a = $\"x{1}\"; var b = $\"x{1}\";")]
    [InlineData("a.js", "const keys = [\"Tab\", \"Home\"];")]
    public void A_named_literal_and_the_empty_string_pass(string file, string code)
    {
        RepeatsIn(file, code).ShouldBeEmpty();
    }

    internal static IEnumerable<string> SpecHelpers() =>
        Repository.Files(Path.Combine("tests", "specify"), "*.cs").Concat(Repository.Files(Path.Combine("tests", "specify"), "*.js"))
            .Where(file => Repository.Relative(file).Split('/').Contains("Support"))
            .Concat(Repository.Files(Path.Combine("tests", "support"), "*.cs"));

    private static IEnumerable<string> RepeatsIn(string file, string code) =>
        LiteralsIn(file, code)
            .Where(literal => literal.Length > 0)
            .GroupBy(literal => literal, StringComparer.Ordinal)
            .Where(group => group.Count() > 1)
            .Select(group => $"{file}: \"{group.Key}\" {group.Count()} times");

    private static IEnumerable<string> LiteralsIn(string file, string code) =>
        file.EndsWith(".js", StringComparison.Ordinal)
            ? ScriptLiteral().Matches(code).Select(match => match.Groups["text"].Value)
            : CSharpSyntaxTree.ParseText(code).GetRoot().DescendantTokens()
                .Where(token => token.IsKind(SyntaxKind.StringLiteralToken))
                .Select(token => token.ValueText);

    [GeneratedRegex("""(?<quote>["'`])(?<text>(?:\\.|(?!\k<quote>).)*)\k<quote>""")]
    private static partial Regex ScriptLiteral();
}
