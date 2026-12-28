using System.Text.RegularExpressions;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using ThoughtTree.Architecture.Rules.Support;

namespace ThoughtTree.Architecture.Rules.Harness;

[Trait("Intent", "Secure")]
[Trait("ADR", "ADR-051")]
public sealed partial class LogLineRules
{
    private const string AreaList = "eng/log-areas.txt";

    private const string CommandList = "eng/logged-commands.txt";

    private const string LineSourceList = "eng/approved-log-line-sources.txt";

    private const string QuietMark = "quiet ";

    private const char BeforeTheReason = '#';

    private const string Named = "Of";

    private static readonly string[] NamedTypes = ["LogLine", "CommandName"];

    private const string LineClass = "Lines";

    private static readonly string[] Telling = ["Did", "Caused"];

    private static readonly string[] Commanding = [.. Telling, "Act", "Change"];

    [Fact]
    public void Every_line_is_named_by_a_fixed_area_and_action()
    {
        var areas = Repository.ListedLines(AreaList).ToHashSet(StringComparer.Ordinal);
        var lineSources = Repository.ListedLines(LineSourceList).ToHashSet(StringComparer.Ordinal);
        Sources().Where(file => !lineSources.Contains(file.Path)).SelectMany(file => MisnamedIn(file.Path, file.Code, areas))
            .ShouldBeEmpty($"write the name as a literal area.action, with an area of {AreaList} (ADR-051)");
    }

    [Fact]
    public void Every_listed_line_source_still_makes_a_line_from_a_name() =>
        Repository.ListedLines(LineSourceList).Where(file => !File.Exists(Repository.PathOf(file)) || NamesIn(File.ReadAllText(Repository.PathOf(file))).All(name => name is LiteralExpressionSyntax))
            .ShouldBeEmpty($"remove stale lines from {LineSourceList}");

    [Fact]
    public void No_two_lines_share_a_name() =>
        Repeated(Sources().SelectMany(file => NamesIn(file.Code).Select(name => name.ToString())))
            .ShouldBeEmpty("two different actions need two names (ADR-051)");

    [Fact]
    public void No_two_commands_share_a_line() =>
        Repeated(Sources().SelectMany(file => LinesOfCommandsIn(file.Code)))
            .ShouldBeEmpty("give each command a line of its own (ADR-051)");

    [Fact]
    public void Every_public_command_names_itself_in_the_log()
    {
        var listed = Listed().ToList();
        var quiet = listed.Where(IsQuiet).Select(line => line[QuietMark.Length..].Trim()).ToHashSet(StringComparer.Ordinal);
        listed.Where(line => !IsQuiet(line)).SelectMany(file => SilentIn(File.ReadAllText(Repository.PathOf(file)))).Where(command => !quiet.Contains(command))
            .ShouldBeEmpty($"tell the log what the command is, or list it as quiet in {CommandList} (ADR-051)");
    }

    [Fact]
    public void Every_quiet_command_exists_and_is_silent()
    {
        var silent = Listed().Where(line => !IsQuiet(line)).SelectMany(file => SilentIn(File.ReadAllText(Repository.PathOf(file)))).ToHashSet(StringComparer.Ordinal);
        Listed().Where(IsQuiet).Select(line => line[QuietMark.Length..].Trim()).Where(command => !silent.Contains(command))
            .ShouldBeEmpty($"remove stale lines from {CommandList}");
    }

    [Theory]
    [InlineData("LogLine.Of(\"page.open\")", 0)]
    [InlineData("LogLine.Of(\"page.open.start\")", 0)]
    [InlineData("LogLine.Of(\"page.open.later\")", 1)]
    [InlineData("LogLine.Of(\"open\")", 1)]
    [InlineData("LogLine.Of(\"garden.open\")", 1)]
    [InlineData("LogLine.Of(\"page.Open\")", 1)]
    [InlineData("LogLine.Of(title)", 1)]
    [InlineData("LogLine.Of($\"page.{title}\")", 1)]
    [InlineData("CommandName.Of(\"page.open\")", 0)]
    [InlineData("CommandName.Of(\"open\")", 1)]
    [InlineData("CommandName.Of(title)", 1)]
    public void Misnamed_lines_are_found(string call, int expected) =>
        MisnamedIn("A.cs", $"class A {{ object B = {call}; }}", ["page"]).Count().ShouldBe(expected);

    [Theory]
    [InlineData("this.Act(PageLines.Open, () => 1); this.log.Did(PageLines.Close);", 0)]
    [InlineData("this.Act(PageLines.Open, () => 1); this.log.Did(PageLines.Open);", 1)]
    [InlineData("this.Act(PageLines.Of(one), () => 1); this.log.Did(PageLines.Of(two));", 1)]
    [InlineData("this.log.Did(action); this.log.Did(action);", 0)]
    public void Shared_lines_are_found(string body, int expected) =>
        Repeated(LinesOfCommandsIn($"class A {{ void B() {{ {body} }} }}")).Count().ShouldBe(expected);

    [Theory]
    [InlineData("public void B() => this.log.Did(line);", 0)]
    [InlineData("public void B() => this.C(); private void C() => this.log.Did(line);", 0)]
    [InlineData("public void B() => this.C(); private void C() { }", 1)]
    [InlineData("public void B() => this.state.C(); public void C() => this.log.Did(line);", 1)]
    [InlineData("private void B() { }", 0)]
    public void Silent_commands_are_found(string members, int expected) => SilentIn($"class A {{ {members} }}").Count().ShouldBe(expected);

    private static IEnumerable<string> MisnamedIn(string file, string code, HashSet<string> areas) =>
        NamesIn(code).Where(name => !IsWellNamed(name, areas)).Select(name => $"{file}: {name}");

    private static bool IsWellNamed(ExpressionSyntax name, HashSet<string> areas) =>
        name is LiteralExpressionSyntax { Token.ValueText: var text } && AreaAndAction().Match(text) is { Success: true } match && areas.Contains(match.Groups["area"].Value);

    private static IEnumerable<ExpressionSyntax> NamesIn(string code) =>
        CallsIn(code).Where(call => call.Expression is MemberAccessExpressionSyntax { Expression: IdentifierNameSyntax { Identifier.ValueText: var type }, Name.Identifier.ValueText: Named } && NamedTypes.Contains(type))
            .Select(call => call.ArgumentList.Arguments.Single().Expression);

    private static IEnumerable<string> LinesOfCommandsIn(string code) =>
        CallsIn(code).Where(call => Commanding.Contains(NameOf(call)) && call.ArgumentList.Arguments.Count > 0)
            .Select(call => call.ArgumentList.Arguments[0].Expression)
            .Select(line => line is InvocationExpressionSyntax made ? made.Expression : line)
            .OfType<MemberAccessExpressionSyntax>()
            .Where(line => line.Expression is IdentifierNameSyntax { Identifier.ValueText: var owner } && owner.EndsWith(LineClass, StringComparison.Ordinal))
            .Select(line => line.ToString());

    private static IEnumerable<string> SilentIn(string code)
    {
        foreach (var type in CSharpSyntaxTree.ParseText(code).GetRoot().DescendantNodes().OfType<ClassDeclarationSyntax>().Where(type => type.Parent is not TypeDeclarationSyntax))
        {
            var methods = type.Members.OfType<MethodDeclarationSyntax>().ToList();
            var telling = methods.Where(method => CallsIn(method).Select(NameOf).Any(Telling.Contains)).Select(NameOf).ToHashSet(StringComparer.Ordinal);
            while (methods.Any(method => !telling.Contains(NameOf(method)) && CallsOnItself(method).Any(telling.Contains)))
            {
                telling.UnionWith(methods.Where(method => CallsOnItself(method).Any(telling.Contains)).Select(NameOf));
            }

            foreach (var silent in methods.Where(method => method.Modifiers.Any(SyntaxKind.PublicKeyword) && !telling.Contains(NameOf(method))))
            {
                yield return $"{type.Identifier.ValueText}.{NameOf(silent)}";
            }
        }
    }

    private static IEnumerable<string> CallsOnItself(MethodDeclarationSyntax method) =>
        CallsIn(method).Where(call => call.Expression is MemberAccessExpressionSyntax { Expression: ThisExpressionSyntax }).Select(NameOf);

    private static string NameOf(MethodDeclarationSyntax method) => method.Identifier.ValueText;

    private static string NameOf(InvocationExpressionSyntax call) => call.Expression switch
    {
        MemberAccessExpressionSyntax member => member.Name.Identifier.ValueText,
        IdentifierNameSyntax name => name.Identifier.ValueText,
        _ => "",
    };

    private static IEnumerable<InvocationExpressionSyntax> CallsIn(string code) => CallsIn(CSharpSyntaxTree.ParseText(code).GetRoot());

    private static IEnumerable<InvocationExpressionSyntax> CallsIn(SyntaxNode node) => node.DescendantNodes().OfType<InvocationExpressionSyntax>();

    private static IEnumerable<string> Repeated(IEnumerable<string> names) => names.GroupBy(name => name, StringComparer.Ordinal).Where(group => group.Count() > 1).Select(group => group.Key);

    private static bool IsQuiet(string line) => line.StartsWith(QuietMark, StringComparison.Ordinal);

    private static IEnumerable<string> Listed() => Repository.ListedLines(CommandList).Select(line => line.Split(BeforeTheReason)[0].Trim());

    private static IEnumerable<(string Path, string Code)> Sources() =>
        Repository.Files("src", "*.cs").Select(file => (Repository.Relative(file), File.ReadAllText(file)));

    [GeneratedRegex(@"\A(?<area>[a-z]+)\.[a-z]+(-[a-z]+)*(\.(start|progress|end))?\z")]
    private static partial Regex AreaAndAction();
}
