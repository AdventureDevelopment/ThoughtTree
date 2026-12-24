using System.Text.RegularExpressions;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using ThoughtTree.Architecture.Rules.Support;

namespace ThoughtTree.Architecture.Rules.Harness;

[Trait("Intent", "Secure")]
public sealed partial class SpecHelperRules
{
    private const int LinesOfAClone = 3;

    private const string Assertion = "Should";

    private const string Recording = "Save";

    private const string ThenStep = "Then";

    private const string AndStep = "And";

    private const string GivenStep = "Given";

    private const string WhenStep = "When";

    private const string PathProjects = "eng/path-spec-projects.txt";

    [Fact]
    public void No_spec_helper_reads_a_script_result_by_property_name()
    {
        var offenders = MagicStringRules.SpecHelpers()
            .Where(file => File.ReadAllText(file).Contains("EvaluateAsync<JsonElement>", StringComparison.Ordinal))
            .Select(Repository.Relative)
            .ToList();

        offenders.ShouldBeEmpty("read a script result into a record, not by property names (AGENTS.md section 4a)");
    }

    [Fact]
    public void No_three_lines_repeat_between_page_scripts()
    {
        var scripts = Repository.Files("tests", "*Scripts.cs").Concat(Repository.Files("tests", "*.js")).Select(file => (Path: Repository.Relative(file), Code: File.ReadAllText(file)));

        ScriptClonesIn(scripts).ShouldBeEmpty("move the repeated lines into the shared page helpers (AGENTS.md section 4a)");
    }

    [Fact]
    public void Three_equal_lines_in_two_scripts_are_found()
    {
        const string script = "class A { const string First = \"\"\"\n  one();\n  two();\n  three();\n  \"\"\"; const string Second = \"\"\"\n  one();\n  two();\n  three();\n  \"\"\"; }";

        ScriptClonesIn([("A.cs", script)]).ShouldNotBeEmpty();
    }

    [Fact]
    public void Three_equal_lines_in_two_functions_of_a_script_file_are_found()
    {
        const string script = "function first() {\n  one();\n  two();\n  three();\n}\n\nfunction second() {\n  one();\n  two();\n  three();\n}\n";

        ScriptClonesIn([("a.js", script)]).ShouldNotBeEmpty();
    }

    [Fact]
    public void Two_equal_lines_in_two_scripts_pass()
    {
        const string script = "class A { const string First = \"\"\"\n  one();\n  two();\n  \"\"\"; const string Second = \"\"\"\n  one();\n  two();\n  \"\"\"; }";

        ScriptClonesIn([("A.cs", script)]).ShouldBeEmpty();
    }

    [Fact]
    public void No_then_step_acts()
    {
        var actions = ActionsOf(MagicStringRules.SpecHelpers().Select(File.ReadAllText));
        var offenders = Repository.Files(Path.Combine("tests", "specify"), "*Specs.cs")
            .SelectMany(file => ActingThenStepsIn(Repository.Relative(file), File.ReadAllText(file), actions))
            .ToList();

        offenders.ShouldBeEmpty("act in a When step and only assert in Then (AGENTS.md section 4a)");
    }

    [Theory]
    [InlineData("\"Then More is open\".x(() => device.Next().Open.ShouldBeTrue());", 1)]
    [InlineData("\"Then the line shows\".x(() => {}); \"And the next one too\".x(async () => await phone.TapAsync(\"a\"));", 1)]
    [InlineData("\"When the user goes down\".x(() => device.Next()); \"Then it is open\".x(() => device.Open.ShouldBeTrue());", 0)]
    [InlineData("\"Then the line shows\".x(async () => await phone.ShouldShowAsync(\"a\"));", 0)]
    public void Actions_in_then_steps_are_found(string steps, int expected)
    {
        const string helper = "class Device { public Device Next() => this; } class Phone { public async Task TapAsync(string a) { } public async Task ShouldShowAsync(string a) { } }";

        ActingThenStepsIn("A.cs", "class A { void B() { " + steps + " } }", ActionsOf([helper])).Count().ShouldBe(expected);
    }

    [Fact]
    public void No_when_step_names_two_actions()
    {
        var offenders = Repository.Files(Path.Combine("tests", "specify"), "*Specs.cs")
            .SelectMany(file => DoubleWhenStepsIn(Repository.Relative(file), File.ReadAllText(file)))
            .ToList();

        offenders.ShouldBeEmpty("give each action its own step or scenario (AGENTS.md section 4a)");
    }

    [Theory]
    [InlineData("\"When the file arrives, and the user closes it\".x(() => {});", 1)]
    [InlineData("\"When the user opens it\".x(() => {}); $\"And taps {name}, and then waits\".x(() => {});", 1)]
    [InlineData("\"Given a file that arrived, and then a closed sheet\".x(() => {}); \"When the user opens it\".x(() => {});", 0)]
    [InlineData("\"When the user opens a file with a title, and a note\".x(() => {}); \"Then it shows, and then it stays\".x(() => {});", 0)]
    public void When_steps_with_two_actions_are_found(string steps, int expected) =>
        DoubleWhenStepsIn("A.cs", "class A { void B() { " + steps + " } }").Count().ShouldBe(expected);

    [Fact]
    public void No_scenario_outside_the_path_projects_acts_again_after_a_then_step()
    {
        var pathProjects = Repository.ListedLines(PathProjects).ToList();
        var offenders = Repository.Files(Path.Combine("tests", "specify"), "*Specs.cs")
            .Select(Repository.Relative)
            .Where(file => !pathProjects.Any(project => file.StartsWith(project, StringComparison.Ordinal)))
            .SelectMany(file => MixedScenariosIn(file, File.ReadAllText(Repository.PathOf(file))))
            .ToList();

        offenders.ShouldBeEmpty($"give each behaviour its own scenario, and assert only in Then steps; only the projects in {PathProjects} may follow one path (AGENTS.md section 4a)");
    }

    [Fact]
    public void Every_path_project_exists()
    {
        Repository.ListedLines(PathProjects).Where(project => !Directory.Exists(Repository.PathOf(project))).ToList()
            .ShouldBeEmpty($"remove stale lines from {PathProjects}");
    }

    [Theory]
    [InlineData("\"When the user opens\".x(() => device.Open()); \"Then it is open\".x(() => device.Open.ShouldBeTrue()); \"When the user closes\".x(() => device.Close());", 1)]
    [InlineData("\"Given an open menu\".x(() => phone.ShouldShowMenu()); \"When the user closes\".x(() => device.Close());", 1)]
    [InlineData("\"When the user presses Down\".x(async () => { await phone.PressAsync(); await phone.ShouldShowMenuAsync(); });", 1)]
    [InlineData("\"Given an open menu\".x(() => device.Open()); \"When the user closes\".x(() => device.Close()); \"Then it is closed\".x(() => device.Open.ShouldBeFalse()); \"And nothing else\".x(() => device.Count.ShouldBe(0));", 0)]
    public void Scenarios_that_act_after_then_or_assert_before_it_are_found(string steps, int expected)
    {
        MixedScenariosIn("A.cs", "class A { [Scenario] void B() { " + steps + " } }").Count().ShouldBe(expected);
    }

    private static IEnumerable<string> MixedScenariosIn(string file, string code) =>
        CSharpSyntaxTree.ParseText(code).GetRoot().DescendantNodes().OfType<MethodDeclarationSyntax>()
            .Where(method => IsMixed(method.DescendantNodes().OfType<InvocationExpressionSyntax>().Where(IsStep).ToList()))
            .Select(method => $"{file}: {method.Identifier.ValueText}");

    private static bool IsMixed(List<InvocationExpressionSyntax> steps)
    {
        var kind = GivenStep;
        var thenSeen = false;
        foreach (var step in steps)
        {
            var firstWord = StepText(step).Split(' ', 2)[0];
            kind = firstWord == AndStep ? kind : firstWord;
            var asserts = step.ArgumentList.Arguments.SelectMany(argument => argument.DescendantNodes().OfType<InvocationExpressionSyntax>())
                .Any(invocation => CalledName(invocation)?.StartsWith(Assertion, StringComparison.Ordinal) ?? false);
            var actsAfterThen = thenSeen && kind == WhenStep;
            var assertsBeforeThen = asserts && kind is GivenStep or WhenStep;
            if (actsAfterThen || assertsBeforeThen)
            {
                return true;
            }

            thenSeen |= kind == ThenStep;
        }

        return false;
    }

    private static IEnumerable<string> ScriptClonesIn(IEnumerable<(string Path, string Code)> files)
    {
        var runs = files.SelectMany(file => ScriptsIn(file.Path, file.Code).SelectMany((script, index) => RunsIn(script).Select(run => (Script: $"{file.Path}#{index}", Run: run))));
        return runs.GroupBy(entry => entry.Run, StringComparer.Ordinal)
            .Where(group => group.Select(entry => entry.Script).Distinct().Count() > 1)
            .Select(group => $"{string.Join(", ", group.Select(entry => entry.Script).Distinct())}: {group.Key}");
    }

    private static IEnumerable<string> ScriptsIn(string path, string code) =>
        path.EndsWith(".js", StringComparison.Ordinal) ? TopLevelFunction().Split(code) : RawStringsIn(code);

    private static IEnumerable<string> RawStringsIn(string code) =>
        CSharpSyntaxTree.ParseText(code).GetRoot().DescendantTokens()
            .Where(token => token.IsKind(SyntaxKind.MultiLineRawStringLiteralToken) || token.IsKind(SyntaxKind.InterpolatedMultiLineRawStringStartToken))
            .Select(token => token.Parent?.ToString() ?? token.ValueText);

    private static IEnumerable<string> RunsIn(string script)
    {
        var lines = script.Split('\n').Select(line => line.Trim()).ToList();
        for (var start = 0; start + LinesOfAClone <= lines.Count; start++)
        {
            var run = lines.Skip(start).Take(LinesOfAClone).ToList();
            if (run.All(IsMeaningful))
            {
                yield return string.Join('\n', run);
            }
        }
    }

    private static bool IsMeaningful(string line) => line.Length > 3 && !line.Contains("\"\"\"", StringComparison.Ordinal);

    private static HashSet<string> ActionsOf(IEnumerable<string> helpers) =>
        helpers.SelectMany(code => CSharpSyntaxTree.ParseText(code).GetRoot().DescendantNodes().OfType<ClassDeclarationSyntax>())
            .SelectMany(type => type.Members.OfType<MethodDeclarationSyntax>()
                .Where(method => method.Modifiers.Any(SyntaxKind.PublicKeyword) && !method.Modifiers.Any(SyntaxKind.StaticKeyword))
                .Where(method => IsAction(type, method)))
            .Select(method => method.Identifier.ValueText)
            .ToHashSet(StringComparer.Ordinal);

    private static bool IsAction(ClassDeclarationSyntax type, MethodDeclarationSyntax method) =>
        method.ReturnType.ToString() == type.Identifier.ValueText
        || (method.ReturnType.ToString().StartsWith("Task", StringComparison.Ordinal) && IsUserStep(method));

    private static bool IsUserStep(MethodDeclarationSyntax method) =>
        !method.Identifier.ValueText.Contains(Assertion, StringComparison.Ordinal)
        && !method.Identifier.ValueText.StartsWith(Recording, StringComparison.Ordinal)
        && !method.ParameterList.Parameters.Any(parameter => parameter.Type?.ToString().StartsWith("Func", StringComparison.Ordinal) ?? false);

    private static IEnumerable<string> ActingThenStepsIn(string file, string code, HashSet<string> actions)
    {
        foreach (var method in CSharpSyntaxTree.ParseText(code).GetRoot().DescendantNodes().OfType<MethodDeclarationSyntax>())
        {
            var inThen = false;
            foreach (var step in method.DescendantNodes().OfType<InvocationExpressionSyntax>().Where(IsStep))
            {
                var text = StepText(step);
                var firstWord = text.Split(' ', 2)[0];
                inThen = firstWord == ThenStep || (firstWord == AndStep && inThen);
                var acting = step.ArgumentList.Arguments.SelectMany(argument => argument.DescendantNodes().OfType<InvocationExpressionSyntax>())
                    .Select(CalledName)
                    .Where(name => name is not null && actions.Contains(name));
                if (inThen && acting.Any())
                {
                    yield return $"{file}: {method.Identifier.ValueText}: \"{text}\"";
                }
            }
        }
    }

    private static IEnumerable<string> DoubleWhenStepsIn(string file, string code)
    {
        foreach (var method in CSharpSyntaxTree.ParseText(code).GetRoot().DescendantNodes().OfType<MethodDeclarationSyntax>())
        {
            var kind = GivenStep;
            foreach (var text in method.DescendantNodes().OfType<InvocationExpressionSyntax>().Where(IsStep).Select(StepText))
            {
                var firstWord = text.Split(' ', 2)[0];
                kind = firstWord == AndStep ? kind : firstWord;
                if (kind == WhenStep && SecondAction().IsMatch(text))
                {
                    yield return $"{file}: {method.Identifier.ValueText}: \"{text}\"";
                }
            }
        }
    }

    private static bool IsStep(InvocationExpressionSyntax invocation) =>
        invocation.Expression is MemberAccessExpressionSyntax { Name.Identifier.ValueText: "x", Expression: LiteralExpressionSyntax or InterpolatedStringExpressionSyntax };

    private static string StepText(InvocationExpressionSyntax step) =>
        Quotes().Replace(((MemberAccessExpressionSyntax)step.Expression).Expression.ToString(), string.Empty);

    private static string? CalledName(InvocationExpressionSyntax invocation) => invocation.Expression switch
    {
        MemberAccessExpressionSyntax access => access.Name.Identifier.ValueText,
        _ => null,
    };

    [GeneratedRegex("^\\$?\"|\"$")]
    private static partial Regex Quotes();

    [GeneratedRegex(", and (?:the user|then)\\b")]
    private static partial Regex SecondAction();

    [GeneratedRegex(@"^(?=function )", RegexOptions.Multiline)]
    private static partial Regex TopLevelFunction();
}
