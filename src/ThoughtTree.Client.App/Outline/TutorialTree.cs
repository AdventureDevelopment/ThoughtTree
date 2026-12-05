namespace ThoughtTree.Client.App.Outline;

/// <summary>The items the outline starts with on a first start, in the device's language (D-69, ADR-032).</summary>
public sealed record TutorialTree(IReadOnlyList<TutorialItem> Lessons)
{
    public static TutorialTree Empty { get; } = new([]);
}
