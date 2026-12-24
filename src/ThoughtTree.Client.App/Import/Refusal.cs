namespace ThoughtTree.Client.App.Import;

public sealed record Refusal(RefusalReason Reason, ByteCount Size)
{
    public static Refusal For(RefusalReason reason) => new(reason, new ByteCount(0));
}
