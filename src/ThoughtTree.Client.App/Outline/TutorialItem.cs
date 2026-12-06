namespace ThoughtTree.Client.App.Outline;

/// <summary>One item of the tutorial tree with the items nested below it (D-69).</summary>
public sealed record TutorialItem(TitleText Title, IReadOnlyList<TutorialItem> Children);
