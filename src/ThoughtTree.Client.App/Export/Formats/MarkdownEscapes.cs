using System.Text.RegularExpressions;
using ThoughtTree.Client.App.Formatting;

namespace ThoughtTree.Client.App.Export.Formats;

internal static partial class MarkdownEscapes
{
    private const string Escape = "\\";

    private const string Lead = "lead";

    private const string Escapes = "escapes";

    private const string Rest = "rest";

    public static string OfTitle(string title) => LastWordOfHeadingMarks().Replace(title, Escape + "$0");

    public static string TitleFrom(string written) =>
        LastWordOfHeadingMarks().Match(written) is { Success: true } word && word.Value.StartsWith(Escape, StringComparison.Ordinal)
            ? written.Remove(word.Index, Escape.Length)
            : written;

    public static IEnumerable<string> OfNote(IEnumerable<string> lines)
    {
        var fence = MarkdownFence.None;
        foreach (var line in lines)
        {
            var isInsideFence = fence.IsOpen();
            fence = fence.After(line);
            yield return isInsideFence ? line : OfNoteLine(line);
        }

        if (fence.IsOpen())
        {
            yield return fence.ClosingLine;
        }
    }

    public static string NoteLineFrom(string written) =>
        EscapedStructure(written) is { } match && match.Groups[Escapes].Length > 0 ? written.Remove(match.Groups[Escapes].Index, Escape.Length) : written;

    [GeneratedRegex(@"(?<=^|[ \t])\\*#+(?=[ \t]*$)")]
    private static partial Regex LastWordOfHeadingMarks();

    [GeneratedRegex($@"^(?<{Lead}> {{0,3}})(?<{Escapes}>\\*)(?<{Rest}>[#<].*)$")]
    private static partial Regex PossibleStructure();

    private static string OfNoteLine(string line) =>
        EscapedStructure(line) is { } match ? line.Insert(match.Groups[Escapes].Index, Escape) : HeadingLines.AsBold(line);

    private static Match? EscapedStructure(string line)
    {
        var match = PossibleStructure().Match(line);
        return match.Success && IsStructure(match.Groups[Lead].Value + match.Groups[Rest].Value) ? match : null;
    }

    private static bool IsStructure(string line) =>
        line.Trim() == MarkdownDocument.ListMarker || (MarkdownLines.Heading().IsMatch(line) && MarkdownLines.TitledHeading(line) is null);
}
