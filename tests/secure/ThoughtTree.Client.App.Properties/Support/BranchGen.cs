using CsCheck;
using ThoughtTree.Client.App.Export.Formats;

namespace ThoughtTree.Client.App.Properties.Export;

internal static class BranchGen
{
    private const int MostLevelsUp = 40;

    private const int LevelsThatGoUp = 6;

    private const int MostlyWritten = 19;

    private static readonly string[] Titles =
    [
        "", "Ideas", "# Ideas", "C#", "C #", "C \\#", "C \\\\##", "#", "\\#", " ", " spaced ", "---", "...", "-", "- x", "* x", "<!-- thoughts -->", "`code`", "**bold**",
        "a\tb", "\"quoted\" & <tag>", "]]>", "\U0001F4E5 Inbox", "thoughttree-document: 1", "\\",
    ];

    private static readonly string[] LinesKeptExactly =
    [
        "", "", "Text", "  indented", "    four", "\ttab", "-", "- item", "  - nested", "1. one", "##", "#", "## ", "  ###", "\\#", "\\\\##", "\\", "#tag", "\\# not a heading",
        "<!-- thoughts -->", "  <!-- thoughts -->", "\\<!-- thoughts -->", "<!-- other -->", "---", "...", "===", "> quote", "> # quoted", "| a | b |", "thoughttree-document: 1", "&amp; <b>",
        "```\n# comment\n##\n<!-- thoughts -->\n- item\n```", "~~~~\n```\n# still code\n~~~\n~~~~", "```cs\n\n```",
    ];

    private static readonly string[] LinesWrittenDifferently = ["# Heading", "  ## Heading ##", "###### **Bold** heading", "#\tTabbed", "```", "~~~~~", "```cs"];

    public static Gen<IReadOnlyList<ReadableItem>> KeptExactly { get; } = BranchOf(LinesKeptExactly);

    public static Gen<IReadOnlyList<ReadableItem>> Any { get; } = BranchOf([.. LinesKeptExactly, .. LinesWrittenDifferently]);

    public static Gen<IReadOnlyList<ReadableItem>> OfMarkdownCharacters { get; } =
        Gen.Select(CharactersOf("# \\-a"), CharactersOf("# \\-`~>a\n\n"), CharactersOf("# \\-`~>a\n\n"),
            (title, note, noteBelow) => (IReadOnlyList<ReadableItem>)[new(0, title, note), new(1, title, noteBelow), new(1, "", note)]);

    private static Gen<string> CharactersOf(string alphabet) => Gen.OneOf(alphabet.ToCharArray()).Array[0, 24].Select(characters => new string(characters));

    private static Gen<IReadOnlyList<ReadableItem>> BranchOf(string[] noteLines)
    {
        var written = Gen.OneOf(noteLines).List[0, 6].Select(lines => string.Join('\n', lines));
        var note = Gen.Frequency((MostlyWritten, written), (1, Gen.OneOf("\n", "\n\n")));
        var item = Gen.Select(Gen.Int[0, MostLevelsUp], Gen.OneOf(Titles), note, (levelsUp, title, text) => (levelsUp, title, text));
        return item.List[1, 18].Select(drafts => (IReadOnlyList<ReadableItem>)Placed(drafts));
    }

    private static List<ReadableItem> Placed(List<(int LevelsUp, string Title, string Note)> drafts)
    {
        var items = new List<ReadableItem>();
        foreach (var (levelsUp, title, note) in drafts)
        {
            var deepest = items.Count == 0 ? 0 : items[^1].Depth + 1;
            items.Add(new ReadableItem(Math.Max(0, deepest - Math.Max(0, levelsUp - MostLevelsUp + LevelsThatGoUp)), title, note));
        }

        return items;
    }
}
