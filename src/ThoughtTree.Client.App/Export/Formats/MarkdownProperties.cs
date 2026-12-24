using System.Text.RegularExpressions;

namespace ThoughtTree.Client.App.Export.Formats;

internal sealed partial record MarkdownProperties(string? Version, int LineCount, IReadOnlyList<LeftOutDetail> Others)
{
    public const string Written = $"{Fence}\n{VersionName}: {DocumentVersion.Current}\n{Fence}";

    private const string Fence = "---";

    private const string OtherEnd = "...";

    private const string VersionName = "thoughttree-document";

    private const string VersionGroup = "version";

    private const string NameGroup = "name";

    private const int WholeFile = 0;

    private static readonly MarkdownProperties None = new(null, 0, []);

    public static MarkdownProperties In(IReadOnlyList<string> lines)
    {
        if (lines[0].TrimEnd() != Fence)
        {
            return None;
        }

        var block = lines.Skip(1).TakeWhile(line => line.TrimEnd() is not (Fence or OtherEnd)).ToList();
        var linesWithFences = block.Count + 2;
        var version = VersionIn(block);
        return linesWithFences > lines.Count || (version is null && !block.All(IsPropertyLine)) ? None : new(version, linesWithFences, OthersIn(block));
    }

    [GeneratedRegex($"""^{VersionName}\s*:\s*(?<quote>["']?)(?<{VersionGroup}>[0-9]+)\k<quote>\s*$""")]
    private static partial Regex VersionLine();

    [GeneratedRegex($@"^(?<{NameGroup}>[^\s:#-][^:]*):(?:\s|$)")]
    private static partial Regex PropertyLine();

    [GeneratedRegex(@"^(?:\s|#|-\s|$)")]
    private static partial Regex LineInsideAProperty();

    private static bool IsPropertyLine(string line) => PropertyLine().IsMatch(line) || LineInsideAProperty().IsMatch(line);

    private static string? VersionIn(IEnumerable<string> block) =>
        block.Select(line => VersionLine().Match(line)).FirstOrDefault(match => match.Success)?.Groups[VersionGroup].Value;

    private static IReadOnlyList<LeftOutDetail> OthersIn(IEnumerable<string> block)
    {
        var others = new LeftOutDetails();
        foreach (var name in block.Select(line => PropertyLine().Match(line)).Where(match => match.Success).Select(match => match.Groups[NameGroup].Value.Trim()).Where(name => name != VersionName))
        {
            others.Add(name, WholeFile);
        }

        return others.Counted;
    }
}
