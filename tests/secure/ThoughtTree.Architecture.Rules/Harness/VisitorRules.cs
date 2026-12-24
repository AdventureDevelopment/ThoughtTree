using System.Reflection;
using ThoughtTree.Architecture.Rules.Support;

namespace ThoughtTree.Architecture.Rules.Harness;

[Trait("Intent", "Secure")]
public sealed class VisitorRules
{
    private const int MostFunctions = 3;

    private const BindingFlags Declared = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;

    [Fact]
    public void No_abstract_member_takes_a_function_for_each_of_four_or_more_cases() =>
        SourceProjects.All.SelectMany(name => Assembly.Load(name).GetTypes()).SelectMany(MembersWithTooManyFunctions)
            .ShouldBeEmpty("from four cases on, ask a closed record through a visitor with a named method per case (AGENTS.md section 4b)");

    [Fact]
    public void Four_functions_are_too_many_and_three_are_not()
    {
        MembersWithTooManyFunctions(typeof(FourCases)).ShouldHaveSingleItem();
        MembersWithTooManyFunctions(typeof(ThreeCases)).ShouldBeEmpty();
    }

    private static IEnumerable<string> MembersWithTooManyFunctions(Type type) =>
        type.GetMethods(Declared)
            .Where(method => method.IsAbstract && method.GetParameters().Count(parameter => typeof(Delegate).IsAssignableFrom(parameter.ParameterType)) > MostFunctions)
            .Select(method => $"{type.FullName}.{method.Name}");

    private abstract record FourCases
    {
        public abstract T Match<T>(Func<T> north, Func<T> east, Func<T> south, Func<T> west);
    }

    private abstract record ThreeCases
    {
        public abstract T Match<T>(Func<T> red, Func<T> amber, Func<T> green);
    }
}
