using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using ThoughtTree.Architecture.Rules.Support;

namespace ThoughtTree.Architecture.Rules.Harness;

[Trait("Intent", "Secure")]
public sealed class SizeRules
{
    private const string LimitList = "eng/size-limits.txt";

    private const string DefaultEntry = "default";

    private const string Separator = " :: ";

    [Fact]
    public void No_type_is_longer_than_its_limit()
    {
        var limits = Limits();
        var offenders = Repository.Files("src", "*.cs")
            .Select(Repository.Relative)
            .SelectMany(file => LongTypesIn(file, File.ReadAllText(Repository.PathOf(file)), LimitOf(file, limits)))
            .ToList();

        offenders.ShouldBeEmpty($"split the type by concern, or list its file in {LimitList} with the review that accepts its length (AGENTS.md section 4b)");
    }

    [Fact]
    public void Every_listed_file_still_needs_its_limit()
    {
        var limits = Limits();
        var defaultLimit = limits[DefaultEntry];
        var stale = limits.Keys.Where(file => file != DefaultEntry)
            .Where(file => !File.Exists(Repository.PathOf(file)) || !LongTypesIn(file, File.ReadAllText(Repository.PathOf(file)), defaultLimit).Any())
            .ToList();

        stale.ShouldBeEmpty($"remove files from {LimitList} that are missing or within the default limit");
    }

    [Fact]
    public void Every_listed_file_names_the_review_that_accepts_its_length()
    {
        var unnamed = Repository.ListedLines(LimitList)
            .Where(line => !line.StartsWith(DefaultEntry, StringComparison.Ordinal) && line.Split('#', 2) is not [_, { Length: > 0 }])
            .ToList();

        unnamed.ShouldBeEmpty($"name the review after \"#\" on each file's line in {LimitList}");
    }

    [Theory]
    [InlineData(4, 1)]
    [InlineData(5, 0)]
    public void A_type_longer_than_the_limit_is_found(int limit, int expected)
    {
        const string code = "class A\n{\n    int b;\n    int c;\n}";

        LongTypesIn("A.cs", code, limit).Count().ShouldBe(expected);
    }

    private static IEnumerable<string> LongTypesIn(string file, string code, int limit) =>
        CSharpSyntaxTree.ParseText(code).GetRoot().DescendantNodes().OfType<TypeDeclarationSyntax>()
            .Where(type => type.Parent is not TypeDeclarationSyntax)
            .Select(type => (Name: type.Identifier.ValueText, Lines: LinesOf(type)))
            .Where(type => type.Lines > limit)
            .Select(type => $"{file}: {type.Name} has {type.Lines} lines, the limit is {limit}");

    private static int LinesOf(TypeDeclarationSyntax type)
    {
        var span = type.GetLocation().GetLineSpan();
        return span.EndLinePosition.Line - span.StartLinePosition.Line + 1;
    }

    private static int LimitOf(string file, Dictionary<string, int> limits) =>
        limits.TryGetValue(file, out var limit) ? limit : limits[DefaultEntry];

    private static Dictionary<string, int> Limits() =>
        Repository.ListedLines(LimitList)
            .Select(line => line.Split('#', 2)[0].Trim().Split(Separator))
            .ToDictionary(parts => parts[0], parts => int.Parse(parts[1], System.Globalization.CultureInfo.InvariantCulture), StringComparer.Ordinal);
}
