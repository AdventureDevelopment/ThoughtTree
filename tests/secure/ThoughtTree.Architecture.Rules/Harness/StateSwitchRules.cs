using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using ThoughtTree.Architecture.Rules.Support;

namespace ThoughtTree.Architecture.Rules.Harness;

[Trait("Intent", "Secure")]
public sealed class StateSwitchRules
{
    private const string EnumDeclaration = "enum Colour { Red, Green }\n";

    private const string ClosedRecordDeclaration =
        "abstract record Light { private protected Light() { } }\nsealed record Red : Light;\nsealed record Green : Light;\n";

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

    [Fact]
    public void No_switch_over_a_closed_record_names_its_cases()
    {
        var files = Repository.Files("src", "*.cs").Select(file => (Path: Repository.Relative(file), Code: File.ReadAllText(file))).ToList();
        var cases = ClosedRecordCasesIn(files.Select(file => file.Code));

        var offenders = files.SelectMany(file => CaseSwitchesIn(file.Path, file.Code, cases)).ToList();

        offenders.ShouldBeEmpty("branch on a closed record through its members; a switch over its cases needs `_`, which hides a new case (AGENTS.md section 4b)");
    }

    [Fact]
    public void No_type_test_or_comparison_names_a_case_of_a_closed_record()
    {
        var files = Repository.Files("src", "*.cs").Select(file => (Path: Repository.Relative(file), Code: File.ReadAllText(file))).ToList();
        var codes = files.Select(file => file.Code).ToList();
        var cases = ClosedRecordCasesIn(codes);
        var closedRecords = ClosedRecordsIn(codes);

        var offenders = files.SelectMany(file => CaseTestsIn(file.Path, file.Code, cases, closedRecords)).ToList();

        offenders.ShouldBeEmpty("ask a closed record through its members; `is` or `==` with a case stays false for a new case (AGENTS.md section 4b)");
    }

    [Fact]
    public void Every_abstract_record_with_only_sealed_cases_in_its_project_is_closed()
    {
        var files = Repository.Files("src", "*.cs").Select(file => (Project: ProjectOf(Repository.Relative(file)), Code: File.ReadAllText(file))).ToList();

        var offenders = OpenRecordsWithSealedCases(files).ToList();

        offenders.ShouldBeEmpty("give the abstract record a `private protected` constructor, so its cases are closed (AGENTS.md section 4b)");
    }

    [Theory]
    [InlineData("var light = state switch { Red => 1, _ => 0 };")]
    [InlineData("var light = state switch { Green green => 1, Light => 0 };")]
    [InlineData("switch (state) { case Red: break; default: break; }")]
    public void A_switch_over_the_cases_of_a_closed_record_is_found(string code)
    {
        var cases = ClosedRecordCasesIn([ClosedRecordDeclaration]);

        CaseSwitchesIn("A.cs", ClosedRecordDeclaration + code, cases).ShouldNotBeEmpty();
    }

    [Theory]
    [InlineData("abstract record Shape;\nsealed record Circle : Shape;\nvar size = shape switch { Circle => 1, _ => 0 };")]
    [InlineData("enum Paint { Red, Green }\nvar light = paint switch { Paint.Red => 1, Paint.Green => 0 };")]
    [InlineData("var size = count switch { 0 => 1, _ => 0 };")]
    public void A_switch_over_an_open_record_or_a_type_test_passes(string code)
    {
        var cases = ClosedRecordCasesIn([ClosedRecordDeclaration + code]);

        CaseSwitchesIn("A.cs", ClosedRecordDeclaration + code, cases).ShouldBeEmpty();
    }

    [Theory]
    [InlineData("var light = state is Red;")]
    [InlineData("var light = state is not Green;")]
    [InlineData("var light = state is Red red && red.On;")]
    [InlineData("var light = state is { Shown: Green };")]
    [InlineData("abstract record Lamp { private protected Lamp() { } public sealed record Lit : Lamp; }\nvar on = lamp is Lamp.Lit;")]
    [InlineData("abstract record Lamp { private protected Lamp() { } public static Lamp Off { get; } = new Dark(); private sealed record Dark : Lamp; }\nvar off = lamp == Lamp.Off;")]
    [InlineData("abstract record Lamp { private protected Lamp() { } public static Lamp Off { get; } = new Dark(); private sealed record Dark : Lamp; }\nvar on = Lamp.Off != lamp;")]
    public void A_type_test_or_a_comparison_with_a_case_of_a_closed_record_is_found(string code)
    {
        var codes = new[] { ClosedRecordDeclaration + code };

        CaseTestsIn("A.cs", ClosedRecordDeclaration + code, ClosedRecordCasesIn(codes), ClosedRecordsIn(codes)).ShouldNotBeEmpty();
    }

    [Theory]
    [InlineData("abstract record Shape;\nsealed record Circle : Shape;\nvar round = shape is Circle;")]
    [InlineData("var light = state is { } shown;")]
    [InlineData("var light = state.Mode == Mode.Red;")]
    [InlineData("var light = question is Question.Red;")]
    [InlineData("var same = state == other;")]
    public void A_type_test_of_an_open_record_or_a_comparison_of_other_things_passes(string code)
    {
        var codes = new[] { ClosedRecordDeclaration + code };

        CaseTestsIn("A.cs", ClosedRecordDeclaration + code, ClosedRecordCasesIn(codes), ClosedRecordsIn(codes)).ShouldBeEmpty();
    }

    [Theory]
    [InlineData("abstract record Light;\nsealed record Red : Light;\nsealed record Green : Light;")]
    [InlineData("abstract record Light { protected Light() { } }\nsealed record Red : Light;")]
    public void An_abstract_record_with_only_sealed_cases_and_no_private_protected_constructor_is_found(string code)
    {
        OpenRecordsWithSealedCases([("Project", code)]).ShouldNotBeEmpty();
    }

    [Theory]
    [InlineData("abstract record Light { private protected Light() { } }\nsealed record Red : Light;")]
    [InlineData("abstract record Light;\nsealed record Red : Light;\nrecord Green : Light;")]
    [InlineData("abstract record Light;")]
    [InlineData("abstract record Event(string Id);\nsealed record Created(string Id) : Event(Id);")]
    public void A_closed_record_an_open_one_or_a_positional_one_passes(string code)
    {
        OpenRecordsWithSealedCases([("Project", code)]).ShouldBeEmpty();
    }

    [Fact]
    public void An_abstract_record_with_a_sealed_case_in_another_project_passes()
    {
        OpenRecordsWithSealedCases([("One", "abstract record Light;"), ("Two", "sealed record Red : Light;")]).ShouldBeEmpty();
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

    private static HashSet<string> ClosedRecordCasesIn(IEnumerable<string> codes)
    {
        var records = codes.SelectMany(code => Parse(code).DescendantNodes().OfType<RecordDeclarationSyntax>()).ToList();
        var cases = records
            .Where(record => record.Modifiers.Any(SyntaxKind.AbstractKeyword) && record.Members.OfType<ConstructorDeclarationSyntax>().Any(IsPrivateProtected))
            .Select(record => record.Identifier.ValueText)
            .ToHashSet(StringComparer.Ordinal);
        var grown = true;
        while (grown)
        {
            var derived = records.Where(record => BaseNamesOf(record).Any(cases.Contains)).Select(record => record.Identifier.ValueText).ToList();
            grown = derived.Any(name => cases.Add(name));
        }

        return cases;
    }

    private static HashSet<string> ClosedRecordsIn(IEnumerable<string> codes) =>
        codes.SelectMany(code => Parse(code).DescendantNodes().OfType<RecordDeclarationSyntax>())
            .Where(IsClosed)
            .Select(record => record.Identifier.ValueText)
            .ToHashSet(StringComparer.Ordinal);

    private static bool IsClosed(RecordDeclarationSyntax record) =>
        record.Modifiers.Any(SyntaxKind.AbstractKeyword) && record.Members.OfType<ConstructorDeclarationSyntax>().Any(IsPrivateProtected);

    private static IEnumerable<string> OpenRecordsWithSealedCases(IEnumerable<(string Project, string Code)> files)
    {
        var records = files.SelectMany(file => Parse(file.Code).DescendantNodes().OfType<RecordDeclarationSyntax>().Select(record => (file.Project, Record: record))).ToList();
        return records
            .Where(candidate => candidate.Record.Modifiers.Any(SyntaxKind.AbstractKeyword) && candidate.Record.ParameterList is null && !IsClosed(candidate.Record))
            .Select(candidate => (candidate.Project, Name: candidate.Record.Identifier.ValueText,
                Cases: records.Where(derived => BaseNamesOf(derived.Record).Contains(candidate.Record.Identifier.ValueText)).ToList()))
            .Where(candidate => candidate.Cases.Count > 0 && candidate.Cases.All(derived => derived.Project == candidate.Project && IsSealedOrAbstract(derived.Record)))
            .Select(candidate => $"{candidate.Project}: {candidate.Name}");
    }

    private static bool IsSealedOrAbstract(RecordDeclarationSyntax record) =>
        record.Modifiers.Any(SyntaxKind.SealedKeyword) || record.Modifiers.Any(SyntaxKind.AbstractKeyword);

    private static string ProjectOf(string relativePath) => string.Join('/', relativePath.Split('/', '\\').Take(2));

    private static IEnumerable<string> CaseTestsIn(string file, string code, IReadOnlySet<string> cases, IReadOnlySet<string> closedRecords)
    {
        var root = Parse(code);
        var typeTests = root.DescendantNodes().OfType<IsPatternExpressionSyntax>().Select(test => test.Pattern as SyntaxNode)
            .Concat(root.DescendantNodes().OfType<BinaryExpressionSyntax>().Where(test => test.IsKind(SyntaxKind.IsExpression)).Select(test => test.Right))
            .Where(pattern => pattern.DescendantNodesAndSelf().OfType<IdentifierNameSyntax>().Any(name => NamesACase(name, cases) && !IsQualifiedByAnother(name, closedRecords)));
        var comparisons = root.DescendantNodes().OfType<BinaryExpressionSyntax>()
            .Where(comparison => comparison.IsKind(SyntaxKind.EqualsExpression) || comparison.IsKind(SyntaxKind.NotEqualsExpression))
            .Where(comparison => IsAValueOf(comparison.Left, closedRecords) || IsAValueOf(comparison.Right, closedRecords))
            .Select(comparison => comparison as SyntaxNode);

        return typeTests.Concat(comparisons)
            .Select(node => $"{file}:{node.GetLocation().GetLineSpan().StartLinePosition.Line + 1}");
    }

    private static bool IsQualifiedByAnother(IdentifierNameSyntax name, IReadOnlySet<string> closedRecords) =>
        name.Parent is QualifiedNameSyntax { Left: IdentifierNameSyntax { Identifier.ValueText: var qualifier } } qualified
        && qualified.Right == name
        && !closedRecords.Contains(qualifier);

    private static bool NamesACase(IdentifierNameSyntax name, IReadOnlySet<string> cases) =>
        cases.Contains(name.Identifier.ValueText) && !IsAMemberName(name);

    private static bool IsAMemberName(IdentifierNameSyntax name) =>
        name.Parent is MemberAccessExpressionSyntax access && access.Name == name;

    private static bool IsPrivateProtected(ConstructorDeclarationSyntax constructor) =>
        constructor.Modifiers.Any(SyntaxKind.PrivateKeyword) && constructor.Modifiers.Any(SyntaxKind.ProtectedKeyword);

    private static IEnumerable<string> BaseNamesOf(RecordDeclarationSyntax record) =>
        record.BaseList?.Types.Select(baseType => baseType.Type).OfType<SimpleNameSyntax>().Select(name => name.Identifier.ValueText) ?? [];

    private static IEnumerable<string> CaseSwitchesIn(string file, string code, IReadOnlySet<string> cases)
    {
        var root = Parse(code);
        var patterns = root.DescendantNodes().OfType<SwitchExpressionArmSyntax>().Select(arm => arm.Pattern as SyntaxNode)
            .Concat(root.DescendantNodes().OfType<CasePatternSwitchLabelSyntax>().Select(label => label.Pattern))
            .Concat(root.DescendantNodes().OfType<CaseSwitchLabelSyntax>().Select(label => label.Value));

        return patterns
            .Where(pattern => pattern.DescendantNodesAndSelf().OfType<IdentifierNameSyntax>().Any(name => NamesACase(name, cases)))
            .Select(pattern => $"{file}:{pattern.GetLocation().GetLineSpan().StartLinePosition.Line + 1}");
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
