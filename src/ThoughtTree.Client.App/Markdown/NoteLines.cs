using ThoughtTree.Client.App.Formatting;

namespace ThoughtTree.Client.App.Markdown;

internal static class NoteLines
{
    public const char Break = MarkdownLines.Break;

    public const string MoreFollows = " …";

    public static string[] Of(string text) => text.Split(Break);

    public static string Joined(IEnumerable<string> lines) => string.Join(Break, lines).Trim(Break);
}
