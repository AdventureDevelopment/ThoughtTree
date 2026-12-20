namespace ThoughtTree.Client.App.Formatting;

internal abstract class InlineRun
{
    private protected InlineRun()
    {
    }

    public abstract DelimiterRun? Delimiters { get; }

    public abstract InlineText AsInline();
}
