using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using ThoughtTree.Architecture.Rules.Support;

namespace ThoughtTree.Architecture.Rules.Harness;

[Trait("Intent", "Secure")]
public sealed class MemberOrderRules
{
    [Fact]
    public void Members_of_one_kind_go_public_first_and_static_before_instance()
    {
        var offenders = Repository.Files("src", "*.cs")
            .SelectMany(file => MisplacedIn(Repository.Relative(file), File.ReadAllText(file)))
            .ToList();

        offenders.ShouldBeEmpty("order members of one kind by access, public first, and static before instance (AGENTS.md section 4b)");
    }

    [Theory]
    [InlineData("class A { private void B() { } public void C() { } }")]
    [InlineData("class A { public void B() { } public static void C() { } }")]
    [InlineData("class A { private int b; public int c; }")]
    public void A_misplaced_member_is_found(string code)
    {
        MisplacedIn("A.cs", code).ShouldNotBeEmpty();
    }

    [Theory]
    [InlineData("class A { public static void B() { } public void C() { } private static void D() { } private void E() { } }")]
    [InlineData("class A { private const int B = 1; private readonly int c; public int D => c; private void E() { } }")]
    public void Ordered_members_pass(string code)
    {
        MisplacedIn("A.cs", code).ShouldBeEmpty();
    }

    private static IEnumerable<string> MisplacedIn(string file, string code) =>
        CSharpSyntaxTree.ParseText(code).GetRoot().DescendantNodes().OfType<TypeDeclarationSyntax>()
            .SelectMany(type => type.Members.Where(member => member is not BaseTypeDeclarationSyntax).GroupBy(member => member.Kind())
                .SelectMany(kind => kind.Zip(kind.Skip(1)))
                .Where(pair => RankOf(pair.First).CompareTo(RankOf(pair.Second)) > 0)
                .Select(pair => $"{file}:{pair.Second.GetLocation().GetLineSpan().StartLinePosition.Line + 1} {type.Identifier.ValueText}"));

    private static (int Access, int Instance) RankOf(MemberDeclarationSyntax member)
    {
        var modifiers = member.Modifiers;
        var access = modifiers.Any(SyntaxKind.PublicKeyword) ? 0
            : modifiers.Any(SyntaxKind.InternalKeyword) && modifiers.Any(SyntaxKind.ProtectedKeyword) ? 2
            : modifiers.Any(SyntaxKind.InternalKeyword) ? 1
            : modifiers.Any(SyntaxKind.ProtectedKeyword) && modifiers.Any(SyntaxKind.PrivateKeyword) ? 4
            : modifiers.Any(SyntaxKind.ProtectedKeyword) ? 3
            : 5;
        var instance = modifiers.Any(SyntaxKind.StaticKeyword) || modifiers.Any(SyntaxKind.ConstKeyword) ? 0 : 1;
        return (access, instance);
    }
}
