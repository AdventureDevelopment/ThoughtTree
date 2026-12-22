using System.Text.RegularExpressions;

namespace ThoughtTree.Contracts.Export;

internal sealed partial record MarkdownProperties(string? Version, int LineCount)
{
    public const string Written = $"{Fence}\n{VersionName}: {DocumentVersion.Current}\n{Fence}";

    private const string Fence = "---";

    private const string OtherEnd = "...";

    private const string VersionName = "thoughttree-document";

    private const string VersionGroup = "version";

    private static readonly MarkdownProperties None = new(null, 0);

    public static MarkdownProperties In(IReadOnlyList<string> lines)
    {
        if (lines[0].TrimEnd() != Fence)
        {
            return None;
        }

        var block = lines.Skip(1).TakeWhile(line => line.TrimEnd() is not (Fence or OtherEnd)).ToList();
        var linesWithFences = block.Count + 2;
        return linesWithFences > lines.Count ? None : new(VersionIn(block), linesWithFences);
    }

    [GeneratedRegex($"""^{VersionName}\s*:\s*(?<quote>["']?)(?<{VersionGroup}>\d+)\k<quote>\s*$""")]
    private static partial Regex VersionLine();

    private static string? VersionIn(IEnumerable<string> block) =>
        block.Select(line => VersionLine().Match(line)).FirstOrDefault(match => match.Success)?.Groups[VersionGroup].Value;
}
