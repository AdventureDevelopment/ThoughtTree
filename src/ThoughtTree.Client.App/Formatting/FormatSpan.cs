namespace ThoughtTree.Client.App.Formatting;

internal sealed record FormatSpan(InlineElement Style, int From, int To, int OpenLength, int CloseLength)
{
    public bool Encloses(int from, int to) => this.From <= from && to <= this.To;
}
