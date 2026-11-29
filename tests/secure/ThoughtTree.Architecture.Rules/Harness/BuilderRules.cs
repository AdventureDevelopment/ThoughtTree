using System.Reflection;

namespace ThoughtTree.Architecture.Rules.Harness;

/// <summary>A mutable builder in the Domain stays internal and is never handed out through a public member (AGENTS.md section 4b).</summary>
[Trait("Intent", "Secure")]
public sealed class BuilderRules
{
    private const BindingFlags Declared = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;

    private static readonly Assembly Domain = Assembly.Load("ThoughtTree.Domain");

    private static IReadOnlyList<Type> Builders =>
        Domain.GetTypes().Where(type => type.Name.EndsWith("Builder", StringComparison.Ordinal) && !type.IsNested).ToList();

    [Fact]
    public void The_domain_has_a_builder_to_check() =>
        Builders.ShouldNotBeEmpty("the rule would check nothing; remove it together with the 4b clause on builders");

    [Fact]
    public void Every_domain_builder_is_internal_and_sealed() =>
        Builders.Where(builder => builder.IsPublic || !builder.IsSealed).Select(builder => builder.FullName).ToList()
            .ShouldBeEmpty("a builder is used inside one projection run only (AGENTS.md section 4b)");

    [Fact]
    public void No_public_member_of_the_domain_takes_or_returns_a_builder()
    {
        var builders = Builders.ToHashSet();
        var leaks = Domain.GetExportedTypes()
            .SelectMany(type => type.GetMembers(Declared).Where(IsVisibleOutside).Where(member => SignatureTypes(member).Any(builders.Contains)).Select(member => $"{type.FullName}.{member.Name}"))
            .ToList();

        leaks.ShouldBeEmpty("callers get only immutable values; the builder never leaves the Domain (AGENTS.md section 4b)");
    }

    private static bool IsVisibleOutside(MemberInfo member) => member switch
    {
        MethodBase method => method.IsPublic || method.IsFamily || method.IsFamilyOrAssembly,
        PropertyInfo property => property.GetAccessors(nonPublic: true).Any(accessor => accessor.IsPublic || accessor.IsFamily || accessor.IsFamilyOrAssembly),
        FieldInfo field => field.IsPublic || field.IsFamily || field.IsFamilyOrAssembly,
        EventInfo => true,
        _ => false,
    };

    private static IEnumerable<Type> SignatureTypes(MemberInfo member) => member switch
    {
        MethodInfo method => method.GetParameters().Select(parameter => parameter.ParameterType).Append(method.ReturnType),
        ConstructorInfo constructor => constructor.GetParameters().Select(parameter => parameter.ParameterType),
        PropertyInfo property => [property.PropertyType],
        FieldInfo field => [field.FieldType],
        _ => [],
    };
}
