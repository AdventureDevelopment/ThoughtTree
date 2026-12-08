namespace ThoughtTree.Client.App.Outline;

public sealed record TutorialItem(TitleText Title, NoteText Note, IReadOnlyList<TutorialItem> Children);
