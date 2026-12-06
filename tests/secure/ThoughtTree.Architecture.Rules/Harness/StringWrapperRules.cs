using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using ThoughtTree.Architecture.Rules.Support;

namespace ThoughtTree.Architecture.Rules.Harness;

[Trait("Intent", "Secure")]
public sealed class StringWrapperRules
{
    private const string Guard = "ArgumentNullException.ThrowIfNull";

    private const string Empty = nameof(Empty);

    [Fact]
    public void Every_string_wrapper_in_src_guards_null_and_has_an_empty_value()
    {
        var offenders = Repository.Files("src", "*.cs").SelectMany(file => IncompleteWrappersIn(Repository.Relative(file), File.ReadAllText(file))).ToList();

        offenders.ShouldBeEmpty("guard null in the constructor and declare a static Empty (AGENTS.md section 4b, card A of docs/reviews/2026-12-06-editing-state-and-top-bar-fixes.md)");
    }

    [Theory]
    [InlineData("readonly record struct Label { private readonly string? text; public Label(string text) { this.text = text; } public static Label Empty { get; } = new(\"\"); }")]
    [InlineData("readonly record struct Label { private readonly string? text; public Label(string text) { ArgumentNullException.ThrowIfNull(text); this.text = text; } }")]
    public void A_wrapper_without_a_guard_or_without_Empty_is_found(string code)
    {
        IncompleteWrappersIn("A.cs", code).ShouldNotBeEmpty();
    }

    [Theory]
    [InlineData("readonly record struct Label { private readonly string? text; public Label(string text) { ArgumentNullException.ThrowIfNull(text); this.text = text; } public static Label Empty { get; } = new(\"\"); }")]
    [InlineData("readonly record struct Size { private readonly int value; public Size(int value) { this.value = value; } }")]
    [InlineData("readonly record struct Pair { private readonly string? first; private readonly string? second; }")]
    [InlineData("readonly record struct Key(string Value);")]
    public void A_complete_wrapper_or_another_value_type_passes(string code)
    {
        IncompleteWrappersIn("A.cs", code).ShouldBeEmpty();
    }

    private static IEnumerable<string> IncompleteWrappersIn(string file, string code) =>
        CSharpSyntaxTree.ParseText(code).GetRoot().DescendantNodes().OfType<RecordDeclarationSyntax>()
            .Where(record => record.IsKind(SyntaxKind.RecordStructDeclaration) && WrapsOneString(record))
            .Where(record => !GuardsNull(record) || !HasEmpty(record))
            .Select(record => $"{file}: {record.Identifier.ValueText}");

    private static bool WrapsOneString(RecordDeclarationSyntax record)
    {
        var instanceFields = record.Members.OfType<FieldDeclarationSyntax>()
            .Where(field => !field.Modifiers.Any(SyntaxKind.StaticKeyword) && !field.Modifiers.Any(SyntaxKind.ConstKeyword))
            .SelectMany(field => field.Declaration.Variables.Select(_ => field.Declaration.Type))
            .ToList();
        return instanceFields is [var type] && type.ToString().TrimEnd('?') == "string";
    }

    private static bool GuardsNull(RecordDeclarationSyntax record) =>
        record.Members.OfType<ConstructorDeclarationSyntax>().Any(constructor => constructor.ToString().Contains(Guard, StringComparison.Ordinal));

    private static bool HasEmpty(RecordDeclarationSyntax record) =>
        record.Members.OfType<PropertyDeclarationSyntax>()
            .Any(property => property.Identifier.ValueText == Empty && property.Modifiers.Any(SyntaxKind.StaticKeyword));
}
