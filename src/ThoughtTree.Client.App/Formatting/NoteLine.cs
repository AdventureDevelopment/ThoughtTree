using System.Text.RegularExpressions;
using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.App.Formatting;

internal sealed record NoteLine(int Start, string Text)
{
    public int End => this.Start + this.Text.Length;

    public Match ListItem => MarkdownLines.ListItem().Match(this.Text);

    public int Indent => this.Text.Length - this.Text.TrimStart(' ').Length;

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

    public bool IsNumbered() => this.ListItem.Groups[MarkdownLines.Number].Success;

    public int ContentStart()
    {
        var quote = MarkdownLines.Quote().Match(this.Text);
        var rest = this.Text[quote.Length..];
        var list = MarkdownLines.ListItem().Match(rest);
        if (list.Success)
        {
            return quote.Length + list.Length;
        }

        var heading = MarkdownLines.Heading().Match(rest);
        return heading.Success && heading.Groups[MarkdownLines.Content].Success ? quote.Length + heading.Groups[MarkdownLines.Content].Index : quote.Length;
    }

    public IReadOnlyList<FormatSpan> Spans()
    {
        var content = this.ContentStart();
        return InlineReader.Parse(this.Text[content..], this.Start + content).Spans;
    }
}
