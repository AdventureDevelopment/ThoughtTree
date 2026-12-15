using ThoughtTree.Client.App.Formatting;
using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.App.Focus;

internal sealed record PastedHeadings(NoteText Lead, IReadOnlyList<NewItem> Items)
{
    private const string BoldMarker = "**";

    public static PastedHeadings Of(string pasted)
    {
        var lead = new List<string>();
        var sections = new List<Section>();
        foreach (var line in NoteLines.Of(pasted))
        {
            if (MarkdownLines.TitledHeading(line) is { } heading)
            {
                sections.Add(new Section(heading.Level, new TitleText(heading.Title)));
            }
            else if (sections is [.., var current])
            {
                current.Lines.Add(line);
            }
            else
            {
                lead.Add(line);
            }
        }

        return new(new NoteText(NoteLines.Joined(lead)), ItemsOf(sections));
    }

    public static NoteText AsBoldLines(string text) => new(string.Join(NoteLines.Break, NoteLines.Of(text).Select(AsBoldLine)));

    private static string AsBoldLine(string line) => MarkdownLines.TitledHeading(line) is { } heading ? BoldMarker + heading.Title + BoldMarker : line;

    private static List<NewItem> ItemsOf(List<Section> sections)
    {
        var openLevels = new Stack<int>();
        var items = new List<NewItem>();
        foreach (var section in sections)
        {
            while (openLevels.Count > 0 && openLevels.Peek() >= section.Level)
            {
                openLevels.Pop();
            }

            items.Add(new NewItem(openLevels.Count, section.Title, new NoteText(NoteLines.Joined(section.Lines))));
            openLevels.Push(section.Level);
        }

        return items;
    }

    private sealed record Section(int Level, TitleText Title)
    {
        public List<string> Lines { get; } = [];
    }
}
