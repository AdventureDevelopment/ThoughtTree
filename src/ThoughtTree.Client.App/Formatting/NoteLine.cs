using System.Text.RegularExpressions;
using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.App.Formatting;

internal sealed record NoteLine(int Start, string Text)
{
    public int End => this.Start + this.Text.Length;

    public Match ListItem => MarkdownLines.ListItem().Match(this.Text);

    public int Indent => MarkdownLines.IndentOf(this.Text);

    public Match QuoteMark => MarkdownLines.Quote().Match(this.Text);

    public Match ListMark => MarkdownLines.ListItem().Match(this.Unquoted);

    public Match HeadingMark => MarkdownLines.Heading().Match(this.Unquoted);

    private string Unquoted => this.Text[this.QuoteMark.Length..];

    public static IReadOnlyList<NoteLine> Of(string text)
    {
        var lines = new List<NoteLine>();
        var start = 0;
        foreach (var line in NoteLines.Of(text))
        {
            lines.Add(new NoteLine(start, line));
            start += line.Length + 1;
        }

        return lines;
    }

    public static IReadOnlyList<NoteLine> Touched(string text, TextRange selection) =>
        Of(text).Where(line => line.End >= selection.From && line.Start <= selection.To).ToList();

    public static NoteLine At(string text, int position) => Of(text).Last(line => line.Start <= position);

    public bool IsListLine() => this.ListItem.Success;

    public ListKind ListKind() => this.ListItem.Groups[MarkdownLines.Number].Success ? Formatting.ListKind.Numbered : Formatting.ListKind.Bulleted;

    public int ContentStart()
    {
        var quote = this.QuoteMark.Length;
        if (this.ListMark is { Success: true } list)
        {
            return quote + list.Length;
        }

        return this.HeadingMark.Groups[MarkdownLines.Content] is { Success: true } content ? quote + content.Index : quote;
    }

    public bool HoldsText()
    {
        var content = this.Text[this.ContentStart()..];
        var onlyMarkers = MarkdownLines.IsBlank(content)
            || MarkdownLines.Divider().IsMatch(content)
            || MarkdownLines.CodeFence().IsMatch(content)
            || MarkdownLines.TableDelimiter().IsMatch(content)
            || MarkdownLines.Heading().IsMatch(content);
        return !onlyMarkers;
    }

    public string Content() => this.Text[this.ContentStart()..];

    public IReadOnlyList<FormatSpan> Spans()
    {
        var content = this.ContentStart();
        return InlineReader.Parse(this.Text[content..], this.Start + content).Spans;
    }
}
