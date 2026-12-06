using System.Text.RegularExpressions;
using ArchUnitNET.Domain;
using ArchUnitNET.Domain.Dependencies;
using ArchUnitNET.Fluent.Conditions;

namespace ThoughtTree.Architecture.Rules.Support;

internal static class DependencyConditions
{
    public static Func<IType, ConditionResult> UsesNoTypeMatching(string pattern)
    {
        var regex = new Regex(pattern, RegexOptions.CultureInvariant);
        return type =>
        {
            var offending = type.Dependencies.Select(dependency => dependency.Target.FullName).Where(name => regex.IsMatch(name)).Distinct().ToList();
            return new ConditionResult(type, offending.Count == 0, "uses " + string.Join(", ", offending));
        };
    }

    public static Func<IType, ConditionResult> CallsNoMethodMatching(string pattern)
    {
        var regex = new Regex(pattern, RegexOptions.CultureInvariant);
        return type =>
        {
            var offending = type.Dependencies.OfType<MethodCallDependency>()
                .Select(dependency => dependency.TargetMember.FullName).Where(name => regex.IsMatch(name)).Distinct().ToList();
            return new ConditionResult(type, offending.Count == 0, "calls " + string.Join(", ", offending));
        };
    }
}
