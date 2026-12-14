namespace ThoughtTree.Client.App.Formatting;

public readonly record struct TextRange(TextPosition Anchor, TextPosition Head)
{
    internal int From => Math.Min(this.Anchor.Offset, this.Head.Offset);

    internal int To => Math.Max(this.Anchor.Offset, this.Head.Offset);

    public static TextRange Cursor(TextPosition at) => new(at, at);

    internal static TextRange Between(int from, int to) => new(new TextPosition(from), new TextPosition(to));

    internal bool IsCursor() => this.Anchor == this.Head;
}
