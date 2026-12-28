namespace ThoughtTree.Client.App.General;

public readonly record struct ItemCount(int Value)
{
    public static ItemCount None { get; } = new(0);

    public bool IsNone() => this.Value == 0;
}
