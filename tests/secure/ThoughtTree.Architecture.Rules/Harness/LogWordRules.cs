using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using ThoughtTree.Architecture.Rules.Support;

namespace ThoughtTree.Architecture.Rules.Harness;

[Trait("Intent", "Secure")]
[Trait("ADR", "ADR-051")]
public sealed class LogWordRules
{
    private static readonly string[] Words = ["LogWord", "MessageName"];

    private const string ApprovedList = "eng/approved-log-words.txt";

    private static readonly string[] Factories = ["Of", "Exactly"];

    [Fact]
    public void A_word_of_the_app_log_is_built_only_from_a_constant_text()
    {
        var approved = Approved().ToHashSet();
        Sources().Where(file => !approved.Contains(file.Path)).SelectMany(file => OpenWordsIn(file.Path, file.Code))
            .ShouldBeEmpty("pass a literal, a constant or nameof, so that no text of the user can reach the app log (ADR-051)");
    }

    [Fact]
    public void Every_file_with_a_lookup_still_exists() =>
        Approved().Where(file => !File.Exists(Repository.PathOf(file))).ShouldBeEmpty();

    [Theory]
    [InlineData("class A { object B = LogWord.Of(\"one\"); }", 0)]
    [InlineData("class A { object B = LogWord.Of(nameof(B)); }", 0)]
    [InlineData("class A { const string Name = \"one\"; object B = LogWord.Of(Name); }", 0)]
    [InlineData("class A { object B(string title) => LogWord.Of(title); }", 1)]
    [InlineData("class A { object B(Thing thing) => LogWord.Exactly(thing.Name); }", 1)]
    [InlineData("class A { object B(string title) => LogWord.Of($\"{title}\"); }", 1)]
    [InlineData("class A { object B = MessageName.Of(\"one\"); }", 0)]
    [InlineData("class A { object B(string title) => MessageName.Of(title); }", 1)]
    [InlineData("class A { object B(string title) => General.MessageName.Of(title); }", 1)]
    [InlineData("class A { object B(string title) => global::Shop.Diagnostics.LogWord.Of(title); }", 1)]
    [InlineData("class A { object B = Diagnostics.LogWord.Of(\"one\"); }", 0)]
    [InlineData("class A { Func<string, MessageName> make = MessageName.Of; }", 1)]
    [InlineData("class A { object B(string[] titles) => titles.Select(Diagnostics.LogWord.Exactly); }", 1)]
    [InlineData("using static Shop.General.MessageName; class A { object B(string title) => Of(title); }", 1)]
    [InlineData("using Name = Shop.General.MessageName; class A { object B(string title) => Name.Of(title); }", 1)]
    public void Open_words_are_found(string code, int expected) => OpenWordsIn("A.cs", code).Count().ShouldBe(expected);

    private static IEnumerable<string> OpenWordsIn(string file, string code)
    {
        var root = CSharpSyntaxTree.ParseText(code).GetRoot();
        var constants = root.DescendantNodes().OfType<FieldDeclarationSyntax>().Where(field => field.Modifiers.Any(SyntaxKind.ConstKeyword))
            .SelectMany(field => field.Declaration.Variables).Select(variable => variable.Identifier.ValueText).ToHashSet();
        var open = root.DescendantNodes().OfType<MemberAccessExpressionSyntax>()
            .Where(member => Words.Contains(LastNameOf(member.Expression)) && Factories.Contains(member.Name.Identifier.ValueText))
            .Where(member => !IsCalledWithAFixedText(member, constants));
        var hidden = root.DescendantNodes().OfType<UsingDirectiveSyntax>()
            .Where(directive => (directive.Alias is not null || directive.StaticKeyword.IsKind(SyntaxKind.StaticKeyword)) && Words.Contains(LastNameOf(directive.NamespaceOrType)));
        return open.Concat<SyntaxNode>(hidden).Select(found => $"{file}: {found.Parent}");
    }

    private static string LastNameOf(SyntaxNode name) => name.DescendantNodesAndSelf().OfType<SimpleNameSyntax>().LastOrDefault()?.Identifier.ValueText ?? "";

    private static bool IsCalledWithAFixedText(MemberAccessExpressionSyntax member, HashSet<string> constants) =>
        member.Parent is InvocationExpressionSyntax call && call.Expression == member && IsFixed(call.ArgumentList.Arguments.Single().Expression, constants);

    private static bool IsFixed(ExpressionSyntax argument, HashSet<string> constants) => argument switch
    {
        LiteralExpressionSyntax => true,
        IdentifierNameSyntax name => constants.Contains(name.Identifier.ValueText),
        InvocationExpressionSyntax { Expression: IdentifierNameSyntax { Identifier.ValueText: "nameof" } } => true,
        _ => false,
    };

    private static IEnumerable<string> Approved() => Repository.ListedLines(ApprovedList);

    private static IEnumerable<(string Path, string Code)> Sources() =>
        Repository.Files("src", "*.cs").Select(file => (Repository.Relative(file), File.ReadAllText(file)));
}
