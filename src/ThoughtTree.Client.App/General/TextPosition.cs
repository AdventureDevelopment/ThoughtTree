namespace ThoughtTree.Client.App.General;

public readonly record struct TextPosition(int Offset)
{
    public static TextPosition Start { get; } = new(0);
}
