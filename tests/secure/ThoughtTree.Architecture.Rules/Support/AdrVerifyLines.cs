using System.Text.RegularExpressions;

namespace ThoughtTree.Architecture.Rules.Support;

internal sealed partial record VerifyLine(string Adr, string Command, string Comment)
{
    public string? FilterAdr => FilterPattern().Match(this.Command) is { Success: true } match ? match.Groups[1].Value : null;

    public string? When => WhenPattern().Match(this.Comment) is { Success: true } match ? match.Groups[1].Value : null;

    public bool HasCanonicalWhen => CanonicalWhenPattern().IsMatch(this.Comment);

    public bool IsStatic => StaticPattern().IsMatch(this.Command);

    public string? Expected => ExpectPattern().Match(this.Comment) is { Success: true } match ? match.Groups[1].Value : null;

    public override string ToString() => $"{this.Adr}: {this.Command}";

    [GeneratedRegex(@"^dotnet test --filter ""ADR=(ADR-\d{3})""$", RegexOptions.CultureInvariant)]
    private static partial Regex FilterPattern();

    [GeneratedRegex(@"\bwhen:\s*(after deployment|release|server)\b", RegexOptions.CultureInvariant)]
    private static partial Regex WhenPattern();

    [GeneratedRegex(@"^when:\s*(after deployment|release|server)\s*$", RegexOptions.CultureInvariant)]
    private static partial Regex CanonicalWhenPattern();

    [GeneratedRegex(@"^(! )?(grep|sha256sum) ", RegexOptions.CultureInvariant)]
    private static partial Regex StaticPattern();

    [GeneratedRegex(@"^expect (\S+?)[:;,.]?(\s|$)", RegexOptions.CultureInvariant)]
    private static partial Regex ExpectPattern();
}

internal static class AdrVerifyLines
{
    public static IReadOnlyList<VerifyLine> All { get; } = Load();

    private static List<VerifyLine> Load()
    {
        var lines = new List<VerifyLine>();
        foreach (var file in Directory.GetFiles(Repository.PathOf("docs", "adr"), "ADR-*.md").Order(StringComparer.Ordinal))
        {
            var adr = Path.GetFileName(file)[..7];
            var text = File.ReadAllLines(file);
            var start = Array.FindIndex(text, line => line.Trim() == "verify:");
            if (start < 0)
            {
                continue;
            }

            var open = Array.FindIndex(text, start, line => line.TrimStart().StartsWith("```", StringComparison.Ordinal));
            for (var index = open + 1; index < text.Length && !text[index].TrimStart().StartsWith("```", StringComparison.Ordinal); index++)
            {
                if (text[index].Trim().Length == 0)
                {
                    continue;
                }

                var (command, comment) = SplitComment(text[index]);
                lines.Add(new VerifyLine(adr, command, comment));
            }
        }

        return lines;
    }

    internal static (string Command, string Comment) SplitComment(string line)
    {
        char? quote = null;
        for (var index = 0; index < line.Length; index++)
        {
            var character = line[index];
            if (quote is null && (character == '\'' || character == '"'))
            {
                quote = character;
            }
            else if (quote == character)
            {
                quote = null;
            }
            else if (quote is null && character == '#' && index > 0 && char.IsWhiteSpace(line[index - 1]))
            {
                return (line[..index].Trim(), line[(index + 1)..].Trim());
            }
        }

        return (line.Trim(), string.Empty);
    }
}
