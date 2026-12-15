namespace ThoughtTree.Client.App.Formatting;

internal sealed class DelimiterRun : InlineRun
{
    private readonly DelimiterRole role;

    public DelimiterRun(char delimiter, int count, int start, DelimiterRole role)
    {
        this.Delimiter = delimiter;
        this.Count = count;
        this.OriginalCount = count;
        this.Start = start;
        this.role = role;
    }

    public char Delimiter { get; }

    public int Count { get; private set; }

    public int OriginalCount { get; }

    public int Start { get; private set; }

    public override DelimiterRun? Delimiters => this.Count > 0 ? this : null;

    public override InlineText AsInline() => new InlineText.Plain(new string(this.Delimiter, this.Count));

    public bool CanOpen() => this.role switch
    {
        DelimiterRole.Opens or DelimiterRole.OpensAndCloses => true,
        DelimiterRole.Closes or DelimiterRole.Neither => false,
    };

    public bool CanClose() => this.role switch
    {
        DelimiterRole.Closes or DelimiterRole.OpensAndCloses => true,
        DelimiterRole.Opens or DelimiterRole.Neither => false,
    };

    public void UseAtEnd(int used)
    {
        this.Count -= used;
    }

    public void UseAtStart(int used)
    {
        this.Count -= used;
        this.Start += used;
    }
}
