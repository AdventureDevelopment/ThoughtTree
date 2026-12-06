namespace ThoughtTree.Client.App.Outline;

public sealed record TutorialTree(TreeName Name, IReadOnlyList<TutorialItem> Lessons);
