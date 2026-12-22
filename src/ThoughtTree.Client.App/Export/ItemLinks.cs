using System.Text;
using ThoughtTree.Client.App.Formatting;
using ThoughtTree.Client.App.Outline;
using ThoughtTree.Contracts.Formatting;
using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Client.App.Export;

internal sealed class ItemLinks
{
    private readonly Tree tree;

    public ItemLinks(Tree tree)
    {
        this.tree = tree;
    }

    public Title AsText(Title title) => new(this.WithoutItemLinks(title.Text));

    public Note AsText(Note note)
    {
        var written = new List<string>();
        var paragraph = new List<string>();
        var fence = MarkdownFence.None;
        foreach (var line in NoteLines.Of(note.Text))
        {
            var isCode = fence.IsOpen();
            fence = fence.After(line);
            if (isCode || fence.IsOpen() || MarkdownLines.IsBlank(line))
            {
                this.EndParagraph(paragraph, written);
                written.Add(line);
            }
            else
            {
                paragraph.Add(line);
            }
        }

        this.EndParagraph(paragraph, written);
        return new(string.Join(NoteLines.Break, written));
    }

    private static string AddressOf(FormatSpan link, string text)
    {
        const int beforeAddress = 2;
        const int afterAddress = 1;
        return text[(link.To - link.CloseLength + beforeAddress)..(link.To - afterAddress)];
    }

    private void EndParagraph(List<string> paragraph, List<string> written)
    {
        if (paragraph.Count > 0)
        {
            written.Add(this.WithoutItemLinks(string.Join(NoteLines.Break, paragraph)));
            paragraph.Clear();
        }
    }

    private string WithoutItemLinks(string text)
    {
        var written = new StringBuilder(text);
        foreach (var link in InlineReader.ParseWithSpans(text, 0).Spans.Where(span => span.IsLink()).OrderByDescending(span => span.From))
        {
            if (LinkTarget.Parse(AddressOf(link, text))?.Item is { } item)
            {
                var linkText = text[(link.From + link.OpenLength)..(link.To - link.CloseLength)];
                written.Remove(link.From, link.To - link.From).Insert(link.From, linkText.Length > 0 ? linkText : this.PlainTitleOf(item.ToItem()));
            }
        }

        return written.ToString();
    }

    private string PlainTitleOf(ItemId item) => this.tree.Find(item) is { } linked ? TitleText.PlainFrom(linked.Title).Text : "";
}
