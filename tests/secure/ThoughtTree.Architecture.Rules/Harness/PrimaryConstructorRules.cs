using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using ThoughtTree.Architecture.Rules.Support;

namespace ThoughtTree.Architecture.Rules.Harness;

/// <summary>
/// A class's primary-constructor parameters only assign readonly fields, which are then read through this.; records keep
/// their positional parameters (AGENTS.md section 4b, owner decision 2026-12-05).
/// </summary>
[Trait("Intent", "Secure")]
public sealed class PrimaryConstructorRules
{
    [Fact]
    public void No_class_in_src_uses_a_primary_constructor_parameter_outside_a_readonly_field_initialiser()
    {
        var offenders = Repository.Files("src", "*.cs").SelectMany(file => CapturedParametersIn(Repository.Relative(file), File.ReadAllText(file))).ToList();

        offenders.ShouldBeEmpty("assign the parameter to a readonly field and read the field through this. (AGENTS.md section 4b)");
    }

    [Theory]
    [InlineData("class Clock(int start) { public int Now() => start; }")]
    [InlineData("class Clock(int start) { private int now = start; }")]
    [InlineData("class Clock(int start) { private readonly int now = start; public int Later() => start + 1; }")]
    [InlineData("class Clock(int start) { public int Now { get; } = start; }")]
    public void A_parameter_captured_or_kept_in_a_writable_place_is_found(string code)
    {
        CapturedParametersIn("A.cs", code).ShouldNotBeEmpty();
    }

    [Theory]
    [InlineData("class Clock(int start) { private readonly int now = start; private readonly int next = start + 1; }")]
    [InlineData("class Clock(int start) { private readonly int start = start; public int Now() => this.start; }")]
    [InlineData("class Clock(int start) : Base(start) { }")]
    [InlineData("record Clock(int Start) { public int Next() => Start + 1; }")]
    [InlineData("class Clock { public Clock(int start) { } }")]
    public void Readonly_field_initialisers_base_arguments_and_records_pass(string code)
    {
        CapturedParametersIn("A.cs", code).ShouldBeEmpty();
    }

    private static IEnumerable<string> CapturedParametersIn(string file, string code)
    {
        var root = CSharpSyntaxTree.ParseText(code, new CSharpParseOptions(LanguageVersion.Latest)).GetRoot();
        foreach (var type in root.DescendantNodes().OfType<ClassDeclarationSyntax>().Where(type => type.ParameterList is not null))
        {
            var parameters = type.ParameterList!.Parameters.Select(parameter => parameter.Identifier.ValueText).ToHashSet(StringComparer.Ordinal);
            var uses = type.Members.SelectMany(member => member.DescendantNodes()).OfType<IdentifierNameSyntax>()
                .Where(name => parameters.Contains(name.Identifier.ValueText) && !IsMemberName(name) && !InReadonlyFieldInitialiser(name));
            foreach (var use in uses)
            {
                yield return $"{file}:{use.GetLocation().GetLineSpan().StartLinePosition.Line + 1} {type.Identifier.ValueText}({use.Identifier.ValueText})";
            }
        }
    }

    private static bool IsMemberName(IdentifierNameSyntax name) => name.Parent is MemberAccessExpressionSyntax access && access.Name == name;

    private static bool InReadonlyFieldInitialiser(SyntaxNode node) =>
        node.Ancestors().OfType<EqualsValueClauseSyntax>().Any(initialiser => initialiser.Parent is VariableDeclaratorSyntax
            && initialiser.Parent.Ancestors().OfType<FieldDeclarationSyntax>().FirstOrDefault() is { } field
            && field.Modifiers.Any(SyntaxKind.ReadOnlyKeyword));
}
