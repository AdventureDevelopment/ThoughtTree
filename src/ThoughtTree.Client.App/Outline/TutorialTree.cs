namespace ThoughtTree.Client.App.Outline;

public sealed record TutorialTree(TreeName Name, IReadOnlyList<TutorialItem> Lessons)
{
    public static TutorialTree Empty { get; } = new(new TreeName(""), []);
}
