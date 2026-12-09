namespace ThoughtTree.Client.App.Outline;

internal static class NoteLines
{
    public const char Break = '\n';

    public const string Continued = " …";

    public static string[] Of(string text) => text.Split(Break);

    public static string Joined(IEnumerable<string> lines) => string.Join(Break, lines).Trim(Break);
}
