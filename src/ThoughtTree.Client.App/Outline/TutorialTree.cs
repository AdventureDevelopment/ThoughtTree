namespace ThoughtTree.Client.App.Outline;

public sealed record TutorialTree(IReadOnlyList<TutorialItem> Lessons)
{
    public static TutorialTree Empty { get; } = new([]);
}
