using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Client.App.Outline;

public static class OutlineLimits
{
    public static Limit TitleCharacters { get; } = new(Title.Longest.Characters);

    public static Limit NoteCharacters { get; } = new(Note.Longest.Characters);

    public static Limit Levels { get; } = new(Depth.Deepest.Below().Levels);
}
