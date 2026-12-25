namespace ThoughtTree.Client.App.Diagnostics;

public sealed record PageFacts(LogWord Platform, LogWord Screen, LogWord Browser)
{
    public static PageFacts NotKnown { get; } = new(LogWord.Unknown, LogWord.Unknown, LogWord.Unknown);
}
