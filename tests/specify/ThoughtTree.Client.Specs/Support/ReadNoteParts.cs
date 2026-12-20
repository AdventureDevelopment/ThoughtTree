namespace ThoughtTree.Client.Specs.Support;

public sealed record ReadNoteParts
{
    public string[] Elements { get; init; } = [];

    public string Text { get; init; } = "";
}
