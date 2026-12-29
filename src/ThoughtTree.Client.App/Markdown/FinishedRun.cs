namespace ThoughtTree.Client.App.Markdown;

internal sealed class FinishedRun(InlineText inline) : InlineRun
{
    private readonly InlineText inline = inline;

    public override DelimiterRun? Delimiters => null;

    public override InlineText AsInline() => this.inline;
}
