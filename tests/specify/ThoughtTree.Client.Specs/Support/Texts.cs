using System.Globalization;
using System.Resources;
using ThoughtTree.Client.Outline;
using ThoughtTree.Testing.Outline;

namespace ThoughtTree.Client.Specs.Support;

public static class Texts
{
    private const string LevelIndent = "  ";

    private static readonly CultureInfo English = CultureInfo.GetCultureInfo("en");
    private static readonly ResourceManager Outline = new(typeof(OutlineTexts));
    private static readonly ResourceManager Tutorial = new(typeof(TutorialTexts));

    public static string Of(string key) =>
        Outline.GetString(key, English) ?? throw new KeyNotFoundException(key);

    public static string TutorialFollowedBy(string lines)
    {
        var tutorial = TutorialLines().Select(line => new OutlineTextLine(LevelOf(line), line.Trim(), false));
        return OutlineText.Of(tutorial) + "\n" + lines;
    }

    public static string TutorialFirstLine => TutorialLines()[0].Trim();

    private static string[] TutorialLines() =>
        Tutorial.GetString(TutorialTexts.Outline, English)!.ReplaceLineEndings("\n").Split('\n', StringSplitOptions.RemoveEmptyEntries);

    public static int LevelOf(string line) => (line.Length - line.TrimStart().Length) / LevelIndent.Length;
}
