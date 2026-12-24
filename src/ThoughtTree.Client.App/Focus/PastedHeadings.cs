using ThoughtTree.Client.App.Formatting;
using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.App.Focus;

internal sealed record PastedHeadings(NoteText Lead, IReadOnlyList<NewItem> Items)
{
    public static PastedHeadings Of(string pasted) => From(HeadingSections.Of(NoteLines.Of(pasted)));

    public static NoteText AsBoldLines(string text) => new(string.Join(NoteLines.Break, HeadingLines.AllAsBold(NoteLines.Of(text))));

    public static PastedHeadings From(HeadingSections headings) => new(new NoteText(headings.Lead), ItemsOf(headings.Sections));

    private static List<NewItem> ItemsOf(IReadOnlyList<HeadingSection> sections)
    {
        var openLevels = new Stack<int>();
        var items = new List<NewItem>();
        foreach (var section in sections)
        {
            while (openLevels.Count > 0 && openLevels.Peek() >= section.Level)
            {
                openLevels.Pop();
            }

            items.Add(new NewItem(openLevels.Count, new TitleText(section.Title), new NoteText(section.Text)));
            openLevels.Push(section.Level);
        }

        return items;
    }
}
