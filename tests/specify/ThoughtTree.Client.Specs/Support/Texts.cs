using System.Globalization;
using System.Resources;
using ThoughtTree.Client.Outline;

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
        var tutorial = Tutorial.GetString("Tree", English)!.ReplaceLineEndings("\n").Split('\n', StringSplitOptions.RemoveEmptyEntries)
            .Select(line => line[..(line.Length - line.TrimStart().Length)] + "- " + line.Trim());
        return string.Join('\n', tutorial) + "\n" + lines;
    }
}
