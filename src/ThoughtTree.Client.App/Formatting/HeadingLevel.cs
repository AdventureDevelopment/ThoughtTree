namespace ThoughtTree.Client.App.Formatting;

public readonly record struct HeadingLevel(int Value)
{
    public static HeadingLevel None { get; } = new(0);
}
