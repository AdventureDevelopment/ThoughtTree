namespace ThoughtTree.Client.App.Outline;

public sealed record TutorialItem(TitleText Title, IReadOnlyList<TutorialItem> Children);
