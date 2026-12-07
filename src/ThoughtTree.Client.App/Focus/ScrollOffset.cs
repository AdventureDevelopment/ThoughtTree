namespace ThoughtTree.Client.App.Focus;

public readonly record struct ScrollOffset(double Pixels)
{
    public static ScrollOffset Top { get; } = new(0);
}
