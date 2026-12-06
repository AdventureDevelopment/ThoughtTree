using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using ThoughtTree.Architecture.Rules.Support;

namespace ThoughtTree.Architecture.Rules.Harness;

[Trait("Intent", "Secure")]
public sealed class DocCommentRules
{
    [Fact]
    public void No_code_file_has_a_doc_comment()
    {
        var found = Repository.Files("src", "*.cs").Concat(Repository.Files("tests", "*.cs"))
            .SelectMany(file => DocCommentsIn(Repository.Relative(file), File.ReadAllText(file)))
            .ToList();

        found.ShouldBeEmpty("say it in names and traits instead (AGENTS.md section 4b)");
    }

    [Theory]
    [InlineData("/" + "// <summary>A type.</summary>\nclass A { }", 1)]
    [InlineData("class A\n{\n    /" + "// <param name=\"b\">B.</param>\n    void M(int b) { }\n}", 1)]
    [InlineData("/" + "** A type. */\nclass A { }", 1)]
    [InlineData("// a comment\nclass A { }", 0)]
    [InlineData("var path = \"a/" + "//b\";", 0)]
    public void Doc_comments_are_found_and_other_comments_and_strings_are_not(string code, int expected)
    {
        DocCommentsIn("A.cs", code).Count().ShouldBe(expected);
    }

    private static IEnumerable<string> DocCommentsIn(string file, string code) =>
        CSharpSyntaxTree.ParseText(code).GetRoot().DescendantTrivia()
            .Where(trivia => trivia.IsKind(SyntaxKind.SingleLineDocumentationCommentTrivia)
                || trivia.IsKind(SyntaxKind.MultiLineDocumentationCommentTrivia))
            .Select(trivia => $"{file}:{trivia.GetLocation().GetLineSpan().StartLinePosition.Line + 1}");
}
