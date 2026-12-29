using System.Reflection;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using ThoughtTree.Architecture.Rules.Support;
using static ThoughtTree.Architecture.Rules.Support.SourceArchitecture;
using static ThoughtTree.Architecture.Rules.Support.SourceProjects;

namespace ThoughtTree.Architecture.Rules.Harness;

[Trait("Intent", "Secure")]
[Trait("ADR", "ADR-051")]
public sealed class TestIdListRules
{
    private const string Form = "IHaveTestIds";

    private const string List = "TestIds";

    [Fact]
    public void A_feature_hands_over_only_constant_test_ids()
    {
        var code = Repository.Files("src", "*.cs").Select(File.ReadAllText).ToList();

        BringingIn(Load(ClientProject)).Where(type => !HasOnlyConstants(type, code)).ShouldBeEmpty("list each test id as a constant or a literal, because the app log writes it down (ADR-051)");
    }

    [Fact]
    public void The_form_the_rule_looks_for_exists() =>
        Load(ClientProject).GetTypes().Where(type => type.IsInterface && type.Name == Form).ShouldHaveSingleItem($"name the renamed form in {nameof(TestIdListRules)}, or the rule finds nothing");

    [Theory]
    [InlineData("{ get; }", true)]
    [InlineData("{ get; set; }", false)]
    [InlineData("{ get; private set; }", false)]
    [InlineData("{ get; init; }", false)]
    public void A_list_that_can_be_replaced_is_found(string accessors, bool isConstant) =>
        HasOnlyConstants("Garden", ["class Garden : IHaveTestIds { public IReadOnlyList<string> TestIds => Ids.All; }", $"static class Ids {{ public const string Bed = \"bed\"; public static IReadOnlyList<string> All {accessors} = [Bed]; }}"]).ShouldBe(isConstant);

    [Fact]
    public void Every_type_that_hands_over_test_ids_is_found() =>
        BringingIn(typeof(TestIdListRules).Assembly).ShouldBe([nameof(PlantedByName), nameof(PlantedThroughAnotherForm)], ignoreOrder: true);

    [Theory]
    [InlineData("=> Ids.All;", "[Bed, \"path\"]", true)]
    [InlineData("=> [Ids.Bed, \"path\"];", "[]", true)]
    [InlineData("=> [];", "[]", true)]
    [InlineData("=> Ids.All;", "[Bed, Environment.UserName]", false)]
    [InlineData("=> Ids.All;", "[Bed, Open]", false)]
    [InlineData("=> Ids.All;", "[.. Others()]", false)]
    [InlineData("=> Ids.All;", "Others()", false)]
    [InlineData("=> [Ids.Open];", "[]", false)]
    [InlineData("=> [$\"{Environment.UserName}\"];", "[]", false)]
    [InlineData("{ get { return Others(); } }", "[]", false)]
    [InlineData("=> Unknown.All;", "[]", false)]
    public void An_open_text_among_the_test_ids_is_found(string testIds, string all, bool isConstant) =>
        HasOnlyConstants("Garden", [$"class Garden : IHaveTestIds {{ public IReadOnlyList<string> TestIds {testIds} }}", $"static class Ids {{ public const string Bed = \"bed\"; public static string Open = \"open\"; public static IReadOnlyList<string> All {{ get; }} = {all}; }}"]).ShouldBe(isConstant);

    private static IEnumerable<string> BringingIn(Assembly assembly) =>
        assembly.GetTypes().Where(type => !type.IsInterface && type.GetInterfaces().Any(form => form.Name == Form)).Select(type => type.Name);

    private static bool HasOnlyConstants(string bringing, IReadOnlyList<string> code)
    {
        var types = code.SelectMany(file => CSharpSyntaxTree.ParseText(file).GetRoot().DescendantNodes().OfType<TypeDeclarationSyntax>()).ToLookup(type => type.Identifier.ValueText);
        return IsAListOfConstants(ValueOf(bringing, List, types), bringing, types);
    }

    private static bool IsAListOfConstants(ExpressionSyntax? list, string inside, ILookup<string, TypeDeclarationSyntax> types) => list switch
    {
        CollectionExpressionSyntax listed => listed.Elements.All(element => element is ExpressionElementSyntax { Expression: var testId } && IsConstant(testId, inside, types)),
        MemberAccessExpressionSyntax { Expression: IdentifierNameSyntax owner } named => IsAListOfConstants(ValueOf(owner.Identifier.ValueText, named.Name.Identifier.ValueText, types) as CollectionExpressionSyntax, owner.Identifier.ValueText, types),
        _ => false,
    };

    private static bool IsConstant(ExpressionSyntax testId, string inside, ILookup<string, TypeDeclarationSyntax> types) => testId switch
    {
        LiteralExpressionSyntax => true,
        IdentifierNameSyntax name => IsAConstantOf(inside, name.Identifier.ValueText, types),
        MemberAccessExpressionSyntax { Expression: IdentifierNameSyntax owner } named => IsAConstantOf(owner.Identifier.ValueText, named.Name.Identifier.ValueText, types),
        _ => false,
    };

    private static bool IsAConstantOf(string owner, string name, ILookup<string, TypeDeclarationSyntax> types) =>
        types[owner].Any() && types[owner].All(type => type.Members.OfType<FieldDeclarationSyntax>()
            .Any(field => field.Modifiers.Any(SyntaxKind.ConstKeyword) && field.Declaration.Variables.Any(variable => variable.Identifier.ValueText == name)));

    private static bool CanBeReplaced(PropertyDeclarationSyntax property) =>
        property.AccessorList?.Accessors.Any(accessor => !accessor.IsKind(SyntaxKind.GetAccessorDeclaration)) ?? false;

    private static ExpressionSyntax? ValueOf(string owner, string property, ILookup<string, TypeDeclarationSyntax> types) =>
        types[owner].SelectMany(type => type.Members.OfType<PropertyDeclarationSyntax>()).Where(member => member.Identifier.ValueText == property && !CanBeReplaced(member))
            .Select(member => member.ExpressionBody?.Expression ?? member.Initializer?.Value).SingleOrDefault();

    private interface IHaveTestIds;

    private interface IAnotherForm : IHaveTestIds;

    private sealed class PlantedByName : IHaveTestIds;

    private sealed class PlantedThroughAnotherForm : IAnotherForm;
}
