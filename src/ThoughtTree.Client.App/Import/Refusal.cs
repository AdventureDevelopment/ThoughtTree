using ThoughtTree.Client.App.General;
using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.App.Import;

public abstract record Refusal
{
    private protected Refusal()
    {
    }

    public static Refusal TooLarge(ByteCount size, ByteCount most) => new OversizedFile(size, most);

    public static Refusal TooManyItems(ItemCount most) => new Overfull(most);

    public static Refusal For(RefusalReason reason) => new Unusable(reason);

    public abstract TResult Match<TResult>(Func<RefusalReason, TResult> unusable, Func<ByteCount, ByteCount, TResult> tooLarge, Func<ItemCount, TResult> tooManyItems);

    private sealed record Unusable(RefusalReason Reason) : Refusal
    {
        public override TResult Match<TResult>(Func<RefusalReason, TResult> unusable, Func<ByteCount, ByteCount, TResult> tooLarge, Func<ItemCount, TResult> tooManyItems) => unusable(this.Reason);

        public override string ToString() => $"{this.Reason}";
    }

    private sealed record OversizedFile(ByteCount Size, ByteCount Most) : Refusal
    {
        public override TResult Match<TResult>(Func<RefusalReason, TResult> unusable, Func<ByteCount, ByteCount, TResult> tooLarge, Func<ItemCount, TResult> tooManyItems) => tooLarge(this.Size, this.Most);

        public override string ToString() => $"{nameof(TooLarge)} {this.Size.InMegabytes().Value} MB";
    }

    private sealed record Overfull(ItemCount Most) : Refusal
    {
        public override TResult Match<TResult>(Func<RefusalReason, TResult> unusable, Func<ByteCount, ByteCount, TResult> tooLarge, Func<ItemCount, TResult> tooManyItems) => tooManyItems(this.Most);

        public override string ToString() => nameof(TooManyItems);
    }
}
