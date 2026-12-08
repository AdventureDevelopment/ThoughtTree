using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using ThoughtTree.Architecture.Rules.Support;

namespace ThoughtTree.Architecture.Rules.Harness;

[Trait("Intent", "Secure")]
public sealed class ConstructionRules
{
    private const string ApprovedList = "eng/approved-constructions.txt";

    private const string Separator = " :: ";

    [Fact]
    public void A_listed_type_is_constructed_only_in_its_listed_files_of_the_project()
    {
        var offenders = Approved()
            .GroupBy(entry => (entry.Type, Project: ProjectOf(entry.File)))
            .SelectMany(group => Repository.Files(group.Key.Project, "*.cs")
                .Select(Repository.Relative)
                .Where(file => !group.Any(entry => entry.File == file))
                .SelectMany(file => ConstructionsIn(file, File.ReadAllText(Repository.PathOf(file)), group.Key.Type)))
            .ToList();

        offenders.ShouldBeEmpty($"build the value through the one conversion listed in {ApprovedList} (AGENTS.md section 4b)");
    }

    [Fact]
    public void Every_listed_file_still_constructs_its_type()
    {
        var stale = Approved()
            .Where(entry => !File.Exists(Repository.PathOf(entry.File)) || !ConstructionsIn(entry.File, File.ReadAllText(Repository.PathOf(entry.File)), entry.Type).Any())
            .Select(entry => $"{entry.Type}{Separator}{entry.File}")
            .ToList();

        stale.ShouldBeEmpty($"remove stale lines from {ApprovedList}");
    }

    [Theory]
    [InlineData("class A { Widget B() => new Widget(1); }", 1)]
    [InlineData("class A { Widget B() => new(1); }", 1)]
    [InlineData("class A { Widget B { get { return new(1); } } }", 1)]
    [InlineData("class A { void B() { Widget widget = new(1); } }", 1)]
    [InlineData("class A { Gadget B() => new(1); void C() { var widget = Widget.Of(1); } }", 0)]
    public void Constructions_are_found(string code, int expected)
    {
        ConstructionsIn("A.cs", code, "Widget").Count().ShouldBe(expected);
    }

    private static IEnumerable<string> ConstructionsIn(string file, string code, string type) =>
        CSharpSyntaxTree.ParseText(code).GetRoot().DescendantNodes()
            .Where(node => node switch
            {
                ObjectCreationExpressionSyntax explicitCreation => NameOf(explicitCreation.Type) == type,
                ImplicitObjectCreationExpressionSyntax implicitCreation => TargetTypeOf(implicitCreation) == type,
                _ => false,
            })
            .Select(node => $"{file}:{node.GetLocation().GetLineSpan().StartLinePosition.Line + 1} {node}");

    private static string? TargetTypeOf(ImplicitObjectCreationExpressionSyntax creation) => creation.Parent switch
    {
        ArrowExpressionClauseSyntax or ReturnStatementSyntax => creation.Ancestors().Select(DeclaredTypeOf).FirstOrDefault(name => name is not null),
        EqualsValueClauseSyntax { Parent: VariableDeclaratorSyntax { Parent: VariableDeclarationSyntax declaration } } => NameOf(declaration.Type),
        _ => null,
    };

    private static string? DeclaredTypeOf(SyntaxNode node) => node switch
    {
        MethodDeclarationSyntax method => NameOf(method.ReturnType),
        PropertyDeclarationSyntax property => NameOf(property.Type),
        LocalFunctionStatementSyntax function => NameOf(function.ReturnType),
        _ => null,
    };

    private static string NameOf(TypeSyntax type) => type switch
    {
        QualifiedNameSyntax qualified => qualified.Right.Identifier.ValueText,
        NullableTypeSyntax nullable => NameOf(nullable.ElementType),
        _ => type.ToString(),
    };

    private static string ProjectOf(string file) => string.Join('/', file.Split('/').Take(2));

    private static IEnumerable<(string Type, string File)> Approved() =>
        Repository.ListedLines(ApprovedList)
            .Select(line => line.Split(Separator))
            .Select(parts => (parts[0], parts[1]));
}
