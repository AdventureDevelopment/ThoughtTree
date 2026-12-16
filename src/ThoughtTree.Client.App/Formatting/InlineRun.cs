namespace ThoughtTree.Client.App.Formatting;

internal sealed class InlineRun
{
    private InlineRun()
    {
    }

    public InlineText? Done { get; private set; }

    public string Text { get; private init; } = "";

    public char Delimiter { get; private init; }

    public int Count { get; set; }

    public int OriginalCount { get; private init; }

    public int Start { get; set; }

    public bool CanOpen { get; private init; }

    public bool CanClose { get; private init; }

    public static InlineRun Finished(InlineText done) => new() { Done = done };

    public static InlineRun Literal(string text) => new() { Text = text };

    public static InlineRun DelimiterRun(char delimiter, int count, int start, bool canOpen, bool canClose) =>
        new() { Delimiter = delimiter, Count = count, OriginalCount = count, Start = start, CanOpen = canOpen, CanClose = canClose };

    public bool IsDelimiter() => this.Delimiter != '\0' && this.Count > 0;

    public InlineText AsInline() => this.Done ?? InlineText.Plain(this.IsDelimiter() ? new string(this.Delimiter, this.Count) : this.Text);
}
