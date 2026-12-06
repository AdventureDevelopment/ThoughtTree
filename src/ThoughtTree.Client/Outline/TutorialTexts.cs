using Microsoft.Extensions.Localization;
using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.Outline;

public sealed class TutorialTexts
{
    private const string LevelIndent = "  ";

    public static TutorialTree Tree(IStringLocalizer<TutorialTexts> texts)
    {
        var lines = texts["Tree"].Value.ReplaceLineEndings("\n").Split('\n', StringSplitOptions.RemoveEmptyEntries);
        var index = 0;
        return new TutorialTree(new TreeName(texts["TreeName"].Value), ItemsAt(0, lines, ref index));
    }

    private static List<TutorialItem> ItemsAt(int level, string[] lines, ref int index)
    {
        var items = new List<TutorialItem>();
        while (index < lines.Length && LevelOf(lines[index]) == level)
        {
            var title = new TitleText(lines[index++].Trim());
            items.Add(new TutorialItem(title, ItemsAt(level + 1, lines, ref index)));
        }

        return items;
    }

    private static int LevelOf(string line) => (line.Length - line.TrimStart().Length) / LevelIndent.Length;
}
