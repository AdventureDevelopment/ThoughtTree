using System.Text.RegularExpressions;
using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.App.Focus;

internal sealed partial record PastedHeadings(string Lead, IReadOnlyList<NewThought> Thoughts)
{
    public static PastedHeadings Of(string pasted)
    {
        var lead = new List<string>();
        var thoughts = new List<NewThought>();
        var levels = new Stack<int>();
        var noteLines = lead;
        TitleText? title = null;
        var depth = 0;
        foreach (var line in pasted.Split('\n'))
        {
            if (Heading().Match(line) is not { Success: true } heading)
            {
                noteLines.Add(line);
                continue;
            }

            AddThought();
            var level = heading.Groups["marks"].Length;
            while (levels.Count > 0 && levels.Peek() >= level)
            {
                levels.Pop();
            }

            depth = levels.Count;
            levels.Push(level);
            title = new TitleText(heading.Groups["title"].Value.Trim());
            noteLines = [];
        }

        AddThought();
        return new(Joined(lead), thoughts);

        void AddThought()
        {
            if (title is { } thoughtTitle)
            {
                thoughts.Add(new NewThought(depth, thoughtTitle, new NoteText(Joined(noteLines))));
            }
        }
    }

    public static bool AreIn(string text) => text.Split('\n').Any(line => Heading().IsMatch(line));

    public static string AsBoldLines(string text) => Heading().Replace(text, BoldLine);

    private const string BoldLine = "**${title}**";

    private static string Joined(List<string> lines) => string.Join('\n', lines).Trim('\n');

    [GeneratedRegex(@"^(?<marks>#{1,6})[ \t]+(?<title>\S.*?)[ \t]*$", RegexOptions.Multiline)]
    private static partial Regex Heading();
}
