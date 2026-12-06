using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using ThoughtTree.Architecture.Rules.Support;

namespace ThoughtTree.Architecture.Rules.Harness;

[Trait("Intent", "Secure")]
public sealed class CloneRules
{
    private const int StatementsOfAClone = 3;

    private const string Body = "class A { int Sum(int[] values) { var total = 0; foreach (var value in values) { total += value; } return total; } }";

    [Fact]
    public void No_method_body_repeats_token_for_token_in_another_file()
    {
        var files = Repository.Files("src", "*.cs").Concat(Repository.Files("tests", "*.cs"))
            .Select(file => (Path: Repository.Relative(file), Code: File.ReadAllText(file)));

        var offenders = ClonesAcross(files).ToList();

        offenders.ShouldBeEmpty("move the repeated body to one place and call it from both (AGENTS.md section 4b)");
    }

    [Fact]
    public void A_body_repeated_in_two_files_is_found()
    {
        ClonesAcross([("A.cs", Body), ("B.cs", Body.Replace("class A", "class B"))]).ShouldNotBeEmpty();
    }

    [Theory]
    [InlineData("class B { int Sum(int[] values) { var total = 0; return total; } }")]
    [InlineData("class B { int Sum(int[] values) { var total = 1; foreach (var value in values) { total += value; } return total; } }")]
    public void A_short_or_a_different_body_passes(string other)
    {
        ClonesAcross([("A.cs", Body), ("B.cs", other)]).ShouldBeEmpty();
    }

    private static IEnumerable<string> ClonesAcross(IEnumerable<(string Path, string Code)> files) =>
        files.SelectMany(file => BodiesIn(file.Code).Select(body => (file.Path, Body: body)))
            .GroupBy(entry => entry.Body, StringComparer.Ordinal)
            .Where(group => group.Select(entry => entry.Path).Distinct().Count() > 1)
            .Select(group => string.Join(", ", group.Select(entry => entry.Path).Distinct().Order(StringComparer.Ordinal)));

    private static IEnumerable<string> BodiesIn(string code) =>
        CSharpSyntaxTree.ParseText(code).GetRoot().DescendantNodes().OfType<BaseMethodDeclarationSyntax>()
            .Select(method => method.Body)
            .OfType<BlockSyntax>()
            .Where(body => body.Statements.Count >= StatementsOfAClone)
            .Select(body => string.Join(' ', body.DescendantTokens().Select(token => token.ValueText)));
}
