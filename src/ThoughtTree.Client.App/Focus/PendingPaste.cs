namespace ThoughtTree.Client.App.Focus;

internal abstract record PendingPaste
{
    public static PendingPaste None { get; } = new NoPaste();

    public static PendingPaste Expected { get; } = new ExpectedPaste();

    private sealed record NoPaste : PendingPaste;

    private sealed record ExpectedPaste : PendingPaste;
}

internal sealed record AskedPaste(TextChange Change, PastedHeadings Headings) : PendingPaste;
