using System.Text.RegularExpressions;
using ArchUnitNET.Domain;
using ArchUnitNET.Domain.Dependencies;

namespace ThoughtTree.Architecture.Rules.Support;

internal static partial class CompiledCalls
{
    public static IReadOnlySet<string> CallersOf(string methodPattern, ArchUnitNET.Domain.Architecture architecture, System.Reflection.Assembly assembly)
    {
        var method = new Regex(methodPattern, RegexOptions.CultureInvariant);
        return architecture.Types
            .Where(type => type.Assembly.Name.Split(',')[0] == assembly.GetName().Name)
            .Where(type => type.Dependencies.OfType<MethodCallDependency>().Any(call => method.IsMatch(call.TargetMember.FullName)))
            .Select(type => OutermostNameOf(type))
            .ToHashSet(StringComparer.Ordinal);
    }

    public static string ConstructorOf(string type) => $@"[ .]{Regex.Escape(type)}::\.ctor\(";

    public static string MethodOf(string type, string method) => $@"[ .]{Regex.Escape(type)}::{Regex.Escape(method)}\(";

    private static string OutermostNameOf(IType type) => InnerType().Replace(type.FullName, "").Split('.')[^1];

    [GeneratedRegex(@"[+/].*$")]
    private static partial Regex InnerType();
}
