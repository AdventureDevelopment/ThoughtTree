namespace ThoughtTree.Client.App.Outline;

public readonly record struct ItemCount(int Value)
{
    public static ItemCount None { get; } = new(0);

    public bool IsNone() => this.Value == 0;
}
