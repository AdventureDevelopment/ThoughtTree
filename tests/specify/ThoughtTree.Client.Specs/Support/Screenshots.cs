namespace ThoughtTree.Client.Specs.Support;

/// <summary>Where the UI specifications save the screenshots of the pull request (ADR-064); CI uploads this folder.</summary>
public static class Screenshots
{
    public static string Directory { get; } = Path.Combine(AppContext.BaseDirectory, "screenshots");

    /// <summary>The file of one screen state in one look, for example "screenshots/outline-selected-phone-dark.png".</summary>
    public static string PathOf(string state, Look look) => Path.Combine(Directory, $"{state}-{look.Name}.png");
}
