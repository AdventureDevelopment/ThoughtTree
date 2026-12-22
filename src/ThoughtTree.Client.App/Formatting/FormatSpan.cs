namespace ThoughtTree.Client.App.Formatting;

internal sealed record FormatSpan(SpanStyle Style, int From, int To, int OpenLength, int CloseLength)
{
    public bool Encloses(int from, int to) => this.From <= from && to <= this.To;

    public bool IsLink() => this.Style switch
    {
        SpanStyle.Link => true,
        SpanStyle.Strong or SpanStyle.Emphasis or SpanStyle.Strikethrough or SpanStyle.Code => false,
    };
}
