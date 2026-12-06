using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using ThoughtTree.Architecture.Rules.Support;

namespace ThoughtTree.Architecture.Rules.Harness;

[Trait("Intent", "Secure")]
public sealed class StateSwitchRules
{
    private const string EnumDeclaration = "enum Colour { Red, Green }\n";

    private static readonly HashSet<string> SourceEnums = ["Colour"];

    [Fact]
    public void No_switch_over_a_source_enum_has_a_catch_all_arm()
    {
        var files = Repository.Files("src", "*.cs").Select(file => (Path: Repository.Relative(file), Code: File.ReadAllText(file))).ToList();
        var enums = files.SelectMany(file => EnumNamesIn(file.Code)).ToHashSet(StringComparer.Ordinal);

        var offenders = files.SelectMany(file => CatchAllArmsIn(file.Path, file.Code, enums)).ToList();

        offenders.ShouldBeEmpty("name every value instead of `_` or `default` (AGENTS.md section 4b)");
    }

    [Fact]
    public void No_source_enum_value_is_compared_with_an_equality_operator()
    {
        var files = Repository.Files("src", "*.cs").Select(file => (Path: Repository.Relative(file), Code: File.ReadAllText(file))).ToList();
        var enums = files.SelectMany(file => EnumNamesIn(file.Code)).ToHashSet(StringComparer.Ordinal);

        var offenders = files.SelectMany(file => EqualityComparisonsIn(file.Path, file.Code, enums)).ToList();

        offenders.ShouldBeEmpty("branch on a state with a switch expression that names every value (AGENTS.md section 4b)");
    }

    [Theory]
    [InlineData("var red = colour == Colour.Red;")]
    [InlineData("var notGreen = Colour.Green != colour;")]
    public void An_equality_comparison_with_a_named_value_is_found(string code)
    {
        EqualityComparisonsIn("A.cs", EnumDeclaration + code, SourceEnums).ShouldNotBeEmpty();
    }

    [Theory]
    [InlineData("var red = colour switch { Colour.Red => true, Colour.Green => false };")]
    [InlineData("var same = count == other.Count;")]
    [InlineData("var empty = text == string.Empty;")]
    public void A_switch_or_a_comparison_of_other_things_passes(string code)
    {
        EqualityComparisonsIn("A.cs", EnumDeclaration + code, SourceEnums).ShouldBeEmpty();
    }

    [Theory]
    [InlineData("var light = colour switch { Colour.Red => 1, _ => 0 };")]
    [InlineData("var light = colour switch { Colour.Red or Colour.Green => 1, _ => 0 };")]
    [InlineData("switch (colour) { case Colour.Red: break; default: break; }")]
    public void A_catch_all_next_to_named_values_is_found(string code)
    {
        CatchAllArmsIn("A.cs", EnumDeclaration + code, SourceEnums).ShouldNotBeEmpty();
    }

    [Theory]
    [InlineData("var light = colour switch { Colour.Red => 1, Colour.Green => 0 };")]
    [InlineData("switch (colour) { case Colour.Red: break; case Colour.Green: break; }")]
    [InlineData("var size = shape switch { Circle circle => 1, _ => 0 };")]
    [InlineData("var size = count switch { 0 => 1, _ => 0 };")]
    public void Every_named_value_or_a_switch_over_other_things_passes(string code)
    {
        CatchAllArmsIn("A.cs", EnumDeclaration + code, SourceEnums).ShouldBeEmpty();
    }

    private static IEnumerable<string> EnumNamesIn(string code) =>
        Parse(code).DescendantNodes().OfType<EnumDeclarationSyntax>().Select(declaration => declaration.Identifier.ValueText);

    private static IEnumerable<string> CatchAllArmsIn(string file, string code, IReadOnlySet<string> enums)
    {
        var root = Parse(code);
        var expressionArms = root.DescendantNodes().OfType<SwitchExpressionSyntax>()
            .Where(switchExpression => switchExpression.Arms.Any(arm => NamesAValueOf(arm.Pattern, enums)))
            .SelectMany(switchExpression => switchExpression.Arms.Where(arm => arm.Pattern is DiscardPatternSyntax && arm.WhenClause is null))
            .Select(arm => arm.Pattern as SyntaxNode);
        var statementLabels = root.DescendantNodes().OfType<SwitchStatementSyntax>()
            .Where(switchStatement => switchStatement.Sections.SelectMany(section => section.Labels).Any(label => NamesAValueOf(label, enums)))
            .SelectMany(switchStatement => switchStatement.Sections.SelectMany(section => section.Labels).OfType<DefaultSwitchLabelSyntax>())
            .Select(label => label as SyntaxNode);

        return expressionArms.Concat(statementLabels)
            .Select(node => $"{file}:{node.GetLocation().GetLineSpan().StartLinePosition.Line + 1}");
    }

    private static IEnumerable<string> EqualityComparisonsIn(string file, string code, IReadOnlySet<string> enums) =>
        Parse(code).DescendantNodes().OfType<BinaryExpressionSyntax>()
            .Where(comparison => comparison.IsKind(SyntaxKind.EqualsExpression) || comparison.IsKind(SyntaxKind.NotEqualsExpression))
            .Where(comparison => IsAValueOf(comparison.Left, enums) || IsAValueOf(comparison.Right, enums))
            .Select(comparison => $"{file}:{comparison.GetLocation().GetLineSpan().StartLinePosition.Line + 1}");

    private static bool IsAValueOf(ExpressionSyntax operand, IReadOnlySet<string> enums) =>
        operand is MemberAccessExpressionSyntax { Expression: IdentifierNameSyntax { Identifier.ValueText: var typeName } } && enums.Contains(typeName);

    private static bool NamesAValueOf(SyntaxNode node, IReadOnlySet<string> enums) =>
        node.DescendantNodesAndSelf().OfType<MemberAccessExpressionSyntax>()
            .Any(access => access.Expression is IdentifierNameSyntax { Identifier.ValueText: var typeName } && enums.Contains(typeName));

    private static SyntaxNode Parse(string code) =>
        CSharpSyntaxTree.ParseText(code, new CSharpParseOptions(LanguageVersion.Latest, kind: SourceCodeKind.Script)).GetRoot();
}
