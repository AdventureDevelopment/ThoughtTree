using System.Text.RegularExpressions;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using ThoughtTree.Architecture.Rules.Support;

namespace ThoughtTree.Architecture.Rules.Harness;

[Trait("Intent", "Secure")]
public sealed partial class NameRules
{
    private const string PendingList = "eng/pending-renames.txt";

    private const string UserWordList = "eng/user-facing-words.txt";

    private const string TextsClassSuffix = "Texts";

    [Fact]
    public void No_variable_or_parameter_has_a_one_letter_name()
    {
        var pending = Pending().ToHashSet(StringComparer.Ordinal);
        var offenders = AllFiles()
            .Where(file => !pending.Contains(file))
            .SelectMany(file => OneLetterNamesIn(file, File.ReadAllText(Repository.PathOf(file))))
            .ToList();

        offenders.ShouldBeEmpty("write the name out (AGENTS.md section 4b)");
    }

    [Fact]
    public void Every_pending_file_still_has_a_one_letter_name()
    {
        var done = Pending()
            .Where(file => !File.Exists(Repository.PathOf(file)) || !OneLetterNamesIn(file, File.ReadAllText(Repository.PathOf(file))).Any())
            .ToList();

        done.ShouldBeEmpty($"remove renamed or missing files from {PendingList}");
    }

    [Theory]
    [InlineData("var x = 1;")]
    [InlineData("int Twice(int n) => n * 2;")]
    [InlineData("var all = list.Select(e => e.Id);")]
    [InlineData("var all = list.Select((e, index) => e.Id);")]
    [InlineData("for (var i = 0; i < 3; i++) { }")]
    [InlineData("foreach (var e in list) { }")]
    [InlineData("if (value is string s) { }")]
    [InlineData("if (value is { } v) { }")]
    [InlineData("try { } catch (Exception e) { }")]
    [InlineData("var (a, rest) = pair;")]
    [InlineData("int.TryParse(text, out var n);")]
    [InlineData("var all = from e in list select e;")]
    public void One_letter_names_are_found(string code)
    {
        OneLetterNamesIn("A.cs", code).ShouldNotBeEmpty();
    }

    [Theory]
    [InlineData("var count = 1;")]
    [InlineData("var all = list.Select(itemEvent => itemEvent.Id);")]
    [InlineData("_ = list.Count;")]
    [InlineData("var all = list.Select(_ => 1);")]
    [InlineData("T First<T>(IEnumerable<T> items) => items.First();")]
    public void Written_out_names_discards_and_type_parameters_pass(string code)
    {
        OneLetterNamesIn("A.cs", code).ShouldBeEmpty();
    }

    [Fact]
    public void No_name_in_src_uses_a_user_facing_word()
    {
        var words = Repository.ListedLines(UserWordList).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var offenders = Repository.Files("src", "*.cs")
            .SelectMany(file => UserWordsIn(Repository.Relative(file), File.ReadAllText(file), words))
            .ToList();

        offenders.ShouldBeEmpty($"name it with the word of the code; the words in {UserWordList} belong only in the texts the user reads (AGENTS.md section 4b)");
    }

    [Theory]
    [InlineData("class FocusedWidget { }", 1)]
    [InlineData("class A { void Turn(int widgets) { } }", 1)]
    [InlineData("class A { int TurnIntoWidgets => 1; }", 1)]
    [InlineData("class OutputTexts { public const string TurnIntoWidgets = nameof(TurnIntoWidgets); }", 0)]
    [InlineData("class A { int Widgetry => 1; }", 0)]
    public void User_facing_words_in_names_are_found(string code, int expected)
    {
        UserWordsIn("A.cs", code, new HashSet<string>(["Widget", "Widgets"], StringComparer.OrdinalIgnoreCase)).Count().ShouldBe(expected);
    }

    [Fact]
    public void No_test_name_carries_an_adr_id()
    {
        var offenders = Repository.Files("tests", "*.cs")
            .SelectMany(file => TestNamesWithAdrIdsIn(Repository.Relative(file), File.ReadAllText(file)))
            .ToList();

        offenders.ShouldBeEmpty("name the ADR in a [Trait(\"ADR\", ...)], not in the test name (AGENTS.md section 4a)");
    }

    [Theory]
    [InlineData("[Scenario] public void ADR_033_Down_selects() { }", 1)]
    [InlineData("[Fact] public void D_201_ADR_033_Left_collapses() { }", 1)]
    [InlineData("[Scenario] public void D_201_Left_collapses() { }", 0)]
    [InlineData("[InlineData(\"public void ADR_033_Down()\")] public void Names_are_read(string code) { }", 0)]
    public void Test_names_with_adr_ids_are_found(string code, int expected)
    {
        TestNamesWithAdrIdsIn("A.cs", "class A { " + code + " }").Count().ShouldBe(expected);
    }

    private static IEnumerable<string> TestNamesWithAdrIdsIn(string file, string code) =>
        CSharpSyntaxTree.ParseText(code).GetRoot().DescendantNodes().OfType<MethodDeclarationSyntax>()
            .Where(IsTest)
            .Where(method => AdrId().IsMatch(method.Identifier.ValueText))
            .Select(method => $"{file}: {method.Identifier.ValueText}");

    private static bool IsTest(MethodDeclarationSyntax method) =>
        method.AttributeLists.SelectMany(list => list.Attributes).Any(attribute => TestAttributes.Contains(attribute.Name.ToString()));

    private static readonly HashSet<string> TestAttributes = ["Scenario", "Fact", "Theory"];

    [GeneratedRegex(@"(^|_)ADR_\d{3}(_|$)")]
    private static partial Regex AdrId();

    private static IEnumerable<string> UserWordsIn(string file, string code, HashSet<string> words) =>
        CSharpSyntaxTree.ParseText(code).GetRoot().DescendantNodes()
            .Where(node => !IsTextConstant(node))
            .Select(DeclaredMemberName)
            .Where(name => name is { } token && NameWords().Matches(token.ValueText).Any(word => words.Contains(word.Value)))
            .Select(name => $"{file}:{name!.Value.GetLocation().GetLineSpan().StartLinePosition.Line + 1} {name.Value.ValueText}");

    private static SyntaxToken? DeclaredMemberName(SyntaxNode node) => node switch
    {
        BaseTypeDeclarationSyntax type => type.Identifier,
        MethodDeclarationSyntax method => method.Identifier,
        PropertyDeclarationSyntax property => property.Identifier,
        EnumMemberDeclarationSyntax member => member.Identifier,
        _ => DeclaredName(node),
    };

    private static bool IsTextConstant(SyntaxNode node) =>
        node is VariableDeclaratorSyntax { Parent.Parent: FieldDeclarationSyntax field }
        && field.Modifiers.Any(SyntaxKind.ConstKeyword)
        && field.Parent is ClassDeclarationSyntax owner
        && owner.Identifier.ValueText.EndsWith(TextsClassSuffix, StringComparison.Ordinal);

    [GeneratedRegex("[A-Z]?[a-z]+|[A-Z]+(?![a-z])")]
    private static partial Regex NameWords();

    private static IEnumerable<string> AllFiles() =>
        Repository.Files("src", "*.cs").Concat(Repository.Files("tests", "*.cs")).Select(Repository.Relative);

    private static IEnumerable<string> OneLetterNamesIn(string file, string code)
    {
        var root = CSharpSyntaxTree.ParseText(code, new CSharpParseOptions(kind: SourceCodeKind.Script)).GetRoot();
        return root.DescendantNodes()
            .Select(DeclaredName)
            .Where(name => name is { } token && token.ValueText.Length == 1 && token.ValueText != "_")
            .Select(name => $"{file}:{name!.Value.GetLocation().GetLineSpan().StartLinePosition.Line + 1} {name.Value.ValueText}");
    }

    private static SyntaxToken? DeclaredName(SyntaxNode node) => node switch
    {
        VariableDeclaratorSyntax variable => variable.Identifier,
        ParameterSyntax parameter => parameter.Identifier,
        SingleVariableDesignationSyntax designation => designation.Identifier,
        ForEachStatementSyntax loop => loop.Identifier,
        CatchDeclarationSyntax caught => caught.Identifier,
        FromClauseSyntax from => from.Identifier,
        LetClauseSyntax let => let.Identifier,
        JoinClauseSyntax join => join.Identifier,
        QueryContinuationSyntax continuation => continuation.Identifier,
        _ => null,
    };

    private static IEnumerable<string> Pending() =>
        Repository.ListedLines(PendingList).Select(line => line.Split('#', 2)[0].Trim());
}
