namespace ThoughtTree.Client.Trial.App.Core;

public readonly record struct PaneName(string Value)
{
    public static PaneName Main { get; } = new("main");
}
