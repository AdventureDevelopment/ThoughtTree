using System.Text.RegularExpressions;

namespace ThoughtTree.Client.App.Formatting;

internal static partial class MarkdownHeading
{
    public const string TypedMarker = "## ";

    public const string Marks = "marks";

    public const string Title = "title";

    public const string AsBoldLine = "**${title}**";

    [GeneratedRegex(@"^(?<marks>#{1,6})[ \t]+(?<title>\S.*?)[ \t]*$", RegexOptions.Multiline)]
    public static partial Regex Pasted();
}
