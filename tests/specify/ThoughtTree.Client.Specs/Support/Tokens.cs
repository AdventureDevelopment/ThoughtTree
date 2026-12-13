namespace ThoughtTree.Client.Specs.Support;

public static class Tokens
{
    public const string MessageTime = "--message-time";

    public const string MotionShort = "--motion-short";

    public const string TextMuted = "--text-muted";

    public const string TouchTarget = "--touch-target";

    public const string TouchTargetCompact = "--touch-target-compact";

    public static IReadOnlyList<string> Motion { get; } = [MotionShort];
}
