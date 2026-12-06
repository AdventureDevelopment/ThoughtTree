using System.Text.RegularExpressions;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using ThoughtTree.Architecture.Rules.Support;

namespace ThoughtTree.Architecture.Rules.Harness;

[Trait("Intent", "Secure")]
public sealed partial class ComponentRules
{
    private const string ApprovedFields = "eng/approved-component-fields.txt";

    private const string ElementReference = nameof(ElementReference);

    [Fact]
    public void Component_code_behind_holds_no_state_of_its_own()
    {
        var approved = Repository.ListedLines(ApprovedFields).ToHashSet();
        var offenders = Repository.Files("src", "*.razor.cs")
            .SelectMany(file => MutableFieldsIn(Repository.Relative(file), File.ReadAllText(file)))
            .Where(field => !approved.Contains(field))
            .ToList();

        offenders.ShouldBeEmpty($"keep UI state in the application layer (ADR-041), or list the field in {ApprovedFields}");
    }

    [Fact]
    public void Every_approved_component_field_still_exists()
    {
        var existing = Repository.Files("src", "*.razor.cs")
            .SelectMany(file => MutableFieldsIn(Repository.Relative(file), File.ReadAllText(file)))
            .ToHashSet();

        Repository.ListedLines(ApprovedFields).Where(field => !existing.Contains(field)).ShouldBeEmpty($"remove stale lines from {ApprovedFields}");
    }

    [Theory]
    [InlineData("class A { private bool open; }", 1)]
    [InlineData("class A { private ElementReference field; }", 0)]
    [InlineData("class A { private readonly int size; private const string Name = \"a\"; }", 0)]
    public void Mutable_fields_other_than_element_references_are_found(string code, int expected)
    {
        MutableFieldsIn("A.razor.cs", code).Count().ShouldBe(expected);
    }

    [Fact]
    public void Every_component_markup_holds_only_the_design()
    {
        var components = Repository.Files("src", "*.razor");
        components.ShouldNotBeEmpty();

        var offenders = components.SelectMany(file => OffendersIn(Repository.Relative(file), File.ReadAllText(file))).ToList();

        offenders.ShouldBeEmpty("move code into the .razor.cs file and name conditions there (AGENTS.md section 4b)");
    }

    [Theory]
    [InlineData("<p>Hi</p>\n@code {\n}")]
    [InlineData("@functions {\n}")]
    [InlineData("<button @onclick=\"() => { this.Save(); this.Close(); }\">")]
    [InlineData("<button @onclick=\"() => this.Select(this.Next())\">")]
    [InlineData("@if (this.Items.Count > 0)\n{\n}")]
    [InlineData("@if (this.IsOpen && this.IsReady)\n{\n}")]
    [InlineData("@if (!this.IsOpen)\n{\n}")]
    [InlineData("@if (this.Entry is null)\n{\n}")]
    [InlineData("else if (this.Left == this.Right)\n{\n}")]
    public void Code_blocks_busy_event_lambdas_and_operators_in_conditions_are_found(string markup)
    {
        OffendersIn("A.razor", markup).ShouldNotBeEmpty();
    }

    [Theory]
    [InlineData("<button @onclick=\"() => this.Select(item)\">")]
    [InlineData("<button @onclick=\"this.Save\">")]
    [InlineData("@if (this.HasChildren)\n{\n}")]
    [InlineData("<p class=\"@this.RowClass\">a => b</p>")]
    public void Markup_bindings_and_named_conditions_pass(string markup)
    {
        OffendersIn("A.razor", markup).ShouldBeEmpty();
    }

    private static IEnumerable<string> MutableFieldsIn(string file, string code) =>
        CSharpSyntaxTree.ParseText(code).GetRoot().DescendantNodes().OfType<FieldDeclarationSyntax>()
            .Where(field => !field.Modifiers.Any(SyntaxKind.ReadOnlyKeyword) && !field.Modifiers.Any(SyntaxKind.ConstKeyword))
            .Where(field => field.Declaration.Type.ToString() != ElementReference)
            .SelectMany(field => field.Declaration.Variables)
            .Select(variable => $"{file} :: {variable.Identifier.Text}");

    private static IEnumerable<string> OffendersIn(string file, string markup) =>
        CodeBlock().Matches(markup).Select(match => $"{file}: {match.Value.Trim()} block")
            .Concat(EventLambda().Matches(markup).Where(match => Calls().Count(match.Groups["body"].Value) > 1)
                .Select(match => $"{file}: {match.Value} makes more than one call"))
            .Concat(Condition().Matches(markup).Where(match => Operator().IsMatch(match.Groups["condition"].Value))
                .Select(match => $"{file}: {match.Value} has an operator"));

    [GeneratedRegex(@"@(code|functions)\s*\{")]
    private static partial Regex CodeBlock();

    [GeneratedRegex(@"@on\w+=""\([^)]*\)\s*=>(?<body>[^""]*)""")]
    private static partial Regex EventLambda();

    [GeneratedRegex(@"\w\s*\(")]
    private static partial Regex Calls();

    [GeneratedRegex(@"(@|else\s+)if\s*\((?<condition>[^\r\n]*)\)\s*$", RegexOptions.Multiline)]
    private static partial Regex Condition();

    [GeneratedRegex(@"&&|\|\||[=!<>]=|[<>!]|\bis\b|\?")]
    private static partial Regex Operator();
}
