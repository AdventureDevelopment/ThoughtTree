namespace ThoughtTree.Client.App.Markdown;

internal abstract class InlineRun
{
    private protected InlineRun()
    {
    }

    public abstract DelimiterRun? Delimiters { get; }

    public abstract InlineText AsInline();
}
