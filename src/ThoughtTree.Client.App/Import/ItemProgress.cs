using ThoughtTree.Client.App.General;
using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.App.Import;

public sealed record ItemProgress(ItemCount Done, ItemCount Total)
{
    public static ItemProgress None { get; } = new(ItemCount.None, ItemCount.None);

    public override string ToString() => $"{this.Done.Value} of {this.Total.Value} items";
}
