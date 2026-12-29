namespace ThoughtTree.Client.App.General;

public abstract record MessageValue
{
    private protected MessageValue()
    {
    }

    public static MessageValue Of(ItemCount count) => new Counted(count);

    public static MessageValue Of(MessageWords words) => new Worded(words);

    public abstract TResult Match<TResult>(Func<ItemCount, TResult> counted, Func<MessageWords, TResult> worded);

    private sealed record Counted(ItemCount Count) : MessageValue
    {
        public override TResult Match<TResult>(Func<ItemCount, TResult> counted, Func<MessageWords, TResult> worded) => counted(this.Count);
    }

    private sealed record Worded(MessageWords Words) : MessageValue
    {
        public override TResult Match<TResult>(Func<ItemCount, TResult> counted, Func<MessageWords, TResult> worded) => worded(this.Words);
    }
}
