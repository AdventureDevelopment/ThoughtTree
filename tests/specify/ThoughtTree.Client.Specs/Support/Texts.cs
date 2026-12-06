using System.Globalization;
using System.Resources;
using ThoughtTree.Client.Outline;
using ThoughtTree.Testing.Outline;

namespace ThoughtTree.Client.Specs.Support;

/// <summary>The English texts of the client's resource files, the tutorial included, so specs find controls by their accessible names (ADR-032).</summary>
public static class Texts
{
    private const string LevelIndent = "  ";

    private static readonly CultureInfo English = CultureInfo.GetCultureInfo("en");
    private static readonly ResourceManager Outline = new(typeof(OutlineTexts));
    private static readonly ResourceManager Tutorial = new(typeof(TutorialTexts));

    public static string Of(string key) =>
        Outline.GetString(key, English) ?? throw new KeyNotFoundException(key);

    /// <summary>The English tutorial as the outline shows it on a first start, followed by the given lines.</summary>
    public static string TutorialFollowedBy(string lines)
    {
        var tutorial = TutorialLines().Select(line => new OutlineTextLine(LevelOf(line), line.Trim(), false));
        return OutlineText.Of(tutorial) + "\n" + lines;
    }

    /// <summary>The title of the tutorial's first lesson, the first item on a first start.</summary>
    public static string TutorialWelcome => TutorialLines()[0].Trim();

    private static string[] TutorialLines() =>
        Tutorial.GetString("Tree", English)!.ReplaceLineEndings("\n").Split('\n', StringSplitOptions.RemoveEmptyEntries);

    /// <summary>The level of a line nested by leading pairs of spaces.</summary>
    public static int LevelOf(string line) => (line.Length - line.TrimStart().Length) / LevelIndent.Length;
}
