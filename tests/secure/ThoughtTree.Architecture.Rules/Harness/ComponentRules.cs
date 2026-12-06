using System.Text.RegularExpressions;
using ThoughtTree.Architecture.Rules.Support;

namespace ThoughtTree.Architecture.Rules.Harness;

[Trait("Intent", "Secure")]
public sealed partial class ComponentRules
{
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
