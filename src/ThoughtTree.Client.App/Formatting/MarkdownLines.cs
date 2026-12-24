using System.Text.RegularExpressions;

namespace ThoughtTree.Client.App.Formatting;

internal static partial class MarkdownLines
{
    public const char Break = '\n';

    public const string Marker = "marker";

    public const string Indent = "indent";

    public const string Content = "content";

    public const string Number = "number";

    [GeneratedRegex(@"^ {0,3}(?<marker>#{1,6})(?:[ \t]+(?<content>(?:[^ \t\n]+(?:[ \t]+[^ \t\n]+)*?)?))?(?:[ \t]+#+)?[ \t]*$")]
    public static partial Regex Heading();

    [GeneratedRegex(@"^ {0,3}(?:(?:-[ \t]*){3,}|(?:\*[ \t]*){3,}|(?:_[ \t]*){3,})$")]
    public static partial Regex Divider();

    [GeneratedRegex(@"^ {0,3}(?:`{3,}[^`]*|~{3,}.*)$")]
    public static partial Regex CodeFence();

    [GeneratedRegex(@"^ {0,3}> ?")]
    public static partial Regex Quote();

    [GeneratedRegex(@"^(?<indent> *)(?<marker>[-*+]|(?<number>\d{1,9})[.)])(?: +|$)")]
    public static partial Regex ListItem();

    [GeneratedRegex(@"^ *(?:\| *)?(?::?-+:? *\| *)*:?-+:? *(?:\| *)?$")]
    public static partial Regex TableDelimiter();

    public static bool IsBlank(string line) => line.Trim().Length == 0;

    public static (int Level, string Title)? TitledHeading(string line) =>
        Heading().Match(line) is { Success: true } heading && heading.Groups[Content] is { Success: true, Length: > 0 } title
            ? (heading.Groups[Marker].Length, title.Value)
            : null;

    public static int IndentOf(string line) => line.Length - line.TrimStart(' ').Length;

    public static IReadOnlyList<string> Cells(string line)
    {
        var trimmed = line.Trim();
        if (trimmed.StartsWith('|'))
        {
            trimmed = trimmed[1..];
        }

        if (trimmed.EndsWith('|') && !trimmed.EndsWith("\\|", StringComparison.Ordinal))
        {
            trimmed = trimmed[..^1];
        }

        return SplitCells(trimmed).Select(cell => cell.Trim()).ToList();
    }

    private static IEnumerable<string> SplitCells(string row)
    {
        var start = 0;
        for (var index = 0; index < row.Length; index++)
        {
            if (row[index] == '\\')
            {
                index++;
            }
            else if (row[index] == '|')
            {
                yield return row[start..index];
                start = index + 1;
            }
        }

        yield return row[start..];
    }
}
